using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraEditors.Mask;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using EmlakOfisi.Domain.Exceptions;

namespace EmlakOfisi.UI;

/// <summary>
/// İlan, danışman ve müşteri formlarının ortak atası.
/// Kaydetme akışı burada sabittir (Template Method):
///   1) DXValidationProvider ile boş/sıfır kontrolü,
///   2) alt sınıfın KaydetCoreAsync metodu (nesneye aktarma + servise kaydetme),
///   3) domain'den gelen GecersizVeriException'ın ilgili alanın yanında gösterilmesi.
/// Alt sınıflar yalnızca alanlarını, yerleşimlerini ve KaydetCoreAsync'i yazar.
/// </summary>
public abstract class KayitFormu : XtraForm
{
    protected readonly LayoutControl Duzen = new();
    protected readonly DXValidationProvider Dogrulayici = new();

    private readonly SimpleButton _kaydet = new() { Text = "Kaydet" };
    private readonly SimpleButton _iptal = new() { Text = "İptal", DialogResult = DialogResult.Cancel };

    /// <summary>
    /// GecersizVeriException.AlanAdi -> hatanın gösterileceği editör.
    /// Böylece setter'daki kural ihlali doğrudan ilgili kutunun yanında görünür.
    /// </summary>
    private readonly Dictionary<string, BaseEdit> _alanEditorleri = new();

    /// <summary>Başarılı kayıttan sonra kaydın Id'si (listede seçili getirmek için).</summary>
    public int KaydedilenId { get; private set; }

    protected KayitFormu()
    {
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        ShowInTaskbar = false;

        Dogrulayici.ValidationMode = ValidationMode.Manual;

        Duzen.Dock = DockStyle.Fill;
        Duzen.Root.GroupBordersVisible = false;
        Duzen.OptionsItemText.TextAlignMode = TextAlignMode.AlignInGroups;

        _kaydet.ImageOptions.ImageUri.Uri = "Save;Size16x16";
        _iptal.ImageOptions.ImageUri.Uri = "Cancel;Size16x16";

        Controls.Add(Duzen);
        Controls.Add(DugmePaneliOlustur());
        Duzen.BringToFront(); // Dock sırası: alttaki panel önce yerleşir, kalan alanı layout doldurur.

        AcceptButton = _kaydet;
        CancelButton = _iptal;

        _kaydet.Click += async (_, _) => await KaydetAsync();
        Load += async (_, _) => await EkVerileriYukleAsync();
    }

    // ---------------- Alt sınıfların doldurduğu kısımlar ----------------

    /// <summary>Form değerlerini nesneye aktarır, servise kaydeder ve kaydın Id'sini döner.</summary>
    protected abstract Task<int> KaydetCoreAsync();

    /// <summary>Form açılırken servisten gelmesi gereken veriler (açılır listeler, alt listeler).</summary>
    protected virtual Task YukleAsync() => Task.CompletedTask;

    // ---------------- Yardımcılar ----------------

    /// <summary>Domain'deki property adını, hatanın gösterileceği editörle eşler.</summary>
    protected void AlanEsle(string alanAdi, BaseEdit editor) => _alanEditorleri[alanAdi] = editor;

    protected void Zorunlu(BaseEdit editor, string mesaj)
        => Dogrulayici.SetValidationRule(editor, new ConditionValidationRule
        {
            ConditionOperator = ConditionOperator.IsNotBlank,
            ErrorText = mesaj,
            ErrorType = ErrorType.Critical
        });

    protected void SifirdanBuyuk(BaseEdit editor, string mesaj)
        => Dogrulayici.SetValidationRule(editor, new ConditionValidationRule
        {
            ConditionOperator = ConditionOperator.Greater,
            Value1 = 0m,
            ErrorText = mesaj,
            ErrorType = ErrorType.Critical
        });

    protected static SpinEdit SayiEditoru(decimal min, decimal max, string bicim = "N0", decimal artis = 1)
    {
        var editor = new SpinEdit();
        editor.Properties.MinValue = min;
        editor.Properties.MaxValue = max;
        editor.Properties.Increment = artis;
        editor.Properties.IsFloatValue = bicim != "N0";
        editor.Properties.DisplayFormat.FormatType = FormatType.Numeric;
        editor.Properties.DisplayFormat.FormatString = bicim;

        // Ondalıklı kutularda düzenleme maskesi, kesir yokken ondalık ayıracını gizlesin:
        // aksi halde boş (0) kutu odaklanınca Türkçe ayarlarda "0," görünür.
        if (editor.Properties.IsFloatValue)
            editor.Properties.MaskSettings.Configure<MaskSettings.Numeric>(maske =>
            {
                maske.MaskExpression = bicim;
                maske.AutoHideDecimalSeparator = true;
            });

        return editor;
    }

    /// <summary>
    /// İsteğe bağlı sayı kutusu: 0 "belirtilmedi" demektir ve kutu odakta değilken
    /// 0 yerine verilen metni (ör. "Fark etmez") gösterir. Değer SifirsaNull ile okunur.
    /// </summary>
    protected static SpinEdit IstegeBagliSayi(decimal max, decimal artis, string bosMetin)
    {
        var editor = SayiEditoru(0, max, "N0", artis);
        // Özel sayı biçiminin üçüncü bölümü sıfır değerinde kullanılır.
        editor.Properties.DisplayFormat.FormatString = $"#,##0;-#,##0;'{bosMetin}'";
        return editor;
    }

    protected static decimal? SifirsaNull(decimal deger) => deger > 0 ? deger : null;

    /// <summary>
    /// Bir gruba yan yana iki (veya daha fazla) alan ekler. Başlığı null olan
    /// alanlarda etiket gizlenir; onay kutuları kendi metnini taşır.
    /// </summary>
    protected static void IkiliSatir(LayoutControlGroup grup, string? solBaslik, Control sol,
        string? sagBaslik = null, params Control[] saglar)
    {
        var onceki = grup.AddItem(solBaslik ?? string.Empty, sol);
        onceki.TextVisible = solBaslik is not null;

        for (var i = 0; i < saglar.Length; i++)
        {
            var baslik = i == 0 ? sagBaslik : null;
            onceki = grup.AddItem(baslik ?? string.Empty, saglar[i], onceki, InsertType.Right);
            onceki.TextVisible = baslik is not null;
        }
    }

    protected static string? BosIseNull(string? metin)
        => string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();

    // ---------------- Sabit akış ----------------

    private async Task EkVerileriYukleAsync()
    {
        try
        {
            await YukleAsync();
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, "Form verileri yüklenemedi", ex);
        }
    }

    private async Task KaydetAsync()
    {
        foreach (var editor in _alanEditorleri.Values) editor.ErrorText = string.Empty;

        if (!Dogrulayici.Validate())
        {
            Dogrulayici.GetInvalidControls().FirstOrDefault()?.Focus();
            return;
        }

        try
        {
            _kaydet.Enabled = false;
            UseWaitCursor = true;

            KaydedilenId = await KaydetCoreAsync();
            DialogResult = DialogResult.OK;
        }
        catch (GecersizVeriException ex)
        {
            AlanHatasiGoster(ex);
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, "Kaydedilemedi", ex);
        }
        finally
        {
            _kaydet.Enabled = true;
            UseWaitCursor = false;
        }
    }

    /// <summary>
    /// Domain'den gelen doğrulama hatasını, alan biliniyorsa o editörün yanında,
    /// bilinmiyorsa mesaj kutusunda gösterir.
    /// </summary>
    protected void AlanHatasiGoster(GecersizVeriException ex)
    {
        if (ex.AlanAdi is not null && _alanEditorleri.TryGetValue(ex.AlanAdi, out var editor))
        {
            editor.ErrorText = ex.Message;
            editor.Focus();
            return;
        }

        Mesajlar.Hata(this, "Geçersiz bilgi", ex);
    }

    /// <summary>
    /// Kaydet ve İptal düğmeleri, layout kaydırılsa bile her zaman görünsün
    /// diye formun altına sabitlenmiş ayrı bir panelde durur.
    /// </summary>
    private PanelControl DugmePaneliOlustur()
    {
        var panel = new PanelControl
        {
            Dock = DockStyle.Bottom,
            Height = 52,
            BorderStyle = BorderStyles.NoBorder
        };

        _iptal.Size = _kaydet.Size = new Size(110, 32);
        _iptal.Anchor = _kaydet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _iptal.Location = new Point(panel.Width - _iptal.Width - 16, 8);
        _kaydet.Location = new Point(_iptal.Left - _kaydet.Width - 8, 8);

        panel.Controls.Add(_kaydet);
        panel.Controls.Add(_iptal);
        return panel;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) Dogrulayici.Dispose();
        base.Dispose(disposing);
    }
}

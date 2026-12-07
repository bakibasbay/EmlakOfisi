using System.Globalization;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace EmlakOfisi.UI;

/// <summary>
/// İlan, danışman ve müşteri listelerinin ortak atası (generic + soyut).
/// Grid kurulumu, arama paneli, çift tıklamayla düzenleme, silme onayı,
/// Excel'e aktarma ve hata gösterimi burada bir kez yazılır.
/// Alt sınıflar yalnızca kendilerine özgü kısımları doldurur:
/// verinin nereden geldiği, sütunlar, hangi formun açılacağı ve silme işlemi.
/// </summary>
/// <typeparam name="TOge">Grid'de gösterilen satır tipi (ör. EmlakListeOgesi).</typeparam>
public abstract class KayitListesi<TOge> : XtraUserControl, IKayitListesi where TOge : class
{
    private static readonly CultureInfo Turkce = new("tr-TR");

    protected readonly GridControl Grid = new();
    protected readonly GridView View;

    public abstract string KayitAdi { get; }

    /// <summary>Excel dosya adının başı (ör. "Portfoy").</summary>
    protected abstract string DisaAktarimAdi { get; }

    public int KayitSayisi { get; private set; }

    public event EventHandler? KayitSayisiDegisti;

    /// <summary>Bir kayıt eklendi, düzenlendi veya silindi (yalnızca listeden yapılan işlemler).</summary>
    public event EventHandler? KayitlarDegisti;

    /// <summary>"ilan" -> "İlan": mesaj başlıklarında kullanılır.</summary>
    protected string KayitBasligi => KayitAdi[..1].ToUpper(Turkce) + KayitAdi[1..];

    protected TOge? Secili => View.GetFocusedRow() as TOge;

    /// <summary>Seçili kaydın Id'si; seçim yoksa null.</summary>
    public int? SeciliId => Secili is { } secili ? IdAl(secili) : null;

    protected KayitListesi()
    {
        View = new GridView(Grid);
        Grid.Dock = DockStyle.Fill;
        Grid.MainView = View;

        View.OptionsBehavior.Editable = false;
        View.OptionsView.ShowAutoFilterRow = true;
        View.OptionsView.ShowGroupPanel = true;
        View.OptionsFind.AlwaysVisible = true;
        View.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
        View.OptionsSelection.EnableAppearanceFocusedCell = false;

        // Bir kayıt satırına çift tıklamak düzenleme formunu açar.
        View.DoubleClick += async (_, _) =>
        {
            var hit = View.CalcHitInfo(Grid.PointToClient(MousePosition));
            if (hit.InRow && View.IsDataRow(hit.RowHandle))
                await DuzenleAsync();
        };

        Controls.Add(Grid);
    }

    // ---------------- Alt sınıfların doldurduğu kısımlar ----------------

    protected abstract Task<List<TOge>> VerileriGetirAsync();

    protected abstract int IdAl(TOge oge);

    /// <summary>Sütun başlıkları, biçimler ve koşullu biçimlendirme (ilk yüklemede bir kez).</summary>
    protected abstract void SutunlariDuzenle();

    /// <summary>
    /// Yeni kayıt (secili null) veya düzenleme formunu açar.
    /// Kaydedilirse kaydın Id'sini, vazgeçilirse null döner.
    /// </summary>
    protected abstract Task<int?> FormAcAsync(TOge? secili);

    protected abstract string SilmeOnayMetni(TOge oge);

    protected abstract Task KaydiSilAsync(TOge oge);

    // ---------------- Ortak işlemler ----------------

    /// <summary>
    /// Listeyi yeniden yükler. Odaklanacak kayıt verilmezse,
    /// yüklemeden önce seçili olan kayıt yeniden seçilir.
    /// </summary>
    public async Task YukleAsync(int? odaklanacakId = null)
    {
        odaklanacakId ??= Secili is { } secili ? IdAl(secili) : null;

        try
        {
            UseWaitCursor = true;
            var kayitlar = await VerileriGetirAsync();

            var ilkYukleme = Grid.DataSource is null;
            Grid.DataSource = kayitlar;
            if (ilkYukleme)
            {
                View.OptionsFind.FindNullPrompt = $"{KayitBasligi} ara...";
                if (View.Columns["Id"] is { } id) id.Visible = false;
                SutunlariDuzenle();
            }

            if (odaklanacakId is { } aranan)
                SatiriSec(aranan);

            KayitSayisi = kayitlar.Count;
            KayitSayisiDegisti?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(FindForm(), $"{KayitBasligi} listesi yüklenemedi", ex);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    public async Task YeniAsync()
    {
        try
        {
            if (await FormAcAsync(null) is { } id)
                await DegisiklikSonrasiYukleAsync(id);
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(FindForm(), $"Yeni {KayitAdi} formu açılamadı", ex);
        }
    }

    public async Task DuzenleAsync()
    {
        if (Secili is not { } secili)
        {
            Mesajlar.Bilgi(FindForm(), $"Lütfen düzenlemek için bir {KayitAdi} seçin.");
            return;
        }

        try
        {
            if (await FormAcAsync(secili) is { } id)
                await DegisiklikSonrasiYukleAsync(id);
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(FindForm(), $"{KayitBasligi} açılamadı", ex);
        }
    }

    public async Task SilAsync()
    {
        if (Secili is not { } secili)
        {
            Mesajlar.Bilgi(FindForm(), $"Lütfen silmek için bir {KayitAdi} seçin.");
            return;
        }

        if (!Mesajlar.Onayla(FindForm(), SilmeOnayMetni(secili), $"{KayitBasligi} Sil"))
            return;

        try
        {
            await KaydiSilAsync(secili);
            await DegisiklikSonrasiYukleAsync(null);
        }
        catch (Exception ex)
        {
            // Servisin fırlattığı IsKuraliException (ör. ilanı olan danışman)
            // burada uyarı olarak, anlaşılır mesajıyla gösterilir.
            Mesajlar.Hata(FindForm(), $"{KayitBasligi} silinemedi", ex);
        }
    }

    public void ExceleAktar()
    {
        using var dialog = new XtraSaveFileDialog
        {
            Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
            FileName = $"{DisaAktarimAdi}_{DateTime.Today:yyyyMMdd}.xlsx"
        };
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;

        try
        {
            Grid.ExportToXlsx(dialog.FileName);
            Mesajlar.Bilgi(FindForm(), "Liste Excel dosyasına aktarıldı.");
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(FindForm(), "Dışa aktarma başarısız", ex);
        }
    }

    // ---------------- Alt sınıflar için yardımcılar ----------------

    /// <summary>Kayıt eklendikten/düzenlendikten/silindikten sonra listeyi yeniler ve olayı bildirir.</summary>
    protected async Task DegisiklikSonrasiYukleAsync(int? odaklanacakId)
    {
        await YukleAsync(odaklanacakId);
        KayitlarDegisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Başka bir formun içinde (ör. müşteri formundaki sekmeler) kullanılan küçük listeler için:
    /// gruplama paneli, arama paneli ve otomatik filtre satırı gizlenir.
    /// Sütun başlıklarındaki filtre ve sıralama kullanılmaya devam eder.
    /// </summary>
    protected void SadeGorunum()
    {
        View.OptionsView.ShowGroupPanel = false;
        View.OptionsView.ShowAutoFilterRow = false;
        View.OptionsView.ShowIndicator = false;
        View.OptionsFind.AlwaysVisible = false;
    }

    /// <summary>Formu ana pencerenin üstünde modal açar; kaydedildiyse Id döner.</summary>
    protected int? FormuGoster(KayitFormu form)
    {
        using (form)
            return form.ShowDialog(FindForm()) == DialogResult.OK ? form.KaydedilenId : null;
    }

    protected void Sutun(string alan, string baslik, string? bicim = null, int sira = -1)
    {
        if (View.Columns[alan] is not { } sutun) return;
        sutun.Caption = baslik;
        if (bicim is not null)
        {
            sutun.DisplayFormat.FormatType = FormatType.Custom;
            sutun.DisplayFormat.FormatString = bicim;
        }
        if (sira >= 0) sutun.VisibleIndex = sira;
    }

    /// <summary>
    /// ColumnAutoWidth açıkken grid sütunları orantılı daraltır; kısa ve
    /// sabit içerikli sütunlar içeriğe göre ölçülüp sabitlenir.
    /// </summary>
    protected void SutunuSabitle(string alan, int enAz)
    {
        if (View.Columns[alan] is not { } sutun) return;
        sutun.MinWidth = enAz;
        sutun.Width = Math.Max(sutun.GetBestWidth(), enAz);
        sutun.OptionsColumn.FixedWidth = true;
    }

    private void SatiriSec(int id)
    {
        var satir = View.LocateByValue("Id", id);
        if (!View.IsValidRowHandle(satir)) return;
        View.FocusedRowHandle = satir;
        View.MakeRowVisible(satir);
    }
}

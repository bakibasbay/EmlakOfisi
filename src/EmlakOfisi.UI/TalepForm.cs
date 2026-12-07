using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using EmlakOfisi.Business;
using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Enums;

namespace EmlakOfisi.UI;

/// <summary>
/// Müşteri talebi ekleme ve düzenleme formu. Ölçütlerin hepsi isteğe bağlıdır:
/// boş bırakılan (0 / "Fark etmez") ölçüt uygun ilan aramasında dikkate alınmaz.
/// Negatif değerler Talep'in setter'larında, alt/üst fiyat tutarlılığı TalepServisi'nde denetlenir.
/// </summary>
public class TalepForm : KayitFormu
{
    private const string FarkEtmez = "Fark etmez";

    private readonly int _musteriId;
    private readonly Talep? _mevcut;

    private readonly ComboBoxEdit _durum = new();
    private readonly ComboBoxEdit _tur = new();
    private readonly SpinEdit _minFiyat = IstegeBagliSayi(100_000_000_000m, 50_000, FarkEtmez);
    private readonly SpinEdit _maxFiyat = IstegeBagliSayi(100_000_000_000m, 50_000, FarkEtmez);
    private readonly SpinEdit _odaSayisi = IstegeBagliSayi(20, 1, FarkEtmez);
    private readonly SpinEdit _minMetrekare = IstegeBagliSayi(10_000_000m, 10, FarkEtmez);
    private readonly TextEdit _il = new();
    private readonly TextEdit _ilce = new();
    private readonly CheckEdit _aktif = new() { Text = "Talep aktif (müşteri hâlâ arıyor)" };

    /// <param name="musteriId">Talebin sahibi olan müşteri.</param>
    /// <param name="mevcut">Düzenlenecek talep; null ise yeni talep eklenir.</param>
    public TalepForm(int musteriId, Talep? mevcut = null)
    {
        _musteriId = musteriId;
        _mevcut = mevcut;

        Text = mevcut is null ? "Yeni Talep" : "Talebi Düzenle";
        Size = new Size(720, 600);
        MinimumSize = new Size(620, 560);

        EditorleriHazirla();
        DuzeniOlustur();

        AlanEsle(nameof(Talep.MinFiyat), _minFiyat);
        AlanEsle(nameof(Talep.MaxFiyat), _maxFiyat);
        AlanEsle(nameof(Talep.OdaSayisi), _odaSayisi);
        AlanEsle(nameof(Talep.MinMetrekare), _minMetrekare);

        if (mevcut is null)
        {
            _durum.SelectedIndex = 0;
            _tur.SelectedIndex = 0;
            _aktif.Checked = true;
        }
        else
        {
            FormuDoldur(mevcut);
        }
    }

    private void EditorleriHazirla()
    {
        _durum.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _durum.Properties.Items.AddRange(new[] { FarkEtmez, "Satılık", "Kiralık" });

        _tur.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _tur.Properties.Items.Add(FarkEtmez);
        _tur.Properties.Items.AddRange(EmlakFabrikasi.Turler.ToArray());

        _maxFiyat.ToolTip = "Kiralık taleplerde aylık kira üst sınırıdır.";
        _odaSayisi.ToolTip = "Salon hariç en az oda sayısı (yalnızca daire ve müstakil evde aranır).";
        _il.Properties.MaxLength = 50;
        _ilce.Properties.MaxLength = 50;
        _il.Properties.NullValuePrompt = "Her yer";
        _ilce.Properties.NullValuePrompt = "Her yer";
    }

    private void DuzeniOlustur()
    {
        Duzen.BeginUpdate();
        var kok = Duzen.Root;

        var aranan = kok.AddGroup("Aranan Taşınmaz");
        IkiliSatir(aranan, "Satılık / Kiralık", _durum, "Tür", _tur);

        var olcutler = kok.AddGroup("Fiyat ve Özellikler");
        IkiliSatir(olcutler, "Alt fiyat (₺)", _minFiyat, "Üst fiyat (₺)", _maxFiyat);
        IkiliSatir(olcutler, "En az oda", _odaSayisi, "En az alan (m²)", _minMetrekare);

        var konum = kok.AddGroup("Konum");
        IkiliSatir(konum, "İl", _il, "İlçe", _ilce);

        kok.AddItem(string.Empty, _aktif).TextVisible = false;

        var ipucu = new LabelControl
        {
            Text = "Boş bırakılan ölçütler (0 / Fark etmez) uygun ilan aramasında dikkate alınmaz.",
            AllowHtmlString = false
        };
        ipucu.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
        kok.AddItem(string.Empty, ipucu).TextVisible = false;
        kok.AddItem(new EmptySpaceItem());

        Duzen.EndUpdate();
    }

    private void FormuDoldur(Talep talep)
    {
        _durum.SelectedIndex = talep.IstenenDurum switch
        {
            EmlakDurumu.Satilik => 1,
            EmlakDurumu.Kiralik => 2,
            _ => 0
        };

        var turSirasi = string.IsNullOrWhiteSpace(talep.IstenenTur) ? -1 : _tur.Properties.Items.IndexOf(talep.IstenenTur);
        _tur.SelectedIndex = turSirasi > 0 ? turSirasi : 0;

        _minFiyat.Value = talep.MinFiyat ?? 0;
        _maxFiyat.Value = talep.MaxFiyat ?? 0;
        _odaSayisi.Value = talep.OdaSayisi ?? 0;
        _minMetrekare.Value = (decimal)(talep.MinMetrekare ?? 0);
        _il.Text = talep.Il;
        _ilce.Text = talep.Ilce;
        _aktif.Checked = talep.Aktif;
    }

    protected override async Task<int> KaydetCoreAsync()
    {
        var talep = _mevcut ?? new Talep { MusteriId = _musteriId };
        talep.Musteri = null; // Güncellemede müşteri kaydı da güncellenmeye çalışılmasın.

        talep.IstenenDurum = _durum.SelectedIndex switch
        {
            1 => EmlakDurumu.Satilik,
            2 => EmlakDurumu.Kiralik,
            _ => null
        };
        talep.IstenenTur = _tur.SelectedIndex > 0 ? _tur.Text : null;
        talep.MinFiyat = SifirsaNull(_minFiyat.Value);
        talep.MaxFiyat = SifirsaNull(_maxFiyat.Value);
        talep.OdaSayisi = SifirsaNull(_odaSayisi.Value) is { } oda ? (int)oda : null;
        talep.MinMetrekare = SifirsaNull(_minMetrekare.Value) is { } alan ? (double)alan : null;
        talep.Il = BosIseNull(_il.Text);
        talep.Ilce = BosIseNull(_ilce.Text);
        talep.Aktif = _aktif.Checked;

        if (_mevcut is null) await Servisler.Talep.EkleAsync(talep);
        else await Servisler.Talep.GuncelleAsync(talep);

        return talep.Id;
    }
}

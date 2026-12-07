using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Helpers;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace EmlakOfisi.UI;

/// <summary>
/// Ana pencere: üstte Ribbon menü, ortada seçili sayfanın listesi,
/// altta durum çubuğu. Her veri sayfası (Portföy, Danışmanlar, Müşteriler)
/// bir IKayitListesi'ne bağlıdır; düğmeler komutu hangi liste açıksa ona iletir.
/// Form iş mantığı içermez.
/// </summary>
public class AnaForm : RibbonForm
{
    private readonly RibbonControl _ribbon = new();
    private readonly RibbonStatusBar _durumCubugu = new();
    private readonly BarStaticItem _kayitSayisi = new();
    private readonly PanelControl _icerik = new() { BorderStyle = BorderStyles.NoBorder };

    private readonly IlanListesi _ilanlar = new();
    private readonly DanismanListesi _danismanlar = new();
    private readonly MusteriListesi _musteriler = new();

    /// <summary>Ribbon sayfası -> o sayfada gösterilen liste.</summary>
    private readonly Dictionary<RibbonPage, IKayitListesi> _sayfaListeleri = new();

    private IKayitListesi? _aktifListe;

    public AnaForm()
    {
        Text = "Emlak Ofisi Portföy Yönetimi";
        Size = new Size(1300, 760);
        StartPosition = FormStartPosition.CenterScreen;

        VeriSayfasiEkle("Portföy", "İlanlar", "Yeni İlan", _ilanlar);
        VeriSayfasiEkle("Danışmanlar", "Danışmanlar", "Yeni Danışman", _danismanlar);
        VeriSayfasiEkle("Müşteriler", "Müşteriler", "Yeni Müşteri", _musteriler);
        _ribbon.Pages.Add(GorunumSayfasiOlustur());

        _ribbon.ShowApplicationButton = DefaultBoolean.False;
        _ribbon.ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden;

        _durumCubugu.Ribbon = _ribbon;
        _ribbon.Items.Add(_kayitSayisi);
        _durumCubugu.ItemLinks.Add(_kayitSayisi);

        foreach (var liste in _sayfaListeleri.Values)
        {
            var kontrol = (Control)liste;
            kontrol.Dock = DockStyle.Fill;
            kontrol.Visible = false;
            _icerik.Controls.Add(kontrol);
            liste.KayitSayisiDegisti += (_, _) => DurumCubugunuGuncelle();
        }

        // Dock sırası: önce dolduran içerik, sonra alt çubuk ve üst ribbon.
        _icerik.Dock = DockStyle.Fill;
        Controls.Add(_icerik);
        Controls.Add(_durumCubugu);
        Controls.Add(_ribbon);
        _icerik.BringToFront();

        Ribbon = _ribbon;
        StatusBar = _durumCubugu;

        // Görünüm sayfasına geçince son açık liste ekranda kalır.
        _ribbon.SelectedPageChanged += async (_, _) =>
        {
            if (_ribbon.SelectedPage is { } sayfa && _sayfaListeleri.TryGetValue(sayfa, out var liste))
                await ListeyiGosterAsync(liste);
        };

        Load += async (_, _) => await ListeyiGosterAsync(_ilanlar);
    }

    // ---------------- Ribbon ----------------

    private void VeriSayfasiEkle(string sayfaAdi, string grupAdi, string yeniBasligi, IKayitListesi liste)
    {
        var kayitlar = new RibbonPageGroup(grupAdi);
        kayitlar.ItemLinks.Add(Dugme("Yenile", "Refresh", async () => await liste.YukleAsync()));
        kayitlar.ItemLinks.Add(Dugme(yeniBasligi, "AddItem", async () => await liste.YeniAsync()));
        kayitlar.ItemLinks.Add(Dugme("Düzenle", "Edit", async () => await liste.DuzenleAsync()));
        kayitlar.ItemLinks.Add(Dugme("Sil", "Delete", async () => await liste.SilAsync()));

        var disaAktar = new RibbonPageGroup("Dışa Aktar");
        disaAktar.ItemLinks.Add(Dugme("Excel'e Aktar", "ExportToXLSX", liste.ExceleAktar));

        var sayfa = new RibbonPage(sayfaAdi);
        sayfa.Groups.Add(kayitlar);
        sayfa.Groups.Add(disaAktar);
        _ribbon.Pages.Add(sayfa);
        _sayfaListeleri[sayfa] = liste;
    }

    /// <summary>
    /// Tema ve renk paletini çalışırken değiştirmeye yarayan hazır DevExpress öğeleri.
    /// Seçim UserLookAndFeel.Default'a uygulanır, açık tüm formlar anında güncellenir;
    /// GorunumAyarlari seçimi bir sonraki açılış için kaydeder.
    /// </summary>
    private RibbonPage GorunumSayfasiOlustur()
    {
        var tema = new SkinDropDownButtonItem(_ribbon.Manager) { Caption = "Tema" };
        var palet = new SkinPaletteDropDownButtonItem(_ribbon.Manager) { Caption = "Renk Paleti" };
        foreach (var oge in new BarItem[] { tema, palet })
        {
            oge.RibbonStyle = RibbonItemStyles.Large;
            _ribbon.Items.Add(oge);
        }

        var grup = new RibbonPageGroup("Tema");
        grup.ItemLinks.Add(tema);
        grup.ItemLinks.Add(palet);

        var sayfa = new RibbonPage("Görünüm");
        sayfa.Groups.Add(grup);
        return sayfa;
    }

    private BarButtonItem Dugme(string baslik, string ikon, Action tiklaninca)
    {
        var dugme = new BarButtonItem(_ribbon.Manager, baslik);
        dugme.ImageOptions.ImageUri.Uri = ikon;
        dugme.RibbonStyle = RibbonItemStyles.Large;
        dugme.ItemClick += (_, _) => tiklaninca();
        _ribbon.Items.Add(dugme);
        return dugme;
    }

    // ---------------- Liste geçişi ----------------

    /// <summary>
    /// Seçilen listeyi öne getirir ve verisini tazeler (başka sayfada yapılan
    /// değişiklikler, ör. ilan eklenince danışmanın ilan sayısı, hemen görünsün).
    /// </summary>
    private async Task ListeyiGosterAsync(IKayitListesi liste)
    {
        foreach (var diger in _sayfaListeleri.Values)
            ((Control)diger).Visible = ReferenceEquals(diger, liste);

        _aktifListe = liste;
        DurumCubugunuGuncelle();
        await liste.YukleAsync();
    }

    private void DurumCubugunuGuncelle()
        => _kayitSayisi.Caption = _aktifListe is null
            ? string.Empty
            : $"Toplam {_aktifListe.KayitSayisi} {_aktifListe.KayitAdi}";
}

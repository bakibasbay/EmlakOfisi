using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Helpers;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;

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

    private readonly OzetPaneli _ozet = new();
    private readonly IlanListesi _ilanlar = new();
    private readonly DanismanListesi _danismanlar = new();
    private readonly MusteriListesi _musteriler = new();

    /// <summary>Ribbon sayfası -> o sayfada gösterilen içerik (özet paneli veya bir kayıt listesi).</summary>
    private readonly Dictionary<RibbonPage, Control> _sayfaIcerikleri = new();

    private Control? _aktifIcerik;

    public AnaForm()
    {
        Text = "Emlak Ofisi Portföy Yönetimi";
        Size = new Size(1300, 800);
        StartPosition = FormStartPosition.CenterScreen;
        // Özet sayfasındaki sayaç, grafik ve liste birlikte sığsın diye tam ekran açılır.
        WindowState = FormWindowState.Maximized;

        var ozet = OzetSayfasiEkle();
        var portfoy = VeriSayfasiEkle("Portföy", "İlanlar", "Yeni İlan", _ilanlar);
        portfoy.Groups.Insert(1, YapayZekaGrubuOlustur());
        VeriSayfasiEkle("Danışmanlar", "Danışmanlar", "Yeni Danışman", _danismanlar);
        VeriSayfasiEkle("Müşteriler", "Müşteriler", "Yeni Müşteri", _musteriler);
        _ribbon.Pages.Add(GorunumSayfasiOlustur());

        _ribbon.ShowApplicationButton = DefaultBoolean.False;
        _ribbon.ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden;

        _durumCubugu.Ribbon = _ribbon;
        _ribbon.Items.Add(_kayitSayisi);
        _durumCubugu.ItemLinks.Add(_kayitSayisi);

        foreach (var kontrol in _sayfaIcerikleri.Values)
        {
            kontrol.Dock = DockStyle.Fill;
            kontrol.Visible = false;
            _icerik.Controls.Add(kontrol);
        }
        foreach (var liste in _sayfaIcerikleri.Values.OfType<IKayitListesi>())
            liste.KayitSayisiDegisti += (_, _) => DurumCubugunuGuncelle();
        _ozet.Yuklendi += (_, _) => DurumCubugunuGuncelle();

        // Dock sırası: önce dolduran içerik, sonra alt çubuk ve üst ribbon.
        _icerik.Dock = DockStyle.Fill;
        Controls.Add(_icerik);
        Controls.Add(_durumCubugu);
        Controls.Add(_ribbon);
        _icerik.BringToFront();

        Ribbon = _ribbon;
        StatusBar = _durumCubugu;

        // Uygulama Özet sayfasıyla açılır.
        _ribbon.SelectedPage = ozet;

        // Her sayfaya dönüşte içerik tazelenir (ör. Portföy'de ilan silinince Özet'teki sayılar).
        // Görünüm sayfasına geçince son açık içerik ekranda kalır.
        _ribbon.SelectedPageChanged += async (_, _) =>
        {
            if (_ribbon.SelectedPage is { } sayfa && _sayfaIcerikleri.TryGetValue(sayfa, out var icerik))
                await IcerigiGosterAsync(icerik);
        };

        Load += async (_, _) => await IcerigiGosterAsync(_ozet);
    }

    // ---------------- Ribbon ----------------

    /// <summary>En baştaki "Özet" sayfası: sayaçlar, grafikler ve son ilanlar (OzetPaneli).</summary>
    private RibbonPage OzetSayfasiEkle()
    {
        var grup = new RibbonPageGroup("Özet");
        grup.ItemLinks.Add(Dugme("Yenile", "Refresh", async () => await _ozet.YukleAsync()));

        var sayfa = new RibbonPage("Özet");
        sayfa.Groups.Add(grup);
        _ribbon.Pages.Add(sayfa);
        _sayfaIcerikleri[sayfa] = _ozet;
        return sayfa;
    }

    private RibbonPage VeriSayfasiEkle(string sayfaAdi, string grupAdi, string yeniBasligi, IKayitListesi liste)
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
        _sayfaIcerikleri[sayfa] = (Control)liste;
        return sayfa;
    }

    /// <summary>
    /// Portföy sayfasındaki doğal dil araması: cümle kutusu (Enter ile de aranır),
    /// "Yapay Zeka ile Ara" ve "Filtreyi Temizle". Asıl iş IlanListesi'ndedir.
    /// </summary>
    private RibbonPageGroup YapayZekaGrubuOlustur()
    {
        var kutuAyari = new RepositoryItemTextEdit
        {
            MaxLength = 300,
            NullValuePrompt = "Örn: 3+1, 4 milyon altı, Elazığ merkezde daire",
            NullValuePromptShowForEmptyValue = true
        };
        _ribbon.RepositoryItems.Add(kutuAyari);

        var aramaKutusu = new BarEditItem(_ribbon.Manager, kutuAyari)
        {
            Caption = "Ne arıyorsunuz?",
            EditWidth = 380
        };
        _ribbon.Items.Add(aramaKutusu);

        var ara = Dugme("Yapay Zeka ile Ara", "Find", async () =>
        {
            _ribbon.Manager.ActiveEditItemLink?.PostEditor(); // kutuda yazılmakta olan metni al
            await _ilanlar.YapayZekaIleAraAsync(aramaKutusu.EditValue as string);
        });

        var temizle = Dugme("Filtreyi Temizle", "ClearFilter", async () => await _ilanlar.FiltreyiTemizleAsync());
        temizle.Enabled = false;
        _ilanlar.FiltreDegisti += (_, _) => temizle.Enabled = _ilanlar.FiltreliMi;

        // Kutudayken Enter'a basmak da arar (Enter, "ding" sesi çıkmasın diye bastırılır).
        kutuAyari.KeyDown += async (gonderen, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = true;
            e.SuppressKeyPress = true;
            await _ilanlar.YapayZekaIleAraAsync((gonderen as BaseEdit)?.Text);
        };

        var grup = new RibbonPageGroup("Yapay Zeka ile Ara");
        grup.ItemLinks.Add(aramaKutusu);
        grup.ItemLinks.Add(ara);
        grup.ItemLinks.Add(temizle);
        return grup;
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

    // ---------------- Sayfa geçişi ----------------

    /// <summary>
    /// Seçilen içeriği öne getirir ve verisini tazeler (başka sayfada yapılan
    /// değişiklikler, ör. ilan eklenince Özet'teki sayaçlar veya danışmanın
    /// ilan sayısı, hemen görünsün).
    /// </summary>
    private async Task IcerigiGosterAsync(Control icerik)
    {
        foreach (var diger in _sayfaIcerikleri.Values)
            diger.Visible = ReferenceEquals(diger, icerik);

        _aktifIcerik = icerik;
        DurumCubugunuGuncelle();

        switch (icerik)
        {
            case OzetPaneli ozet:
                await ozet.YukleAsync();
                break;
            case IKayitListesi liste:
                await liste.YukleAsync();
                break;
        }
    }

    private void DurumCubugunuGuncelle()
        => _kayitSayisi.Caption = _aktifIcerik switch
        {
            OzetPaneli ozet => ozet.DurumMetni,
            IKayitListesi liste => $"Toplam {liste.KayitSayisi} {liste.KayitAdi}",
            _ => string.Empty
        };
}

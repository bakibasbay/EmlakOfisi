using System.Globalization;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using EmlakOfisi.Business;
using EmlakOfisi.Business.Modeller;

namespace EmlakOfisi.UI;

/// <summary>
/// "Özet" sayfası (dashboard): üstte dört sayaç kutusu (TileControl), ortada türe göre
/// dağılım (halka grafik) ve danışman başına ilan sayısı (sütun grafik), altta son
/// eklenen ilanlar. Tüm veriler tek çağrıyla IstatistikServisi'nden gelir; panel
/// yalnızca gösterir. Renkler seçili temadan okunur, tema değişince yeniden uygulanır.
/// </summary>
public class OzetPaneli : XtraUserControl
{
    private static readonly CultureInfo Turkce = new("tr-TR");

    /// <summary>Sayaç kutularının yüksekliği.</summary>
    private const int KutuYuksekligi = 110;

    private const int GrafikEnAzYukseklik = 160;

    private readonly LayoutControl _yerlesim = new() { Dock = DockStyle.Fill };
    private readonly TileControl _sayaclar = new();
    private readonly ChartControl _turGrafigi = new();
    private readonly ChartControl _danismanGrafigi = new();
    private readonly GridControl _sonIlanlar = new();
    private readonly GridView _sonIlanlarView;
    private LayoutControlItem? _sonIlanlarOgesi;

    private readonly SayacKutusu _toplam;
    private readonly SayacKutusu _satilik;
    private readonly SayacKutusu _kiralik;
    private readonly SayacKutusu _musteri;

    /// <summary>Üst üste gelen yüklemelerde yalnızca en sonuncunun sonucu gösterilir.</summary>
    private int _yuklemeNo;

    /// <summary>Durum çubuğunda gösterilecek metin (ör. son güncelleme saati).</summary>
    public string DurumMetni { get; private set; } = string.Empty;

    /// <summary>Özet her yeniden yüklendiğinde (durum çubuğu için).</summary>
    public event EventHandler? Yuklendi;

    public OzetPaneli()
    {
        _sonIlanlarView = new GridView(_sonIlanlar);

        // Renkler DXSkinColors'tan: temaya göre tonu değişir (WXI'de Primary mavi, Success yeşil...).
        _toplam = new SayacKutusu(_sayaclar, "Toplam İlan", DXSkinColors.FillColors.Primary);
        _satilik = new SayacKutusu(_sayaclar, "Satılık", DXSkinColors.FillColors.Success);
        _kiralik = new SayacKutusu(_sayaclar, "Kiralık", DXSkinColors.FillColors.Question);
        _musteri = new SayacKutusu(_sayaclar, "Müşteri", DXSkinColors.FillColors.Warning);

        SayaclariKur();
        TurGrafiginiKur();
        DanismanGrafiginiKur();
        SonIlanlariKur();
        YerlesimiKur();

        Controls.Add(_yerlesim);

        // Tema veya palet değişince sayaç kutularının renkleri yeniden çözülür.
        UserLookAndFeel.Default.StyleChanged += TemaDegisti;
        Disposed += (_, _) => UserLookAndFeel.Default.StyleChanged -= TemaDegisti;
    }

    // ---------------- Veri ----------------

    /// <summary>Özeti servisten yeniden alır (sayfaya her dönüşte çağrılır).</summary>
    public async Task YukleAsync()
    {
        var no = ++_yuklemeNo;
        try
        {
            UseWaitCursor = true;
            var ozet = await Servisler.Istatistik.OzetGetirAsync();
            if (no != _yuklemeNo) return; // bu arada daha yeni bir yükleme başladı

            Goster(ozet);
            DurumMetni = $"Özet güncellendi: {DateTime.Now:HH:mm:ss}";
            Yuklendi?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            if (no == _yuklemeNo)
                Mesajlar.Hata(FindForm(), "Özet bilgileri yüklenemedi", ex);
        }
        finally
        {
            if (no == _yuklemeNo) UseWaitCursor = false;
        }
    }

    private void Goster(PortfoyOzeti ozet)
    {
        _toplam.Guncelle(ozet.ToplamIlan,
            $"{ozet.YayindakiIlan} yayında · {ozet.KapananIlan} satıldı/kiralandı");
        _satilik.Guncelle(ozet.SatilikSayisi,
            $"Değer: {KisaTutar(ozet.SatilikPortfoyDegeri)} · Ort. m²: {Tutar(ozet.OrtalamaMetrekareFiyati)}");
        _kiralik.Guncelle(ozet.KiralikSayisi,
            ozet.KiralikSayisi > 0 ? $"Ortalama kira: {Tutar(ozet.OrtalamaKira)} / ay" : "Kiralık ilan yok");
        _musteri.Guncelle(ozet.MusteriSayisi, $"{ozet.AktifTalepSayisi} aktif talep");

        NoktalariDoldur(_turGrafigi.Series[0], ozet.TureGoreDagilim);
        NoktalariDoldur(_danismanGrafigi.Series[0], ozet.DanismanaGoreDagilim);
        YEkseniniAyarla(ozet.DanismanaGoreDagilim.Values.DefaultIfEmpty(0).Max());

        _sonIlanlar.DataSource = ozet.SonIlanlar;
    }

    private static void NoktalariDoldur(Series seri, Dictionary<string, int> veriler)
    {
        seri.Points.BeginUpdate();
        seri.Points.Clear();
        foreach (var (ad, sayi) in veriler)
            seri.Points.Add(new SeriesPoint(ad, sayi));
        seri.Points.EndUpdate();
    }

    private static string Tutar(decimal tutar) => string.Format(Turkce, "{0:N0} ₺", tutar);

    /// <summary>Büyük tutarları kısaltır: 45.200.000 -> "45,2 milyon ₺".</summary>
    private static string KisaTutar(decimal tutar) => tutar switch
    {
        >= 1_000_000_000m => string.Format(Turkce, "{0:0.#} milyar ₺", tutar / 1_000_000_000m),
        >= 1_000_000m => string.Format(Turkce, "{0:0.#} milyon ₺", tutar / 1_000_000m),
        _ => Tutar(tutar)
    };

    // ---------------- Sayaç kutuları ----------------

    private void SayaclariKur()
    {
        _sayaclar.Orientation = Orientation.Horizontal;
        _sayaclar.AllowDrag = false;
        _sayaclar.AllowSelectedItem = false;
        _sayaclar.ItemCheckMode = TileItemCheckMode.None;
        _sayaclar.ShowText = false;
        _sayaclar.IndentBetweenItems = 12;
        _sayaclar.Padding = new System.Windows.Forms.Padding(0);
        _sayaclar.ItemPadding = new System.Windows.Forms.Padding(16, 12, 16, 12);
        _sayaclar.HorizontalContentAlignment = HorzAlignment.Near;
        _sayaclar.VerticalContentAlignment = VertAlignment.Top;
        _sayaclar.ScrollMode = TileControlScrollMode.None;

        // Adaptive yerleşim: kutular kontrolün genişliğini eşit paylaşarak doldurur.
        _sayaclar.LayoutMode = TileControlLayoutMode.Adaptive;
        _sayaclar.OptionsAdaptiveLayout.ItemMinSize = new Size(220, KutuYuksekligi);
    }

    private void TemaDegisti(object? sender, EventArgs e) => RenkleriUygula();

    private void RenkleriUygula()
    {
        foreach (var kutu in new[] { _toplam, _satilik, _kiralik, _musteri })
            kutu.RenkleriUygula();
    }

    // ---------------- Grafikler ----------------

    private void TurGrafiginiKur()
    {
        var seri = new Series("İlan sayısı", ViewType.Doughnut)
        {
            LabelsVisibility = DefaultBoolean.True,
            LegendTextPattern = "{A}: {V}",
            ToolTipPointPattern = "{A}: {V} ilan ({VP:P0})"
        };
        seri.Label.TextPattern = "{VP:P0}";
        if (seri.Label is PieSeriesLabel etiket)
            etiket.Position = PieSeriesLabelPosition.Inside;

        if (seri.View is DoughnutSeriesView gorunum)
        {
            gorunum.HoleRadiusPercent = 55;
            gorunum.TotalLabel.Visible = true;
            gorunum.TotalLabel.TextPattern = "{TV}\nilan";
        }

        _turGrafigi.Series.Add(seri);
        _turGrafigi.Legend.Visibility = DefaultBoolean.True;
        _turGrafigi.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Right;
        _turGrafigi.Legend.AlignmentVertical = LegendAlignmentVertical.Center;
        GrafikOrtakAyarlari(_turGrafigi);
    }

    private void DanismanGrafiginiKur()
    {
        var seri = new Series("İlan sayısı", ViewType.Bar)
        {
            LabelsVisibility = DefaultBoolean.True,
            ToolTipPointPattern = "{A}: {V} ilan"
        };
        seri.Label.TextPattern = "{V}";
        _danismanGrafigi.Series.Add(seri);
        _danismanGrafigi.Legend.Visibility = DefaultBoolean.False;

        if (_danismanGrafigi.Diagram is XYDiagram diyagram)
        {
            diyagram.AxisY.WholeRange.AlwaysShowZeroLevel = true;
            diyagram.AxisY.Label.TextPattern = "{V:N0}";
            diyagram.AxisX.Label.ResolveOverlappingOptions.AllowStagger = true;
            diyagram.AxisX.Label.ResolveOverlappingOptions.AllowRotate = true;
        }
        GrafikOrtakAyarlari(_danismanGrafigi);
    }

    /// <summary>İlan sayısı tamsayıdır: küçük değerlerde ızgara 1'er 1'er artar (0,5 gibi ara çizgi olmaz).</summary>
    private void YEkseniniAyarla(int enBuyuk)
    {
        if (_danismanGrafigi.Diagram is not XYDiagram diyagram) return;
        var olcek = diyagram.AxisY.NumericScaleOptions;
        olcek.AutoGrid = enBuyuk > 10;
        if (!olcek.AutoGrid) olcek.GridSpacing = 1;
    }

    private static void GrafikOrtakAyarlari(ChartControl grafik)
    {
        grafik.BorderOptions.Visibility = DefaultBoolean.False;
        grafik.ToolTipEnabled = DefaultBoolean.True;
        grafik.EmptyChartText.Text = "Henüz ilan yok";
        grafik.SelectionMode = ElementSelectionMode.None;
    }

    // ---------------- Son eklenen ilanlar ----------------

    private void SonIlanlariKur()
    {
        _sonIlanlar.MainView = _sonIlanlarView;

        var v = _sonIlanlarView;
        v.OptionsBehavior.AutoPopulateColumns = false;
        v.OptionsBehavior.Editable = false;
        v.OptionsView.ShowGroupPanel = false;
        v.OptionsView.ShowIndicator = false;
        v.OptionsCustomization.AllowFilter = false;
        v.OptionsCustomization.AllowGroup = false;
        v.OptionsMenu.EnableColumnMenu = false;
        v.OptionsSelection.EnableAppearanceFocusedCell = false;
        v.OptionsView.EnableAppearanceEvenRow = true;

        Sutun("Tur", "Tür", 90);
        Sutun("Baslik", "Başlık", 260);
        Sutun("Konum", "Konum", 200);
        Sutun("Fiyat", "Fiyat (₺)", 110, "N0");
        Sutun("Durum", "Durum", 80);
        Sutun("Danisman", "Danışman", 120);
        Sutun("YayinTarihi", "Yayın Tarihi", 90, "dd.MM.yyyy");
        DurumRenkleri.Uygula(v);

        // Çift tıklama ilanı düzenleme formunda açar; kaydedilirse özet tazelenir.
        v.DoubleClick += async (_, _) =>
        {
            var hit = v.CalcHitInfo(_sonIlanlar.PointToClient(MousePosition));
            if (hit.InRow && v.GetRow(hit.RowHandle) is EmlakListeOgesi oge)
                await IlaniAcAsync(oge.Id);
        };
    }

    private void Sutun(string alan, string baslik, int genislik, string? bicim = null)
    {
        var sutun = _sonIlanlarView.Columns.AddVisible(alan, baslik);
        sutun.Width = genislik;
        if (bicim is null) return;
        sutun.DisplayFormat.FormatType = FormatType.Custom;
        sutun.DisplayFormat.FormatString = bicim;
    }

    private async Task IlaniAcAsync(int id)
    {
        try
        {
            var emlak = await Servisler.Emlak.DetayGetirAsync(id);
            using var form = new IlanForm(emlak);
            if (form.ShowDialog(FindForm()) == DialogResult.OK)
                await YukleAsync();
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(FindForm(), "İlan açılamadı", ex);
        }
    }

    // ---------------- Yerleşim ----------------

    /// <summary>
    /// LayoutControl ile: en üstte sayaçlar, ortada yan yana iki grafik,
    /// en altta son ilanlar. Grafikler pencere büyüdükçe genişler.
    /// </summary>
    private void YerlesimiKur()
    {
        _yerlesim.BeginUpdate();
        var kok = _yerlesim.Root;
        kok.GroupBordersVisible = false;
        kok.Padding = new DevExpress.XtraLayout.Utils.Padding(8);

        var sayaclar = kok.AddItem(string.Empty, _sayaclar);
        sayaclar.TextVisible = false;
        SabitYukseklik(sayaclar, KutuYuksekligi);

        var turGrubu = kok.AddGroup("Türe Göre İlan Dağılımı");
        EnAzYukseklik(turGrubu.AddItem(string.Empty, _turGrafigi), GrafikEnAzYukseklik);

        var sonIlanGrubu = kok.AddGroup($"Son Eklenen {IstatistikServisi.SonIlanSayisi} İlan");
        _sonIlanlarOgesi = sonIlanGrubu.AddItem(string.Empty, _sonIlanlar);
        _sonIlanlarOgesi.TextVisible = false;
        SabitYukseklik(_sonIlanlarOgesi, 170); // ilk tahmin; ilk çizimde satır yüksekliğine göre düzeltilir

        // Danışman grafiği tür grafiğinin sağına (son ilanlar alanı tam genişlikte kalır).
        var danismanGrubu = kok.AddGroup("Danışman Başına İlan Sayısı", turGrubu, InsertType.Right);
        EnAzYukseklik(danismanGrubu.AddItem(string.Empty, _danismanGrafigi), GrafikEnAzYukseklik);

        _yerlesim.EndUpdate();

        // Liste tam 5 satır gösterecek kadar yüksek olsun: satır yüksekliği tema, yazı tipi ve
        // DPI'ya göre değiştiğinden sabit sayı yerine çizimden sonra ölçülür.
        _sonIlanlar.Paint += (_, _) => SonIlanlarYuksekliginiAyarla();
    }

    private void SonIlanlarYuksekliginiAyarla()
    {
        if (_sonIlanlarOgesi is null
            || _sonIlanlarView.GetViewInfo() is not GridViewInfo bilgi
            || bilgi.RowsInfo.Count == 0)
            return;

        // Grid'in satır dışı kısmı (başlık, kenarlıklar) + istenen sayıda satır.
        var satir = bilgi.RowsInfo[0].Bounds.Height;
        var satirDisi = _sonIlanlar.Height - bilgi.ViewRects.Rows.Height;
        var fark = satirDisi + satir * IstatistikServisi.SonIlanSayisi + 1 - _sonIlanlar.Height;
        if (fark != 0)
            SabitYukseklik(_sonIlanlarOgesi, _sonIlanlarOgesi.Height + fark);
    }

    private static void SabitYukseklik(LayoutControlItem oge, int yukseklik)
    {
        oge.SizeConstraintsType = SizeConstraintsType.Custom;
        oge.MinSize = new Size(200, yukseklik);
        oge.MaxSize = new Size(0, yukseklik);
    }

    /// <summary>Pencere küçükse grafik ezilmez; LayoutControl kaydırma çubuğu gösterir.</summary>
    private static void EnAzYukseklik(LayoutControlItem oge, int yukseklik)
    {
        oge.TextVisible = false;
        oge.SizeConstraintsType = SizeConstraintsType.Custom;
        oge.MinSize = new Size(200, yukseklik);
        oge.MaxSize = Size.Empty; // üst sınır yok
    }
}

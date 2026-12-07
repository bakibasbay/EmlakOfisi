using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraSplashScreen;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using EmlakOfisi.Business;
using EmlakOfisi.Business.Modeller;
using EmlakOfisi.Domain.Enums;

namespace EmlakOfisi.UI;

/// <summary>
/// Portföy sayfasındaki ilan listesi. Yapay zeka ile arama yapıldığında liste,
/// cümleden çıkarılan ölçütlere (Talep) uyan ilanlarla sınırlanır; uygulanan
/// ölçütler grid'in üstündeki bilgi çubuğunda gösterilir ve oradan temizlenebilir.
/// </summary>
public class IlanListesi : KayitListesi<EmlakListeOgesi>
{
    /// <summary>Bu tutarın üzerindeki fiyatlar listede kalın yazılır.</summary>
    private const decimal BuyukFiyatSiniri = 5_000_000m;

    private const string OrnekCumle = "3+1, 4 milyon altı, Elazığ merkezde daire";

    private readonly PanelControl _filtreCubugu = new()
    {
        Dock = DockStyle.Top,
        Height = 44,
        Visible = false,
        Padding = new Padding(10, 6, 10, 6)
    };
    private readonly LabelControl _filtreMetni = new()
    {
        Dock = DockStyle.Fill,
        AllowHtmlString = true,
        AutoSizeMode = LabelAutoSizeMode.None,
        AutoEllipsis = true
    };
    private readonly SimpleButton _filtreyiTemizle = new()
    {
        Text = "Filtreyi Temizle",
        Dock = DockStyle.Right,
        Width = 140
    };

    /// <summary>Etkin yapay zeka araması; null ise tüm portföy listelenir.</summary>
    private AramaFiltresi? _filtre;
    private bool _araniyor;

    public override string KayitAdi => "ilan";
    protected override string DisaAktarimAdi => "Portfoy";

    public bool FiltreliMi => _filtre is not null;

    /// <summary>Filtre uygulandığında veya temizlendiğinde (Ribbon düğmesinin durumu için).</summary>
    public event EventHandler? FiltreDegisti;

    public IlanListesi()
    {
        _filtreMetni.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        _filtreyiTemizle.ImageOptions.ImageUri.Uri = "ClearFilter;Size16x16";
        _filtreyiTemizle.Click += async (_, _) => await FiltreyiTemizleAsync();

        _filtreCubugu.Controls.Add(_filtreMetni);
        _filtreCubugu.Controls.Add(_filtreyiTemizle);
        Controls.Add(_filtreCubugu);
        Grid.BringToFront(); // Dock sırası: üstteki çubuk önce yerleşir, grid kalan alanı doldurur.

        KayitSayisiDegisti += (_, _) => FiltreCubugunuGuncelle();
    }

    protected override Task<List<EmlakListeOgesi>> VerileriGetirAsync()
        => _filtre is null
            ? Servisler.Emlak.ListeOgeleriniGetirAsync()
            : Servisler.Emlak.TalebeUygunlariBulAsync(_filtre.Talep);

    // ---------------- Yapay zeka ile arama ----------------

    /// <summary>
    /// Cümleyi yapay zekaya gönderir, dönen ölçütlerle listeyi filtreler.
    /// Hata olursa (eksik anahtar, kota, bağlantı...) uygulama çökmez; mesaj gösterilir
    /// ve varsa önceki filtre olduğu gibi kalır.
    /// </summary>
    public async Task YapayZekaIleAraAsync(string? cumle)
    {
        if (string.IsNullOrWhiteSpace(cumle))
        {
            Mesajlar.Bilgi(FindForm(),
                $"Aradığınız ilanı bir cümleyle yazın.\nÖrnek: \"{OrnekCumle}\"");
            return;
        }

        if (_araniyor) return; // Enter'a üst üste basılırsa ikinci istek gönderilmez.
        _araniyor = true;

        IOverlaySplashScreenHandle? bekleme = SplashScreenManager.ShowOverlayForm(Grid);
        try
        {
            var talep = await Servisler.YapayZeka.TalebeDonusturAsync(cumle);
            _filtre = new AramaFiltresi(cumle, talep);
        }
        catch (Exception ex)
        {
            SplashScreenManager.CloseOverlayForm(bekleme);
            bekleme = null;
            Mesajlar.Hata(FindForm(), "Yapay zeka ile arama yapılamadı", ex);
            return;
        }
        finally
        {
            if (bekleme is not null) SplashScreenManager.CloseOverlayForm(bekleme);
            _araniyor = false;
        }

        FiltreDegisti?.Invoke(this, EventArgs.Empty);
        await YukleAsync();
    }

    public async Task FiltreyiTemizleAsync()
    {
        if (_filtre is null) return;

        _filtre = null;
        FiltreDegisti?.Invoke(this, EventArgs.Empty);
        await YukleAsync();
    }

    private void FiltreCubugunuGuncelle()
    {
        _filtreCubugu.Visible = _filtre is not null;
        if (_filtre is null) return;

        // Cümle HTML biçimlendirmesini bozmasın diye açılı ayraçlar değiştirilir.
        var cumle = _filtre.Cumle.Replace('<', '‹').Replace('>', '›');
        var sonuc = KayitSayisi == 0 ? "uygun ilan bulunamadı" : $"<b>{KayitSayisi} ilan</b> bulundu";

        _filtreMetni.Text = $"<b>Yapay zeka araması:</b> “{cumle}”   →   {_filtre.KriterOzeti}   —   {sonuc}";
        _filtreMetni.ToolTip = $"Aranan: {_filtre.Cumle}\nUygulanan ölçütler: {_filtre.KriterOzeti}";
    }

    protected override int IdAl(EmlakListeOgesi oge) => oge.Id;

    protected override async Task<int?> FormAcAsync(EmlakListeOgesi? secili)
    {
        if (secili is null)
            return FormuGoster(new IlanForm());

        // Grid satırı düzleştirilmiş bir görünümdür; form için asıl nesne
        // (Daire, Arsa vb.) servisten tüm alanlarıyla birlikte alınır.
        var emlak = await Servisler.Emlak.DetayGetirAsync(secili.Id);
        return FormuGoster(new IlanForm(emlak));
    }

    protected override string SilmeOnayMetni(EmlakListeOgesi oge)
        => $"\"{oge.Baslik}\" ilanı ve ona bağlı görüşmeler silinecek.\nEmin misiniz?";

    protected override Task KaydiSilAsync(EmlakListeOgesi oge) => Servisler.Emlak.SilAsync(oge.Id);

    protected override void SutunlariDuzenle()
    {
        Sutun("Tur", "Tür", sira: 0);
        Sutun("Baslik", "Başlık", sira: 1);
        Sutun("Ozet", "Özet", sira: 2);
        Sutun("Konum", "Konum", sira: 3);
        Sutun("Fiyat", "Fiyat (₺)", "N0", 4);
        Sutun("Metrekare", "m²", "N0", 5);
        Sutun("MetrekareFiyati", "m² Fiyatı (₺)", "N0", 6);
        Sutun("Durum", "Durum", sira: 7);
        Sutun("Danisman", "Danışman", sira: 8);
        Sutun("YayinTarihi", "Yayın Tarihi", "dd.MM.yyyy", 9);

        View.BestFitColumns();
        SutunuSabitle("Tur", 100);
        SutunuSabitle("Danisman", 120);

        BicimKurallariniEkle();
    }

    /// <summary>
    /// Koşullu biçimlendirme: durum metnine göre renk, yüksek fiyatlarda kalın yazı.
    /// Renkler DXSkinColors'tan alınır; seçilen tema ve palete göre tonları
    /// otomatik ayarlanır, koyu paletlerde de okunur kalır.
    /// </summary>
    private void BicimKurallariniEkle()
    {
        if (View.Columns["Durum"] is { } durum)
        {
            // Not: WXI'de Information yeşil, Question mavi tonundadır.
            DurumRengiEkle(durum, EmlakDurumu.Satilik, DXSkinColors.ForeColors.Information);    // yeşil
            DurumRengiEkle(durum, EmlakDurumu.Kiralik, DXSkinColors.ForeColors.Question);       // mavi
            DurumRengiEkle(durum, EmlakDurumu.Satildi, DXSkinColors.ForeColors.DisabledText);   // gri
            DurumRengiEkle(durum, EmlakDurumu.Kiralandi, DXSkinColors.ForeColors.DisabledText); // gri
        }

        if (View.Columns["Fiyat"] is { } fiyat)
        {
            var kural = new FormatConditionRuleValue
            {
                Condition = FormatCondition.Greater,
                Value1 = BuyukFiyatSiniri
            };
            kural.Appearance.FontStyleDelta = FontStyle.Bold;
            kural.Appearance.Options.UseFont = true;
            View.FormatRules.Add(new GridFormatRule { Name = "BuyukFiyat", Column = fiyat, Rule = kural });
        }
    }

    private void DurumRengiEkle(GridColumn sutun, EmlakDurumu durum, Color renk)
    {
        var kural = new FormatConditionRuleValue
        {
            Condition = FormatCondition.Equal,
            Value1 = EmlakListeOgesi.DurumMetni(durum) // grid'deki metinle birebir aynı kaynak
        };
        kural.Appearance.ForeColor = renk;
        kural.Appearance.Options.UseForeColor = true;
        kural.Appearance.Options.HighPriority = true; // seçili satırda da renk korunsun

        View.FormatRules.Add(new GridFormatRule { Name = $"Durum_{durum}", Column = sutun, Rule = kural });
    }
}

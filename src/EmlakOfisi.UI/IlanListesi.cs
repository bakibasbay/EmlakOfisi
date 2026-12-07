using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using EmlakOfisi.Business;
using EmlakOfisi.Business.Modeller;
using EmlakOfisi.Domain.Enums;

namespace EmlakOfisi.UI;

/// <summary>Portföy sayfasındaki ilan listesi.</summary>
public class IlanListesi : KayitListesi<EmlakListeOgesi>
{
    /// <summary>Bu tutarın üzerindeki fiyatlar listede kalın yazılır.</summary>
    private const decimal BuyukFiyatSiniri = 5_000_000m;

    public override string KayitAdi => "ilan";
    protected override string DisaAktarimAdi => "Portfoy";

    protected override Task<List<EmlakListeOgesi>> VerileriGetirAsync()
        => Servisler.Emlak.ListeOgeleriniGetirAsync();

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

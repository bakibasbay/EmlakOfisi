using EmlakOfisi.Business.Modeller;
using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Enums;
using EmlakOfisi.Domain.Interfaces;

namespace EmlakOfisi.Business;

/// <summary>Özet (dashboard) sayfası için portföy özetini hesaplar.</summary>
public class IstatistikServisi
{
    /// <summary>Özet sayfasında listelenen "son eklenen ilan" sayısı.</summary>
    public const int SonIlanSayisi = 5;

    private readonly IRepository<Emlak> _emlakRepository;
    private readonly IRepository<Musteri> _musteriRepository;
    private readonly IRepository<Danisman> _danismanRepository;

    public IstatistikServisi(
        IRepository<Emlak> emlakRepository,
        IRepository<Musteri> musteriRepository,
        IRepository<Danisman> danismanRepository)
    {
        _emlakRepository = emlakRepository;
        _musteriRepository = musteriRepository;
        _danismanRepository = danismanRepository;
    }

    public async Task<PortfoyOzeti> OzetGetirAsync()
    {
        var emlaklar = await _emlakRepository.TumunuGetirAsync();
        var musteriler = await _musteriRepository.TumunuGetirAsync();
        var danismanlar = await _danismanRepository.TumunuGetirAsync();

        var satiliklar = emlaklar.Where(e => e.Durum == EmlakDurumu.Satilik).ToList();
        var kiraliklar = emlaklar.Where(e => e.Durum == EmlakDurumu.Kiralik).ToList();

        return new PortfoyOzeti
        {
            ToplamIlan = emlaklar.Count,
            SatilikSayisi = satiliklar.Count,
            KiralikSayisi = kiraliklar.Count,
            MusteriSayisi = musteriler.Count,
            YayindakiIlan = emlaklar.Count(e => e.SatistaMi()),
            KapananIlan = emlaklar.Count(e => e.Durum is EmlakDurumu.Satildi or EmlakDurumu.Kiralandi),
            SatilikPortfoyDegeri = satiliklar.Sum(e => e.Fiyat),
            // Çok biçimlilik: her ilanın m² fiyatını kendi alt sınıfı hesaplar.
            OrtalamaMetrekareFiyati = satiliklar.Count > 0
                ? Math.Round(satiliklar.Average(e => e.MetrekareFiyati()), 0)
                : 0,
            OrtalamaKira = kiraliklar.Count > 0
                ? Math.Round(kiraliklar.Average(e => e.Fiyat), 0)
                : 0,
            AktifTalepSayisi = musteriler.Sum(m => m.Talepler.Count(t => t.Aktif)),
            TureGoreDagilim = TureGoreDagilimHesapla(emlaklar),
            DanismanaGoreDagilim = DanismanaGoreDagilimHesapla(emlaklar, danismanlar),
            SonIlanlar = emlaklar
                .OrderByDescending(e => e.Id) // en son kaydedilen en büyük Id'yi alır
                .Take(SonIlanSayisi)
                .Select(EmlakListeOgesi.Olustur)
                .ToList()
        };
    }

    /// <summary>Dictionary: tür adı -> ilan sayısı, çoktan aza.</summary>
    private static Dictionary<string, int> TureGoreDagilimHesapla(IEnumerable<Emlak> emlaklar)
        => emlaklar
            .GroupBy(e => e.EmlakTuru)
            .OrderByDescending(g => g.Count())
            .ToDictionary(g => g.Key, g => g.Count());

    /// <summary>
    /// Dictionary: danışman adı -> ilan sayısı. Aktif danışmanlar ilanı olmasa da (0 ile)
    /// listelenir; pasif danışman ancak üzerinde ilan varsa görünür.
    /// </summary>
    private static Dictionary<string, int> DanismanaGoreDagilimHesapla(
        List<Emlak> emlaklar, List<Danisman> danismanlar)
    {
        var ilanSayilari = emlaklar
            .GroupBy(e => e.DanismanId)
            .ToDictionary(g => g.Key, g => g.Count());

        return danismanlar
            .Select(d => (Danisman: d, Sayi: ilanSayilari.GetValueOrDefault(d.Id)))
            .Where(x => x.Danisman.AktifMi || x.Sayi > 0)
            .OrderByDescending(x => x.Sayi)
            .ThenBy(x => x.Danisman.AdSoyad)
            // Aynı ad soyadlı iki danışman olursa ikincisine Id eklenir (sözlük anahtarı tekil kalsın).
            .GroupBy(x => x.Danisman.AdSoyad)
            .SelectMany(g => g.Select((x, i) => (Ad: i == 0 ? g.Key : $"{g.Key} (#{x.Danisman.Id})", x.Sayi)))
            .ToDictionary(x => x.Ad, x => x.Sayi);
    }
}

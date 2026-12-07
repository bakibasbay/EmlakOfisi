using EmlakOfisi.Business.Modeller;
using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Enums;
using EmlakOfisi.Domain.Interfaces;

namespace EmlakOfisi.Business;

/// <summary>Dashboard ekranı için portföy özetini hesaplar.</summary>
public class IstatistikServisi
{
    private readonly IRepository<Emlak> _emlakRepository;
    private readonly IRepository<Musteri> _musteriRepository;

    public IstatistikServisi(IRepository<Emlak> emlakRepository, IRepository<Musteri> musteriRepository)
    {
        _emlakRepository = emlakRepository;
        _musteriRepository = musteriRepository;
    }

    public async Task<PortfoyOzeti> OzetGetirAsync()
    {
        var emlaklar = await _emlakRepository.TumunuGetirAsync();
        var musteriSayisi = await _musteriRepository.SayAsync();

        var satiliklar = emlaklar.Where(e => e.Durum == EmlakDurumu.Satilik).ToList();

        // Dictionary: tür adı -> ilan sayısı (grafikte kullanılır)
        var tureGore = emlaklar
            .GroupBy(e => e.EmlakTuru)
            .ToDictionary(g => g.Key, g => g.Count());

        return new PortfoyOzeti
        {
            ToplamIlan = emlaklar.Count,
            SatilikSayisi = satiliklar.Count,
            KiralikSayisi = emlaklar.Count(e => e.Durum == EmlakDurumu.Kiralik),
            MusteriSayisi = musteriSayisi,
            SatilikPortfoyDegeri = satiliklar.Sum(e => e.Fiyat),
            OrtalamaMetrekareFiyati = satiliklar.Count > 0
                ? Math.Round(satiliklar.Average(e => e.MetrekareFiyati()), 0)
                : 0,
            TureGoreDagilim = tureGore
        };
    }
}

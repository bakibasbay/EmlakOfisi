using EmlakOfisi.Business.Modeller;
using EmlakOfisi.Data.Repositories;
using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Exceptions;

namespace EmlakOfisi.Business;

public class EmlakServisi : CrudServisi<Emlak>
{
    private readonly EmlakRepository _emlakRepository;

    public EmlakServisi(EmlakRepository repository) : base(repository)
    {
        _emlakRepository = repository;
    }

    /// <summary>
    /// Grid için hazır satırlar. Her satırdaki tür, özet ve m² fiyatı
    /// ilgili alt sınıfın kendi metodundan gelir (çok biçimlilik).
    /// </summary>
    public async Task<List<EmlakListeOgesi>> ListeOgeleriniGetirAsync()
    {
        var emlaklar = await ListeleAsync();
        return emlaklar.Select(EmlakListeOgesi.Olustur).ToList();
    }

    public Task<Emlak> DetayGetirAsync(int id) => _emlakRepository.GetirVeyaHataAsync(id);

    public async Task<List<EmlakListeOgesi>> TalebeUygunlariBulAsync(Talep talep)
    {
        var uygunlar = await _emlakRepository.TalebeUygunlariGetirAsync(talep);
        return uygunlar.Select(EmlakListeOgesi.Olustur).ToList();
    }

    protected override void Dogrula(Emlak emlak)
    {
        if (string.IsNullOrWhiteSpace(emlak.Il) || string.IsNullOrWhiteSpace(emlak.Ilce))
            throw new GecersizVeriException("İl ve ilçe bilgisi zorunludur.");

        if (emlak.DanismanId <= 0 && emlak.Danisman is null)
            throw new GecersizVeriException("İlan için sorumlu danışman seçilmelidir.");
    }
}

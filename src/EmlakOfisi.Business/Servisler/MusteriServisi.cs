using EmlakOfisi.Business.Modeller;
using EmlakOfisi.Data.Repositories;
using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Exceptions;

namespace EmlakOfisi.Business;

public class MusteriServisi : CrudServisi<Musteri>
{
    private readonly MusteriRepository _musteriRepository;

    public MusteriServisi(MusteriRepository repository) : base(repository)
    {
        _musteriRepository = repository;
    }

    /// <summary>Müşteriler ekranının satırları (talep ve görüşme sayılarıyla).</summary>
    public async Task<List<MusteriListeOgesi>> ListeOgeleriniGetirAsync()
    {
        var musteriler = await ListeleAsync();
        return musteriler.Select(MusteriListeOgesi.Olustur).ToList();
    }

    public async Task<List<TalepListeOgesi>> TalepleriGetirAsync(int musteriId)
    {
        var talepler = await _musteriRepository.TalepleriGetirAsync(musteriId);
        return talepler.Select(TalepListeOgesi.Olustur).ToList();
    }

    public async Task<List<GorusmeListeOgesi>> GorusmeleriGetirAsync(int musteriId)
    {
        var gorusmeler = await _musteriRepository.GorusmeleriGetirAsync(musteriId);
        return gorusmeler.Select(GorusmeListeOgesi.Olustur).ToList();
    }

    protected override void Dogrula(Musteri musteri)
    {
        if (musteri.ButceMax > 0 && musteri.ButceMax < musteri.ButceMin)
            throw new GecersizVeriException("Üst bütçe, alt bütçeden küçük olamaz.");
    }
}

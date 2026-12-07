using EmlakOfisi.Business.Modeller;
using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Exceptions;
using EmlakOfisi.Domain.Interfaces;

namespace EmlakOfisi.Business;

/// <summary>
/// Müşteri taleplerinin ekleme/düzenleme/silme işlemleri ve talebe uygun ilanların bulunması.
/// Veri erişimi generic EfRepository&lt;Talep&gt; ile yapılır; ayrı bir repository sınıfı gerekmez.
/// </summary>
public class TalepServisi : CrudServisi<Talep>
{
    private readonly EmlakServisi _emlakServisi;

    public TalepServisi(IRepository<Talep> repository, EmlakServisi emlakServisi) : base(repository)
    {
        _emlakServisi = emlakServisi;
    }

    /// <summary>
    /// Kayıtlı talebe uyan, yayındaki ilanlar. Uygunluk kararını Talep.Uyuyor() verir.
    /// </summary>
    public async Task<List<EmlakListeOgesi>> UygunIlanlariBulAsync(int talepId)
    {
        var talep = await GetirAsync(talepId) ?? throw new KayitBulunamadiException("talep", talepId);
        return await _emlakServisi.TalebeUygunlariBulAsync(talep);
    }

    protected override void Dogrula(Talep talep)
    {
        if (talep.MusteriId <= 0 && talep.Musteri is null)
            throw new GecersizVeriException("Talep bir müşteriye bağlı olmalıdır.");

        // İki alanı birlikte ilgilendiren kural: tek tek setter'larda denetlenemez.
        if (talep.MinFiyat is { } alt && talep.MaxFiyat is { } ust && ust < alt)
            throw new GecersizVeriException(nameof(Talep.MaxFiyat), "Üst fiyat, alt fiyattan küçük olamaz.");
    }
}

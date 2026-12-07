using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Exceptions;
using EmlakOfisi.Domain.Interfaces;

namespace EmlakOfisi.Business;

public class DanismanServisi : CrudServisi<Danisman>
{
    private readonly IRepository<Emlak> _emlakRepository;

    public DanismanServisi(IRepository<Danisman> repository, IRepository<Emlak> emlakRepository)
        : base(repository)
    {
        _emlakRepository = emlakRepository;
    }

    /// <summary>Üzerinde ilan bulunan danışman silinemez.</summary>
    public override async Task SilAsync(int id)
    {
        var ilanSayisi = (await _emlakRepository.TumunuGetirAsync()).Count(e => e.DanismanId == id);
        if (ilanSayisi > 0)
            throw new IsKuraliException(
                $"Bu danışmanın {ilanSayisi} ilanı var. Silmeden önce ilanları başka bir danışmana devredin.");

        await base.SilAsync(id);
    }
}

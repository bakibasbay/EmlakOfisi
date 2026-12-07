using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Exceptions;
using EmlakOfisi.Domain.Interfaces;

namespace EmlakOfisi.Business;

public class MusteriServisi : CrudServisi<Musteri>
{
    public MusteriServisi(IRepository<Musteri> repository) : base(repository) { }

    protected override void Dogrula(Musteri musteri)
    {
        if (musteri.ButceMax > 0 && musteri.ButceMax < musteri.ButceMin)
            throw new GecersizVeriException("Üst bütçe, alt bütçeden küçük olamaz.");
    }
}

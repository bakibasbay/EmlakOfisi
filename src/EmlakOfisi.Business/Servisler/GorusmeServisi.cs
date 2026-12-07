using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Enums;
using EmlakOfisi.Domain.Exceptions;
using EmlakOfisi.Domain.Interfaces;

namespace EmlakOfisi.Business;

/// <summary>
/// Müşteri görüşmelerinin (ilan gezme, teklif) ekleme/düzenleme/silme işlemleri.
/// Veri erişimi generic EfRepository&lt;Gorusme&gt; ile yapılır.
/// </summary>
public class GorusmeServisi : CrudServisi<Gorusme>
{
    public GorusmeServisi(IRepository<Gorusme> repository) : base(repository) { }

    protected override void Dogrula(Gorusme gorusme)
    {
        if (gorusme.MusteriId <= 0 && gorusme.Musteri is null)
            throw new GecersizVeriException("Görüşme bir müşteriye bağlı olmalıdır.");

        if (gorusme.EmlakId <= 0 && gorusme.Emlak is null)
            throw new GecersizVeriException(nameof(Gorusme.EmlakId), "Görüşülen ilan seçilmelidir.");

        // İş kuralı: sonucu "Teklif verildi" olan görüşmede teklif tutarı bilinmelidir.
        if (gorusme.Sonuc == GorusmeSonucu.TeklifVerildi && gorusme.VerilenTeklif is null)
            throw new GecersizVeriException(nameof(Gorusme.VerilenTeklif),
                "Sonuç \"Teklif verildi\" ise teklif tutarı girilmelidir.");
    }
}

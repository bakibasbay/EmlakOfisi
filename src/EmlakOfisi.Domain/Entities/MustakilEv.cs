using EmlakOfisi.Domain.Enums;

namespace EmlakOfisi.Domain.Entities;

/// <summary>Müstakil ev / villa.</summary>
public class MustakilEv : Emlak
{
    public int OdaSayisi { get; set; } = 3;
    public int KatSayisi { get; set; } = 2;

    /// <summary>Evin üzerinde bulunduğu arsanın alanı (m²).</summary>
    public double ArsaAlani { get; set; }

    public bool BahceVarMi { get; set; }
    public bool HavuzVarMi { get; set; }
    public bool GarajVarMi { get; set; }
    public IsitmaTipi Isitma { get; set; } = IsitmaTipi.YerdenIsitma;

    public override string EmlakTuru => "Müstakil Ev";

    /// <summary>
    /// Müstakil evde fiyatın bir kısmını arsa oluşturur. Bu yüzden
    /// metrekare fiyatı, kapalı alan ile arsa payının toplamına bölünür.
    /// </summary>
    public override decimal MetrekareFiyati()
    {
        var etkinAlan = (decimal)(Metrekare + ArsaAlani * 0.25);
        return etkinAlan > 0 ? Fiyat / etkinAlan : Fiyat / (decimal)Metrekare;
    }

    public override string OzetBilgi()
        => $"{OdaSayisi} odalı, {Metrekare:N0} m² ({ArsaAlani:N0} m² arsa), {KatSayisi} katlı";
}

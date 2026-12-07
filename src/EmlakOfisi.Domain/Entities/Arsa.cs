using EmlakOfisi.Domain.Enums;

namespace EmlakOfisi.Domain.Entities;

/// <summary>İmarlı veya imarsız arsa.</summary>
public class Arsa : Emlak
{
    public ImarDurumu Imar { get; set; } = ImarDurumu.Belirsiz;
    public string? Ada { get; set; }
    public string? Parsel { get; set; }

    /// <summary>Kat alanı kat sayısı (KAKS/emsal).</summary>
    public double KaksOrani { get; set; }

    public bool TapuHazirMi { get; set; } = true;

    public override string EmlakTuru => "Arsa";

    /// <summary>
    /// Arsada metrekare fiyatı imar durumuna göre değer kazanır;
    /// burada ham birim fiyat döner, emsal ayrıca raporlanır.
    /// </summary>
    public override decimal MetrekareFiyati()
        => Fiyat / (decimal)Metrekare;

    /// <summary>İmar ve emsal dikkate alındığında inşa edilebilir alan.</summary>
    public double InsaEdilebilirAlan()
        => KaksOrani > 0 ? Metrekare * KaksOrani : 0;

    public override string OzetBilgi()
        => $"{Metrekare:N0} m² {Imar} imarlı arsa"
           + (KaksOrani > 0 ? $", KAKS {KaksOrani:0.##}" : string.Empty);
}

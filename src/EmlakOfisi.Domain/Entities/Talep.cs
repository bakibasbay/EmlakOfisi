using EmlakOfisi.Domain.Interfaces;

namespace EmlakOfisi.Domain.Entities;

/// <summary>
/// Bir müşterinin aradığı taşınmazın kriterleri.
/// Yapay zeka destekli doğal dil arama da sonuçta bu nesneyi üretir.
/// </summary>
public class Talep : IRaporlanabilir
{
    public int Id { get; set; }

    public int MusteriId { get; set; }
    public Musteri? Musteri { get; set; }

    public decimal? MinFiyat { get; set; }
    public decimal? MaxFiyat { get; set; }
    public double? MinMetrekare { get; set; }
    public int? OdaSayisi { get; set; }
    public string? Il { get; set; }
    public string? Ilce { get; set; }

    /// <summary>"Daire", "Arsa" gibi tür filtresi. Boşsa tüm türler.</summary>
    public string? IstenenTur { get; set; }

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    public bool Aktif { get; set; } = true;

    /// <summary>
    /// Verilen ilanın bu talebe uyup uymadığını söyler.
    /// Eşleştirme mantığı domain içinde durur, UI'da tekrarlanmaz.
    /// </summary>
    public bool Uyuyor(Emlak emlak)
    {
        ArgumentNullException.ThrowIfNull(emlak);

        if (!emlak.SatistaMi()) return false;
        if (MinFiyat.HasValue && emlak.Fiyat < MinFiyat.Value) return false;
        if (MaxFiyat.HasValue && emlak.Fiyat > MaxFiyat.Value) return false;
        if (MinMetrekare.HasValue && emlak.Metrekare < MinMetrekare.Value) return false;

        if (!string.IsNullOrWhiteSpace(Il) &&
            !Il.Equals(emlak.Il, StringComparison.OrdinalIgnoreCase)) return false;

        if (!string.IsNullOrWhiteSpace(Ilce) &&
            !Ilce.Equals(emlak.Ilce, StringComparison.OrdinalIgnoreCase)) return false;

        if (!string.IsNullOrWhiteSpace(IstenenTur) &&
            !IstenenTur.Equals(emlak.EmlakTuru, StringComparison.OrdinalIgnoreCase)) return false;

        // Oda sayısı yalnızca konut tiplerinde anlamlıdır.
        if (OdaSayisi.HasValue)
        {
            int? odaSayisi = emlak switch
            {
                Daire d => d.OdaSayisi,
                MustakilEv m => m.OdaSayisi,
                _ => null
            };

            if (odaSayisi is null || odaSayisi < OdaSayisi.Value) return false;
        }

        return true;
    }

    public string RaporSatiri()
    {
        var kisi = Musteri?.AdSoyad ?? "Müşteri";
        var tur = IstenenTur ?? "her tür";
        return $"{kisi} talebi: {tur}, {MaxFiyat:N0} TL'ye kadar, {Ilce}/{Il}";
    }
}

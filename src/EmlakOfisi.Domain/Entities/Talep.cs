using EmlakOfisi.Domain.Enums;
using EmlakOfisi.Domain.Exceptions;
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

    private EmlakDurumu? _istenenDurum;

    /// <summary>
    /// Satılık mı kiralık mı arandığı. Boşsa ikisi de uygundur.
    /// Bir talep yalnızca yayındaki ilanları arayabilir; Satıldı/Kiralandı gibi
    /// durumlar atanamaz (kapsülleme).
    /// </summary>
    public EmlakDurumu? IstenenDurum
    {
        get => _istenenDurum;
        set
        {
            if (value is not (null or EmlakDurumu.Satilik or EmlakDurumu.Kiralik))
                throw new GecersizVeriException(nameof(IstenenDurum),
                    "Talep yalnızca satılık veya kiralık ilanları arayabilir.");
            _istenenDurum = value;
        }
    }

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
        if (IstenenDurum.HasValue && emlak.Durum != IstenenDurum.Value) return false;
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
        var durum = IstenenDurum switch
        {
            EmlakDurumu.Satilik => "satılık ",
            EmlakDurumu.Kiralik => "kiralık ",
            _ => string.Empty
        };
        return $"{kisi} talebi: {durum}{tur}, {MaxFiyat:N0} TL'ye kadar, {Ilce}/{Il}";
    }
}

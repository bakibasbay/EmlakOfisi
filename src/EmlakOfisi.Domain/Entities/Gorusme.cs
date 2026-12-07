using EmlakOfisi.Domain.Enums;
using EmlakOfisi.Domain.Interfaces;

namespace EmlakOfisi.Domain.Entities;

/// <summary>Bir müşterinin bir ilan için yaptığı görüşme/gezme kaydı.</summary>
public class Gorusme : IRaporlanabilir
{
    public int Id { get; set; }

    public int MusteriId { get; set; }
    public Musteri? Musteri { get; set; }

    public int EmlakId { get; set; }
    public Emlak? Emlak { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Now;
    public GorusmeSonucu Sonuc { get; set; } = GorusmeSonucu.Beklemede;
    public decimal? VerilenTeklif { get; set; }
    public string? Notlar { get; set; }

    public string RaporSatiri()
        => $"{Tarih:dd.MM.yyyy} — {Musteri?.AdSoyad} / {Emlak?.Baslik} — {Sonuc}";
}

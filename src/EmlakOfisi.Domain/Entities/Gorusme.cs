using EmlakOfisi.Domain.Enums;
using EmlakOfisi.Domain.Exceptions;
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

    private decimal? _verilenTeklif;

    public DateTime Tarih { get; set; } = DateTime.Now;
    public GorusmeSonucu Sonuc { get; set; } = GorusmeSonucu.Beklemede;

    /// <summary>Müşterinin verdiği teklif. Boş olabilir; girildiyse sıfırdan büyük olmalıdır.</summary>
    public decimal? VerilenTeklif
    {
        get => _verilenTeklif;
        set
        {
            if (value <= 0)
                throw new GecersizVeriException(nameof(VerilenTeklif), "Teklif tutarı sıfırdan büyük olmalıdır.");
            _verilenTeklif = value;
        }
    }

    public string? Notlar { get; set; }

    public string RaporSatiri()
        => $"{Tarih:dd.MM.yyyy} — {Musteri?.AdSoyad} / {Emlak?.Baslik} — {Sonuc}";
}

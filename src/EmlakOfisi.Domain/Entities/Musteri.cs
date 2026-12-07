using EmlakOfisi.Domain.Exceptions;

namespace EmlakOfisi.Domain.Entities;

/// <summary>Alıcı veya kiracı adayı.</summary>
public class Musteri : Kisi
{
    private decimal _butceMax;

    public decimal ButceMin { get; set; }

    public decimal ButceMax
    {
        get => _butceMax;
        set
        {
            if (value < ButceMin)
                throw new GecersizVeriException(nameof(ButceMax),
                    "Üst bütçe, alt bütçeden küçük olamaz.");
            _butceMax = value;
        }
    }

    public string? Notlar { get; set; }

    public ICollection<Talep> Talepler { get; set; } = new List<Talep>();
    public ICollection<Gorusme> Gorusmeler { get; set; } = new List<Gorusme>();

    public override string Rol => "Müşteri";

    public override string RaporSatiri()
        => $"[{Rol}] {AdSoyad} — bütçe {ButceMin:N0}–{ButceMax:N0} TL, {Talepler.Count} talep";
}

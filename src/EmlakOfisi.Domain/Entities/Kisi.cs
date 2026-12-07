using EmlakOfisi.Domain.Exceptions;
using EmlakOfisi.Domain.Interfaces;

namespace EmlakOfisi.Domain.Entities;

/// <summary>
/// Danışman ve Müşteri sınıflarının ortak atası.
/// Ad, telefon gibi doğrulama kuralları tek yerde toplanır (kapsülleme).
/// </summary>
public abstract class Kisi : IRaporlanabilir
{
    private string _ad = string.Empty;
    private string _soyad = string.Empty;
    private string _telefon = string.Empty;

    public int Id { get; set; }

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizVeriException(nameof(Ad), "Ad boş olamaz.");
            _ad = value.Trim();
        }
    }

    public string Soyad
    {
        get => _soyad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizVeriException(nameof(Soyad), "Soyad boş olamaz.");
            _soyad = value.Trim();
        }
    }

    public string Telefon
    {
        get => _telefon;
        set
        {
            var temiz = (value ?? string.Empty).Replace(" ", string.Empty);
            if (temiz.Length < 10)
                throw new GecersizVeriException(nameof(Telefon),
                    "Telefon numarası en az 10 haneli olmalıdır.");
            _telefon = temiz;
        }
    }

    public string? Eposta { get; set; }

    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    /// <summary>Hesaplanan özellik; veritabanında kolon olarak tutulmaz.</summary>
    public string AdSoyad => $"{Ad} {Soyad}";

    /// <summary>Alt sınıfların kendini tanımladığı etiket (çok biçimlilik).</summary>
    public abstract string Rol { get; }

    public virtual string RaporSatiri() => $"[{Rol}] {AdSoyad} — {Telefon}";
}

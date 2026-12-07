using EmlakOfisi.Domain.Exceptions;

namespace EmlakOfisi.Domain.Entities;

/// <summary>Portföyden sorumlu emlak danışmanı.</summary>
public class Danisman : Kisi
{
    private decimal _komisyonOrani = 2m;

    /// <summary>Satış bedeli üzerinden alınan komisyon yüzdesi (0–100).</summary>
    public decimal KomisyonOrani
    {
        get => _komisyonOrani;
        set
        {
            if (value is < 0 or > 100)
                throw new GecersizVeriException(nameof(KomisyonOrani),
                    "Komisyon oranı 0 ile 100 arasında olmalıdır.");
            _komisyonOrani = value;
        }
    }

    public DateTime IseBaslamaTarihi { get; set; } = DateTime.Now;

    public bool AktifMi { get; set; } = true;

    /// <summary>Bu danışmana bağlı ilanlar (1 danışman → N emlak).</summary>
    public ICollection<Emlak> Emlaklar { get; set; } = new List<Emlak>();

    public override string Rol => "Danışman";

    /// <summary>Verilen satış bedeli için danışmanın hak ettiği komisyon.</summary>
    public decimal KomisyonHesapla(decimal satisBedeli)
    {
        if (satisBedeli < 0)
            throw new GecersizVeriException("Satış bedeli negatif olamaz.");

        return satisBedeli * KomisyonOrani / 100m;
    }

    public override string RaporSatiri()
        => $"[{Rol}] {AdSoyad} — {Emlaklar.Count} ilan, %{KomisyonOrani} komisyon";
}

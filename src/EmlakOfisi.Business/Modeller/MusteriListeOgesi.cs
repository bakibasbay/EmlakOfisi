using EmlakOfisi.Domain.Entities;

namespace EmlakOfisi.Business.Modeller;

/// <summary>Müşteriler listesinde (GridControl) gösterilen satır.</summary>
public sealed class MusteriListeOgesi
{
    public int Id { get; init; }
    public string AdSoyad { get; init; } = string.Empty;
    public string Telefon { get; init; } = string.Empty;
    public string Eposta { get; init; } = string.Empty;
    public decimal ButceMin { get; init; }
    public decimal ButceMax { get; init; }
    public int TalepSayisi { get; init; }
    public int GorusmeSayisi { get; init; }
    public DateTime KayitTarihi { get; init; }

    public static MusteriListeOgesi Olustur(Musteri m) => new()
    {
        Id = m.Id,
        AdSoyad = m.AdSoyad,
        Telefon = m.Telefon,
        Eposta = m.Eposta ?? string.Empty,
        ButceMin = m.ButceMin,
        ButceMax = m.ButceMax,
        TalepSayisi = m.Talepler.Count,
        GorusmeSayisi = m.Gorusmeler.Count,
        KayitTarihi = m.KayitTarihi
    };
}

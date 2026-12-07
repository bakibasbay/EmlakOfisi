using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Enums;

namespace EmlakOfisi.Business.Modeller;

/// <summary>
/// İlan listesinde (GridControl) gösterilen satır. Varlığın kendisi yerine
/// ekrana uygun, düzleştirilmiş bir görünüm sunar.
/// </summary>
public sealed class EmlakListeOgesi
{
    public int Id { get; init; }
    public string Tur { get; init; } = string.Empty;
    public string Baslik { get; init; } = string.Empty;
    public string Ozet { get; init; } = string.Empty;
    public string Konum { get; init; } = string.Empty;
    public decimal Fiyat { get; init; }
    public double Metrekare { get; init; }
    public decimal MetrekareFiyati { get; init; }
    public string Durum { get; init; } = string.Empty;
    public string Danisman { get; init; } = string.Empty;
    public DateTime YayinTarihi { get; init; }

    public static EmlakListeOgesi Olustur(Emlak e) => new()
    {
        Id = e.Id,
        Tur = e.EmlakTuru,                                    // alt sınıfın property'si
        Baslik = e.Baslik,
        Ozet = e.OzetBilgi(),                                  // alt sınıfın metodu
        Konum = string.IsNullOrWhiteSpace(e.Mahalle)
            ? $"{e.Ilce} / {e.Il}"
            : $"{e.Mahalle}, {e.Ilce} / {e.Il}",
        Fiyat = e.Fiyat,
        Metrekare = e.Metrekare,
        MetrekareFiyati = Math.Round(e.MetrekareFiyati(), 0),  // alt sınıfın hesabı
        Durum = DurumMetni(e.Durum),
        Danisman = e.Danisman?.AdSoyad ?? "-",
        YayinTarihi = e.YayinTarihi
    };

    public static string DurumMetni(EmlakDurumu durum) => durum switch
    {
        EmlakDurumu.Satilik => "Satılık",
        EmlakDurumu.Kiralik => "Kiralık",
        EmlakDurumu.Satildi => "Satıldı",
        EmlakDurumu.Kiralandi => "Kiralandı",
        _ => "Yayında değil"
    };
}

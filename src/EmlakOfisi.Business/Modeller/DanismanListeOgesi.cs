using EmlakOfisi.Domain.Entities;

namespace EmlakOfisi.Business.Modeller;

/// <summary>Danışmanlar listesinde (GridControl) gösterilen satır.</summary>
public sealed class DanismanListeOgesi
{
    public int Id { get; init; }
    public string AdSoyad { get; init; } = string.Empty;
    public string Telefon { get; init; } = string.Empty;
    public string Eposta { get; init; } = string.Empty;
    public decimal KomisyonOrani { get; init; }
    public int IlanSayisi { get; init; }
    public DateTime IseBaslamaTarihi { get; init; }
    public string Durum { get; init; } = string.Empty;

    public static DanismanListeOgesi Olustur(Danisman d, int ilanSayisi) => new()
    {
        Id = d.Id,
        AdSoyad = d.AdSoyad,
        Telefon = d.Telefon,
        Eposta = d.Eposta ?? string.Empty,
        KomisyonOrani = d.KomisyonOrani,
        IlanSayisi = ilanSayisi,
        IseBaslamaTarihi = d.IseBaslamaTarihi,
        Durum = d.AktifMi ? "Aktif" : "Pasif"
    };
}

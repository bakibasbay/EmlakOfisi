using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Enums;

namespace EmlakOfisi.Business.Modeller;

/// <summary>Müşteri formundaki görüşmeler listesinin satırı.</summary>
public sealed class GorusmeListeOgesi
{
    public int Id { get; init; }
    public DateTime Tarih { get; init; }
    public string Ilan { get; init; } = string.Empty;
    public string Sonuc { get; init; } = string.Empty;
    public decimal? VerilenTeklif { get; init; }
    public string Notlar { get; init; } = string.Empty;

    public static GorusmeListeOgesi Olustur(Gorusme g) => new()
    {
        Id = g.Id,
        Tarih = g.Tarih,
        Ilan = g.Emlak?.Baslik ?? $"İlan #{g.EmlakId}",
        Sonuc = SonucMetni(g.Sonuc),
        VerilenTeklif = g.VerilenTeklif,
        Notlar = g.Notlar ?? string.Empty
    };

    public static string SonucMetni(GorusmeSonucu sonuc) => sonuc switch
    {
        GorusmeSonucu.Olumlu => "Olumlu",
        GorusmeSonucu.Olumsuz => "Olumsuz",
        GorusmeSonucu.TeklifVerildi => "Teklif verildi",
        GorusmeSonucu.Anlasildi => "Anlaşıldı",
        _ => "Beklemede"
    };
}

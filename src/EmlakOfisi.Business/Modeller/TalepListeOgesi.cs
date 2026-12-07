using EmlakOfisi.Domain.Entities;

namespace EmlakOfisi.Business.Modeller;

/// <summary>Müşteri formundaki talepler listesinin satırı.</summary>
public sealed class TalepListeOgesi
{
    public int Id { get; init; }
    public string Tur { get; init; } = string.Empty;
    public string IstenenDurum { get; init; } = string.Empty;
    public string FiyatAraligi { get; init; } = string.Empty;
    public string Konum { get; init; } = string.Empty;
    public string OdaSayisi { get; init; } = string.Empty;
    public string MinMetrekare { get; init; } = string.Empty;
    public string Durum { get; init; } = string.Empty;
    public DateTime OlusturmaTarihi { get; init; }

    public static TalepListeOgesi Olustur(Talep t) => new()
    {
        Id = t.Id,
        Tur = t.IstenenTur ?? "Her tür",
        IstenenDurum = t.IstenenDurum is { } d ? EmlakListeOgesi.DurumMetni(d) : "Fark etmez",
        FiyatAraligi = (t.MinFiyat, t.MaxFiyat) switch
        {
            (null, null) => "Belirtilmedi",
            (null, { } ust) => $"{ust:N0} ₺'ye kadar",
            ({ } alt, null) => $"{alt:N0} ₺ ve üzeri",
            ({ } alt, { } ust) => $"{alt:N0} – {ust:N0} ₺"
        },
        Konum = string.Join(" / ", new[] { t.Ilce, t.Il }.Where(s => !string.IsNullOrWhiteSpace(s))) is { Length: > 0 } k
            ? k : "Her yer",
        OdaSayisi = t.OdaSayisi is { } oda ? $"En az {oda}" : "-",
        MinMetrekare = t.MinMetrekare is { } m2 ? $"{m2:N0} m²" : "-",
        Durum = t.Aktif ? "Aktif" : "Kapandı",
        OlusturmaTarihi = t.OlusturmaTarihi
    };
}

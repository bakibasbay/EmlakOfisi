using EmlakOfisi.Data;
using EmlakOfisi.Data.Repositories;
using EmlakOfisi.Domain.Entities;

namespace EmlakOfisi.Business;

/// <summary>
/// Uygulamanın tüm servislerini tek yerde oluşturur (composition root).
/// UI katmanı repository'leri ve DbContext'i hiç görmez, sadece bu servisleri kullanır.
/// </summary>
public static class Servisler
{
    private static readonly Func<EmlakDbContext> ContextOlustur = EmlakDbContextFactory.Olustur;

    private static readonly EmlakRepository EmlakRepo = new(ContextOlustur);
    private static readonly EfRepository<Danisman> DanismanRepo = new(ContextOlustur);
    private static readonly MusteriRepository MusteriRepo = new(ContextOlustur);
    // Talep ve görüşme için özel sorgu gerekmez: generic repository yeterlidir.
    private static readonly EfRepository<Talep> TalepRepo = new(ContextOlustur);
    private static readonly EfRepository<Gorusme> GorusmeRepo = new(ContextOlustur);

    public static EmlakServisi Emlak { get; } = new(EmlakRepo);
    public static DanismanServisi Danisman { get; } = new(DanismanRepo, EmlakRepo);
    public static MusteriServisi Musteri { get; } = new(MusteriRepo);
    public static TalepServisi Talep { get; } = new(TalepRepo, Emlak); // Emlak yukarıda oluşturuldu
    public static GorusmeServisi Gorusme { get; } = new(GorusmeRepo);
    public static IstatistikServisi Istatistik { get; } = new(EmlakRepo, MusteriRepo, DanismanRepo);

    /// <summary>
    /// Uygulama boyunca tek HttpClient paylaşılır (her istekte yenisini açmak soket tüketir).
    /// Zaman aşımını servis istek başına kendisi uyguladığı için burada sınırsızdır.
    /// </summary>
    private static readonly HttpClient YapayZekaHttp = new() { Timeout = Timeout.InfiniteTimeSpan };

    /// <summary>Ayarlar her istekte appsettings.json'dan okunur; anahtar koda gömülmez.</summary>
    public static IYapayZekaServisi YapayZeka { get; } =
        new OpenAiUyumluYapayZekaServisi(YapayZekaHttp, YapayZekaAyarlari.Oku);
}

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
    private static readonly EfRepository<Musteri> MusteriRepo = new(ContextOlustur);

    public static EmlakServisi Emlak { get; } = new(EmlakRepo);
    public static DanismanServisi Danisman { get; } = new(DanismanRepo, EmlakRepo);
    public static MusteriServisi Musteri { get; } = new(MusteriRepo);
    public static IstatistikServisi Istatistik { get; } = new(EmlakRepo, MusteriRepo);
}

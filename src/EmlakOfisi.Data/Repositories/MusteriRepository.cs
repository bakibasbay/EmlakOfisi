using EmlakOfisi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmlakOfisi.Data.Repositories;

/// <summary>
/// Müşteri için özelleşmiş repository. Listelemede talep ve görüşme
/// sayıları için ilişkili kayıtları da getirir; müşteri formundaki
/// talep ve görüşme listeleri için ayrı sorgular sunar.
/// </summary>
public class MusteriRepository : EfRepository<Musteri>
{
    public MusteriRepository(Func<EmlakDbContext> contextOlustur) : base(contextOlustur) { }

    public override async Task<List<Musteri>> TumunuGetirAsync()
    {
        await using var db = ContextOlustur();
        return await db.Musteriler
            .Include(m => m.Talepler)
            .Include(m => m.Gorusmeler)
            .AsNoTracking()
            .AsSplitQuery()
            .OrderBy(m => m.Ad).ThenBy(m => m.Soyad)
            .ToListAsync();
    }

    public async Task<List<Talep>> TalepleriGetirAsync(int musteriId)
    {
        await using var db = ContextOlustur();
        return await db.Talepler
            .Where(t => t.MusteriId == musteriId)
            .AsNoTracking()
            .OrderByDescending(t => t.OlusturmaTarihi)
            .ToListAsync();
    }

    /// <summary>Görüşmeler, ilan başlığı gösterilebilsin diye ilanla birlikte gelir.</summary>
    public async Task<List<Gorusme>> GorusmeleriGetirAsync(int musteriId)
    {
        await using var db = ContextOlustur();
        return await db.Gorusmeler
            .Where(g => g.MusteriId == musteriId)
            .Include(g => g.Emlak)
            .AsNoTracking()
            .OrderByDescending(g => g.Tarih)
            .ToListAsync();
    }
}

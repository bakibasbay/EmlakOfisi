using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace EmlakOfisi.Data.Repositories;

/// <summary>
/// Emlak için özelleşmiş repository. Generic temel sınıfı genişletir ve
/// listeleme metodunu danışman bilgisini de getirecek şekilde ezer.
/// </summary>
public class EmlakRepository : EfRepository<Emlak>
{
    public EmlakRepository(Func<EmlakDbContext> contextOlustur) : base(contextOlustur) { }

    public override async Task<List<Emlak>> TumunuGetirAsync()
    {
        await using var db = ContextOlustur();
        return await db.Emlaklar
            .Include(e => e.Danisman)
            .AsNoTracking()
            .OrderByDescending(e => e.YayinTarihi)
            .ToListAsync();
    }

    /// <summary>Bulamazsa null yerine anlamlı bir istisna fırlatır.</summary>
    public async Task<Emlak> GetirVeyaHataAsync(int id)
    {
        await using var db = ContextOlustur();
        return await db.Emlaklar
                   .Include(e => e.Danisman)
                   .AsNoTracking()
                   .FirstOrDefaultAsync(e => e.Id == id)
               ?? throw new EmlakBulunamadiException(id);
    }

    /// <summary>Belirli bir türdeki ilanlar (ör. sadece daireler).</summary>
    public async Task<List<TEmlak>> TureGoreGetirAsync<TEmlak>() where TEmlak : Emlak
    {
        await using var db = ContextOlustur();
        return await db.Emlaklar.OfType<TEmlak>().AsNoTracking().ToListAsync();
    }

    /// <summary>
    /// Talebe uyan ilanlar. Uygunluk kararı Talep.Uyuyor() metodunda verilir;
    /// her alt sınıf kendi özelliklerine göre değerlendirilir.
    /// </summary>
    public async Task<List<Emlak>> TalebeUygunlariGetirAsync(Talep talep)
    {
        var hepsi = await TumunuGetirAsync();
        return hepsi.Where(talep.Uyuyor).ToList();
    }
}

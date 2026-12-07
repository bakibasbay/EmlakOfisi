using EmlakOfisi.Domain.Exceptions;
using EmlakOfisi.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmlakOfisi.Data.Repositories;

/// <summary>
/// IRepository&lt;T&gt; sözleşmesinin EF Core ile genel (generic) uygulaması.
/// Her işlem kendi kısa ömürlü DbContext'ini açar ve kapatır; masaüstü
/// uygulamalarında uzun yaşayan bir context'in yol açtığı takip
/// (tracking) çakışmalarını önler.
/// Özel sorgu gereken varlıklar bu sınıftan türeyip metotları ezer (override).
/// </summary>
public class EfRepository<T> : IRepository<T> where T : class
{
    protected readonly Func<EmlakDbContext> ContextOlustur;

    public EfRepository(Func<EmlakDbContext> contextOlustur)
    {
        ContextOlustur = contextOlustur;
    }

    public virtual async Task<List<T>> TumunuGetirAsync()
    {
        await using var db = ContextOlustur();
        return await db.Set<T>().AsNoTracking().ToListAsync();
    }

    public virtual async Task<T?> IdIleGetirAsync(int id)
    {
        await using var db = ContextOlustur();
        return await db.Set<T>().FindAsync(id);
    }

    public virtual async Task EkleAsync(T varlik)
    {
        ArgumentNullException.ThrowIfNull(varlik);
        await using var db = ContextOlustur();
        db.Set<T>().Add(varlik);
        await KaydetAsync(db, "Kayıt eklenemedi");
    }

    public virtual async Task GuncelleAsync(T varlik)
    {
        ArgumentNullException.ThrowIfNull(varlik);
        await using var db = ContextOlustur();
        db.Set<T>().Update(varlik);
        await KaydetAsync(db, "Kayıt güncellenemedi");
    }

    public virtual async Task SilAsync(int id)
    {
        await using var db = ContextOlustur();
        var varlik = await db.Set<T>().FindAsync(id)
                     ?? throw new KayitBulunamadiException(typeof(T).Name, id);

        db.Set<T>().Remove(varlik);
        await KaydetAsync(db, "Kayıt silinemedi");
    }

    public virtual async Task<int> SayAsync()
    {
        await using var db = ContextOlustur();
        return await db.Set<T>().CountAsync();
    }

    /// <summary>
    /// Kaydetme sırasındaki teknik veritabanı hatasını, kullanıcıya
    /// gösterilebilecek uygulama istisnasına çevirir.
    /// </summary>
    protected static async Task KaydetAsync(EmlakDbContext db, string hataMesaji)
    {
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new VeriErisimException(
                $"{hataMesaji}. Kayıt başka verilerle ilişkili olabilir veya bilgiler geçersiz.", ex);
        }
    }
}

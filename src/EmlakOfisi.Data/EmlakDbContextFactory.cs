using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EmlakOfisi.Data;

/// <summary>
/// DbContext üretir. Hem çalışma anında (her işlem için yeni bir context)
/// hem de "dotnet ef migrations" komutlarında kullanılır.
/// </summary>
public class EmlakDbContextFactory : IDesignTimeDbContextFactory<EmlakDbContext>
{
    public EmlakDbContext CreateDbContext(string[] args) => Olustur();

    public static EmlakDbContext Olustur()
    {
        var secenekler = new DbContextOptionsBuilder<EmlakDbContext>()
            .UseSqlServer(UygulamaAyarlari.BaglantiDizesi())
            .Options;

        return new EmlakDbContext(secenekler);
    }
}

using EmlakOfisi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmlakOfisi.Data;

/// <summary>
/// Uygulamanın veritabanı oturumu. Tablo eşlemeleri Yapilandirma klasöründeki
/// IEntityTypeConfiguration sınıflarında, her varlık için ayrı dosyada durur.
/// </summary>
public class EmlakDbContext : DbContext
{
    public EmlakDbContext(DbContextOptions<EmlakDbContext> options) : base(options) { }

    public DbSet<Danisman> Danismanlar { get; set; } = null!;
    public DbSet<Musteri> Musteriler { get; set; } = null!;
    public DbSet<Emlak> Emlaklar { get; set; } = null!;
    public DbSet<Talep> Talepler { get; set; } = null!;
    public DbSet<Gorusme> Gorusmeler { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EmlakDbContext).Assembly);
    }
}

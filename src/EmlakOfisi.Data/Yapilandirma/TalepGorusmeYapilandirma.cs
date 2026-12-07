using EmlakOfisi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmlakOfisi.Data.Yapilandirma;

public class TalepYapilandirma : IEntityTypeConfiguration<Talep>
{
    public void Configure(EntityTypeBuilder<Talep> b)
    {
        b.ToTable("Talepler");
        b.HasKey(t => t.Id);
        b.Property(t => t.MinFiyat).HasPrecision(18, 2);
        b.Property(t => t.MaxFiyat).HasPrecision(18, 2);
        b.Property(t => t.Il).HasMaxLength(50);
        b.Property(t => t.Ilce).HasMaxLength(50);
        b.Property(t => t.IstenenTur).HasMaxLength(30);
        // Emlak.Durum ile aynı biçim: enum adı metin olarak saklanır ("Satilik", "Kiralik"); boş olabilir.
        b.Property(t => t.IstenenDurum).HasConversion<string>().HasMaxLength(20);

        b.HasOne(t => t.Musteri)
            .WithMany(m => m.Talepler)
            .HasForeignKey(t => t.MusteriId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class GorusmeYapilandirma : IEntityTypeConfiguration<Gorusme>
{
    public void Configure(EntityTypeBuilder<Gorusme> b)
    {
        b.ToTable("Gorusmeler");
        b.HasKey(g => g.Id);
        b.Property(g => g.Sonuc).HasConversion<string>().HasMaxLength(20);
        b.Property(g => g.VerilenTeklif).HasPrecision(18, 2);
        b.Property(g => g.Notlar).HasMaxLength(1000);

        b.HasOne(g => g.Musteri)
            .WithMany(m => m.Gorusmeler)
            .HasForeignKey(g => g.MusteriId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(g => g.Emlak)
            .WithMany(e => e.Gorusmeler)
            .HasForeignKey(g => g.EmlakId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

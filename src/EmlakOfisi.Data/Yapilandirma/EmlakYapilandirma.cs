using EmlakOfisi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmlakOfisi.Data.Yapilandirma;

/// <summary>
/// Emlak hiyerarşisi TPH (Table-Per-Hierarchy) ile tek tabloya eşlenir.
/// Hangi satırın hangi alt sınıfa ait olduğunu "EmlakTipi" kolonu söyler.
/// Alt sınıfların ortak adlı alanları (Isitma, OdaSayisi, KatSayisi)
/// aynı kolonu paylaşır, böylece tablo gereksiz yere genişlemez.
/// </summary>
public class EmlakYapilandirma : IEntityTypeConfiguration<Emlak>
{
    public void Configure(EntityTypeBuilder<Emlak> b)
    {
        b.ToTable("Emlaklar");
        b.HasKey(e => e.Id);

        b.HasDiscriminator<string>("EmlakTipi")
            .HasValue<Daire>("Daire")
            .HasValue<MustakilEv>("MustakilEv")
            .HasValue<Arsa>("Arsa")
            .HasValue<Isyeri>("Isyeri");
        b.Property<string>("EmlakTipi").HasMaxLength(20);

        b.Property(e => e.Baslik).HasMaxLength(200).IsRequired();
        b.Property(e => e.Fiyat).HasPrecision(18, 2);
        b.Property(e => e.Il).HasMaxLength(50).IsRequired();
        b.Property(e => e.Ilce).HasMaxLength(50).IsRequired();
        b.Property(e => e.Mahalle).HasMaxLength(100);
        b.Property(e => e.Aciklama).HasMaxLength(2000);
        b.Property(e => e.Durum).HasConversion<string>().HasMaxLength(20);

        // Danışman silinirse ilanları da silinmesin: önce ilanlar devredilmeli.
        b.HasOne(e => e.Danisman)
            .WithMany(d => d.Emlaklar)
            .HasForeignKey(e => e.DanismanId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(e => new { e.Il, e.Ilce });
        b.HasIndex(e => e.Fiyat);
    }
}

public class DaireYapilandirma : IEntityTypeConfiguration<Daire>
{
    public void Configure(EntityTypeBuilder<Daire> b)
    {
        b.Property(d => d.OdaSayisi).HasColumnName("OdaSayisi");
        b.Property(d => d.Isitma).HasConversion<string>().HasMaxLength(20).HasColumnName("Isitma");
        b.Property(d => d.Aidat).HasPrecision(18, 2);
    }
}

public class MustakilEvYapilandirma : IEntityTypeConfiguration<MustakilEv>
{
    public void Configure(EntityTypeBuilder<MustakilEv> b)
    {
        b.Property(m => m.OdaSayisi).HasColumnName("OdaSayisi");
        b.Property(m => m.KatSayisi).HasColumnName("KatSayisi");
        b.Property(m => m.Isitma).HasConversion<string>().HasMaxLength(20).HasColumnName("Isitma");
    }
}

public class ArsaYapilandirma : IEntityTypeConfiguration<Arsa>
{
    public void Configure(EntityTypeBuilder<Arsa> b)
    {
        b.Property(a => a.Imar).HasConversion<string>().HasMaxLength(20);
        b.Property(a => a.Ada).HasMaxLength(20);
        b.Property(a => a.Parsel).HasMaxLength(20);
    }
}

public class IsyeriYapilandirma : IEntityTypeConfiguration<Isyeri>
{
    public void Configure(EntityTypeBuilder<Isyeri> b)
    {
        b.Property(i => i.KatSayisi).HasColumnName("KatSayisi");
        b.Property(i => i.KullanimAlani).HasMaxLength(50);
        b.Property(i => i.DevirBedeli).HasPrecision(18, 2);
    }
}

using EmlakOfisi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmlakOfisi.Data.Yapilandirma;

/// <summary>
/// Kisi soyut sınıfı veritabanında ayrı tablo değildir: Danisman ve Musteri
/// kendi tablolarına, Kisi'den miras aldıkları kolonlarla birlikte yazılır.
/// Ortak kolon kuralları bu generic yardımcıda tek yerde tanımlanır.
/// </summary>
internal static class KisiKurallari
{
    public static void Uygula<T>(EntityTypeBuilder<T> b) where T : Kisi
    {
        b.HasKey(k => k.Id);
        b.Property(k => k.Ad).HasMaxLength(50).IsRequired();
        b.Property(k => k.Soyad).HasMaxLength(50).IsRequired();
        b.Property(k => k.Telefon).HasMaxLength(20).IsRequired();
        b.Property(k => k.Eposta).HasMaxLength(100);
    }
}

public class DanismanYapilandirma : IEntityTypeConfiguration<Danisman>
{
    public void Configure(EntityTypeBuilder<Danisman> b)
    {
        b.ToTable("Danismanlar");
        KisiKurallari.Uygula(b);
        b.Property(d => d.KomisyonOrani).HasPrecision(5, 2);
    }
}

public class MusteriYapilandirma : IEntityTypeConfiguration<Musteri>
{
    public void Configure(EntityTypeBuilder<Musteri> b)
    {
        b.ToTable("Musteriler");
        KisiKurallari.Uygula(b);
        b.Property(m => m.ButceMin).HasPrecision(18, 2);
        b.Property(m => m.ButceMax).HasPrecision(18, 2);
        b.Property(m => m.Notlar).HasMaxLength(1000);
    }
}

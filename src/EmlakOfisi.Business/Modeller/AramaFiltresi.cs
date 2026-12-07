using EmlakOfisi.Domain.Entities;

namespace EmlakOfisi.Business.Modeller;

/// <summary>
/// Yapay zeka ile yapılan bir aramanın sonucu: kullanıcının yazdığı cümle ve
/// cümleden çıkarılan arama ölçütleri (Talep). Liste, filtre temizlenene kadar
/// bu ölçütlerle yüklenir; kullanıcıya hangi ölçütlerin uygulandığı gösterilir.
/// </summary>
public sealed class AramaFiltresi
{
    public string Cumle { get; }
    public Talep Talep { get; }

    public AramaFiltresi(string cumle, Talep talep)
    {
        Cumle = cumle.Trim();
        Talep = talep ?? throw new ArgumentNullException(nameof(talep));
    }

    /// <summary>Uygulanan ölçütler, ör. ("Tür", "Daire"), ("Fiyat", "4.000.000 ₺'ye kadar").</summary>
    public IReadOnlyList<(string Baslik, string Deger)> Kriterler
    {
        get
        {
            // Metinler müşteri formundaki talep listesiyle aynı kaynaktan gelir.
            var metin = TalepListeOgesi.Olustur(Talep);
            var liste = new List<(string, string)>();

            if (Talep.IstenenDurum is not null) liste.Add(("Durum", metin.IstenenDurum));
            if (Talep.IstenenTur is not null) liste.Add(("Tür", metin.Tur));
            if (Talep.OdaSayisi is not null) liste.Add(("Oda", metin.OdaSayisi.ToLower(new("tr-TR"))));
            if (Talep.MinFiyat is not null || Talep.MaxFiyat is not null) liste.Add(("Fiyat", metin.FiyatAraligi));
            if (Talep.MinMetrekare is not null) liste.Add(("Alan", "en az " + metin.MinMetrekare));
            if (Talep.Il is not null || Talep.Ilce is not null) liste.Add(("Konum", metin.Konum));

            return liste;
        }
    }

    /// <summary>"Tür: Daire · Oda: en az 3 · Fiyat: 4.000.000 ₺'ye kadar"</summary>
    public string KriterOzeti => string.Join(" · ", Kriterler.Select(k => $"{k.Baslik}: {k.Deger}"));
}

using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EmlakOfisi.Data;

/// <summary>
/// Veritabanını son migration'a getirir ve boşsa örnek kayıtlar ekler.
/// Böylece uygulama ilk açıldığında ekranlar boş görünmez.
/// </summary>
public static class OrnekVeriEkleyici
{
    public static async Task HazirlaAsync(Func<EmlakDbContext> contextOlustur)
    {
        await using var db = contextOlustur();
        await db.Database.MigrateAsync();

        if (await db.Danismanlar.AnyAsync()) return;

        var bugun = DateTime.Today;

        var ayse = new Danisman
        {
            Ad = "Ayşe", Soyad = "Yılmaz", Telefon = "05321112233",
            Eposta = "ayse.yilmaz@emlakofisi.local", KomisyonOrani = 2.5m,
            IseBaslamaTarihi = bugun.AddYears(-4)
        };
        var mehmet = new Danisman
        {
            Ad = "Mehmet", Soyad = "Demir", Telefon = "05334445566",
            Eposta = "mehmet.demir@emlakofisi.local", KomisyonOrani = 2m,
            IseBaslamaTarihi = bugun.AddYears(-2)
        };
        var zeynep = new Danisman
        {
            Ad = "Zeynep", Soyad = "Kaya", Telefon = "05427778899",
            Eposta = "zeynep.kaya@emlakofisi.local", KomisyonOrani = 3m,
            IseBaslamaTarihi = bugun.AddMonths(-8)
        };
        db.Danismanlar.AddRange(ayse, mehmet, zeynep);

        var emlaklar = new List<Emlak>
        {
            new Daire
            {
                Baslik = "Ataşehir'de site içinde 3+1 daire", Fiyat = 3_450_000m, Metrekare = 145,
                Il = "Elazığ", Ilce = "Merkez", Mahalle = "Ataşehir",
                OdaSayisi = 3, SalonSayisi = 1, Kat = 4, BinaKatSayisi = 8, Aidat = 750m,
                Isitma = IsitmaTipi.Kombi, AsansorVarMi = true, BalkonVarMi = true, BinaYasi = 5,
                Durum = EmlakDurumu.Satilik, YayinTarihi = bugun.AddDays(-3), Danisman = ayse,
                Aciklama = "Kapalı otopark, çocuk parkı ve güvenlikli site."
            },
            new Daire
            {
                Baslik = "Üniversite yakını eşyalı 1+1 daire", Fiyat = 12_500m, Metrekare = 60,
                Il = "Elazığ", Ilce = "Merkez", Mahalle = "Üniversite",
                OdaSayisi = 1, SalonSayisi = 1, Kat = 2, BinaKatSayisi = 5, Aidat = 300m,
                Isitma = IsitmaTipi.Kombi, BalkonVarMi = true, BinaYasi = 10,
                Durum = EmlakDurumu.Kiralik, YayinTarihi = bugun.AddDays(-1), Danisman = zeynep,
                Aciklama = "Fırat Üniversitesi'ne yürüme mesafesinde, öğrenciye uygun."
            },
            new Daire
            {
                Baslik = "Çarşı merkezde yatırımlık 2+1 daire", Fiyat = 2_150_000m, Metrekare = 105,
                Il = "Elazığ", Ilce = "Merkez", Mahalle = "Cumhuriyet",
                OdaSayisi = 2, SalonSayisi = 1, Kat = 3, BinaKatSayisi = 6, Aidat = 400m,
                Isitma = IsitmaTipi.MerkeziSistem, AsansorVarMi = true, BinaYasi = 15,
                Durum = EmlakDurumu.Satilik, YayinTarihi = bugun.AddDays(-12), Danisman = mehmet
            },
            new Daire
            {
                Baslik = "Yeni binada geniş 4+1 dubleks", Fiyat = 5_200_000m, Metrekare = 210,
                Il = "Elazığ", Ilce = "Merkez", Mahalle = "Sürsürü",
                OdaSayisi = 4, SalonSayisi = 1, Kat = 7, BinaKatSayisi = 8, Aidat = 1_100m,
                Isitma = IsitmaTipi.YerdenIsitma, AsansorVarMi = true, BalkonVarMi = true, BinaYasi = 1,
                Durum = EmlakDurumu.Satilik, YayinTarihi = bugun.AddDays(-6), Danisman = ayse
            },
            new MustakilEv
            {
                Baslik = "Bahçeli ve havuzlu müstakil villa", Fiyat = 9_750_000m, Metrekare = 280,
                Il = "Elazığ", Ilce = "Merkez", Mahalle = "Hilalkent",
                OdaSayisi = 5, KatSayisi = 2, ArsaAlani = 650, BahceVarMi = true, HavuzVarMi = true,
                GarajVarMi = true, Isitma = IsitmaTipi.YerdenIsitma,
                Durum = EmlakDurumu.Satilik, YayinTarihi = bugun.AddDays(-20), Danisman = mehmet
            },
            new MustakilEv
            {
                Baslik = "Hazar Gölü manzaralı yazlık ev", Fiyat = 4_300_000m, Metrekare = 140,
                Il = "Elazığ", Ilce = "Sivrice", Mahalle = "Gölbaşı",
                OdaSayisi = 3, KatSayisi = 1, ArsaAlani = 500, BahceVarMi = true,
                Isitma = IsitmaTipi.Soba,
                Durum = EmlakDurumu.Satilik, YayinTarihi = bugun.AddDays(-30), Danisman = zeynep,
                Aciklama = "Göle 200 metre, meyve ağaçlı bahçe."
            },
            new Arsa
            {
                Baslik = "Konut imarlı köşe parsel arsa", Fiyat = 1_800_000m, Metrekare = 520,
                Il = "Elazığ", Ilce = "Merkez", Mahalle = "Kırklar",
                Imar = ImarDurumu.Konut, Ada = "1245", Parsel = "7", KaksOrani = 1.5,
                Durum = EmlakDurumu.Satilik, YayinTarihi = bugun.AddDays(-15), Danisman = mehmet
            },
            new Arsa
            {
                Baslik = "Yatırımlık tarla, yola cepheli", Fiyat = 950_000m, Metrekare = 4_800,
                Il = "Elazığ", Ilce = "Kovancılar",
                Imar = ImarDurumu.Tarla, Ada = "318", Parsel = "22",
                Durum = EmlakDurumu.Satilik, YayinTarihi = bugun.AddDays(-40), Danisman = ayse
            },
            new Isyeri
            {
                Baslik = "Ana cadde üzerinde vitrinli dükkan", Fiyat = 35_000m, Metrekare = 90,
                Il = "Elazığ", Ilce = "Merkez", Mahalle = "Rızaiye",
                KullanimAlani = "Dükkan", VitrinVarMi = true, KatSayisi = 1,
                Durum = EmlakDurumu.Kiralik, YayinTarihi = bugun.AddDays(-4), Danisman = zeynep
            },
            new Isyeri
            {
                Baslik = "Devren satılık işletmeli kafe", Fiyat = 2_600_000m, Metrekare = 120,
                Il = "Elazığ", Ilce = "Merkez", Mahalle = "Olgunlar",
                KullanimAlani = "Kafe", VitrinVarMi = true, KatSayisi = 1, DevirBedeli = 400_000m,
                Durum = EmlakDurumu.Satilik, YayinTarihi = bugun.AddDays(-9), Danisman = ayse
            }
        };
        db.Emlaklar.AddRange(emlaklar);

        var ali = new Musteri
        {
            Ad = "Ali", Soyad = "Çelik", Telefon = "05551234567",
            ButceMin = 2_000_000m, ButceMax = 4_000_000m, Notlar = "Çocuklu aile, okula yakın olsun."
        };
        var elif = new Musteri
        {
            Ad = "Elif", Soyad = "Arslan", Telefon = "05069876543",
            ButceMin = 8_000m, ButceMax = 15_000m, Notlar = "Öğrenci, kiralık arıyor."
        };
        var hasan = new Musteri
        {
            Ad = "Hasan", Soyad = "Öztürk", Telefon = "05384561230",
            ButceMin = 500_000m, ButceMax = 2_000_000m, Notlar = "Yatırım amaçlı arsa bakıyor."
        };
        db.Musteriler.AddRange(ali, elif, hasan);

        db.Talepler.AddRange(
            new Talep { Musteri = ali, IstenenDurum = EmlakDurumu.Satilik, IstenenTur = "Daire", OdaSayisi = 3, MaxFiyat = 4_000_000m, Il = "Elazığ" },
            new Talep { Musteri = elif, IstenenDurum = EmlakDurumu.Kiralik, IstenenTur = "Daire", MaxFiyat = 15_000m, Il = "Elazığ", Ilce = "Merkez" },
            new Talep { Musteri = hasan, IstenenDurum = EmlakDurumu.Satilik, IstenenTur = "Arsa", MaxFiyat = 2_000_000m, MinMetrekare = 400 });

        db.Gorusmeler.AddRange(
            new Gorusme
            {
                Musteri = ali, Emlak = emlaklar[0], Tarih = bugun.AddDays(-2),
                Sonuc = GorusmeSonucu.TeklifVerildi, VerilenTeklif = 3_300_000m,
                Notlar = "Daireyi beğendi, fiyatta pazarlık istiyor."
            },
            new Gorusme
            {
                Musteri = elif, Emlak = emlaklar[1], Tarih = bugun,
                Sonuc = GorusmeSonucu.Beklemede, Notlar = "Hafta sonu ailesiyle gelecek."
            });

        await db.SaveChangesAsync();
    }
}

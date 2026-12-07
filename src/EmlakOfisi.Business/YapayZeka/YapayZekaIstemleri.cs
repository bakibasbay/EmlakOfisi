using System.Globalization;
using System.Text;
using EmlakOfisi.Business.Modeller;
using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Enums;

namespace EmlakOfisi.Business;

/// <summary>
/// Yapay zekaya gönderilen talimatlar (istemler) ve ilan bilgilerinin metne dökülmesi.
/// İstemler tek yerde durur; sağlayıcı değişse de aynı kalır.
/// </summary>
internal static class YapayZekaIstemleri
{
    private static readonly CultureInfo Turkce = new("tr-TR");

    /// <summary>Doğal dil aramasında modelden yalnızca Talep alanlarını içeren JSON istenir.</summary>
    public const string AramaTalimati = """
        Sen bir emlak ofisinin arama asistanısın. Kullanıcının Türkçe arama cümlesinden
        arama ölçütlerini çıkar ve YALNIZCA aşağıdaki alanlara sahip tek bir JSON nesnesi döndür.
        Başka alan ekleme, açıklama yazma.

        {
          "minFiyat": sayı veya null,       // TL, tam sayı
          "maxFiyat": sayı veya null,       // TL, tam sayı
          "minMetrekare": sayı veya null,   // en az alan (m²)
          "odaSayisi": tam sayı veya null,  // en az oda sayısı (salon hariç)
          "il": metin veya null,
          "ilce": metin veya null,
          "istenenTur": "Daire" | "Müstakil Ev" | "Arsa" | "İşyeri" | null,
          "istenenDurum": "Satılık" | "Kiralık" | null
        }

        Kurallar:
        - Ölçütü ya cümlede açıkça yazandan ya da aşağıdaki "Akıllı çıkarım" kurallarından al.
          İkisinden de çıkmıyorsa null bırak; tahmin etme, varsayılan değer uydurma.
        - Tutarlar: "4 milyon" = 4000000, "2,5 milyon" = 2500000, "850 bin" = 850000, "15 bin" = 15000.
        - "X altı", "en fazla X", "X'e kadar", "X'i geçmesin" -> maxFiyat. "X üstü", "en az X" -> minFiyat.
          "X ile Y arası" -> minFiyat ve maxFiyat.
        - "3+1" -> odaSayisi 3 (artı işaretinden sonraki salon sayısıdır, alınmaz). "3 odalı" -> 3.
        - "en az 120 m²", "120 metrekareden büyük" -> minMetrekare 120.
        - istenenTur yalnızca şu dört değerden biri olabilir: "Daire", "Müstakil Ev", "Arsa", "İşyeri".
          apartman dairesi -> "Daire"; müstakil, villa, bahçeli ev -> "Müstakil Ev";
          tarla, parsel -> "Arsa"; dükkan, mağaza, ofis, büro -> "İşyeri". Tür belirtilmemişse null.
        - il ve ilce Türkçe karakterlerle, baş harfi büyük yazılır (ör. "Elazığ", "Kovancılar").
        - "merkez", "merkezde", "şehir merkezi" ilçe olarak "Merkez" demektir.
        - İl açıkça söylenmemişse il null kalır; yalnızca ilçe söylendiyse sadece ilce doldurulur.
        - istenenDurum: "kiralık", "kirada", "kiraya", "aylık kira", "aylık X TL" -> "Kiralık";
          "satılık", "satın almak", "almak istiyorum" -> "Satılık". Açıkça anlaşılmıyorsa null.
          Kiralık aramalarda fiyatlar aylık kiradır ("aylık 40 bine kadar" -> maxFiyat 40000).

        Akıllı çıkarım (kullanıcı açıkça yazmasa da amacından anlaşılan ölçütler):
        - "öğrenci", "öğrenciye uygun", "öğrenci evi", "üniversiteli" -> istenenDurum "Kiralık"
          ve maxFiyat 20000 (aylık kira).
        - "geniş aile", "kalabalık aile", "büyük aile", "çocuklu aile", "X çocuklu aile" -> odaSayisi 3 (en az 3 oda).
        - "yatırımlık", "yatırım amaçlı", "yatırım için", "kiraya vermek için almak" -> istenenDurum "Satılık".
        - Cümlede açıkça yazılan değer çıkarımdan önce gelir: "öğrenciye uygun, 25 bine kadar" -> maxFiyat 25000;
          "geniş aile için 5+1" -> odaSayisi 5; "yatırımlık kiralık dükkan" gibi çelişkide açık ifade ("Kiralık") geçerlidir.
        - Çıkarım yalnızca yukarıdaki kadar açık amaçlar için yapılır. "ucuz", "uygun fiyatlı", "lüks",
          "ferah", "güzel", "merkezi yerde" gibi belirsiz ifadelerden fiyat, metrekare, oda ya da konum
          uydurma; bunlar için alan null kalır. Emin değilsen null bırak.
        - "ev", "konut", "oturacak yer" tek başına türü belirtmez (daire de müstakil ev de olabilir): istenenTur null.
        - Çıkarım il, ilçe, metrekare veya tür üretmez; bunlar yalnızca cümlede yazıyorsa doldurulur.

        Örnekler:
        "3+1, 4 milyon altı, Elazığ merkezde daire" ->
        {"minFiyat":null,"maxFiyat":4000000,"minMetrekare":null,"odaSayisi":3,"il":"Elazığ","ilce":"Merkez","istenenTur":"Daire","istenenDurum":null}
        "kiralık 1+1 daire" ->
        {"minFiyat":null,"maxFiyat":null,"minMetrekare":null,"odaSayisi":1,"il":null,"ilce":null,"istenenTur":"Daire","istenenDurum":"Kiralık"}
        "öğrenciye uygun daire" ->
        {"minFiyat":null,"maxFiyat":20000,"minMetrekare":null,"odaSayisi":null,"il":null,"ilce":null,"istenenTur":"Daire","istenenDurum":"Kiralık"}
        "kalabalık bir aile için Kovancılar'da ev" ->
        {"minFiyat":null,"maxFiyat":null,"minMetrekare":null,"odaSayisi":3,"il":null,"ilce":"Kovancılar","istenenTur":null,"istenenDurum":null}
        "yatırımlık arsa" ->
        {"minFiyat":null,"maxFiyat":null,"minMetrekare":null,"odaSayisi":null,"il":null,"ilce":null,"istenenTur":"Arsa","istenenDurum":"Satılık"}
        "uygun fiyatlı daire" ->
        {"minFiyat":null,"maxFiyat":null,"minMetrekare":null,"odaSayisi":null,"il":null,"ilce":null,"istenenTur":"Daire","istenenDurum":null}
        """;

    public const string AciklamaTalimati = """
        Sen deneyimli bir emlak danışmanısın. Sana verilen ilan bilgilerinden, ilan sitelerinde
        kullanılacak kısa ve akıcı bir Türkçe ilan açıklaması yaz.

        Kurallar:
        - 60-110 kelime, en fazla iki kısa paragraf.
        - Yalnızca verilen bilgileri kullan. Verilmeyen özellikleri (manzara, site, otopark,
          okula yakınlık vb.) kesinlikle uydurma.
        - Abartılı reklam dilinden, emojiden, başlıktan, madde işaretinden ve markdown'dan kaçın.
        - Fiyatı ve tam adresi tekrar etmek zorunda değilsin; mahalle/ilçe adı kullanılabilir.
        - Kiralık ilanlarda kiracıya, satılık ilanlarda alıcıya hitap et.
        - Son cümle kısa bir davet olsun (ör. "Ayrıntılı bilgi ve randevu için ofisimizle iletişime geçebilirsiniz.").
        - Yalnızca açıklama metnini döndür.
        """;

    /// <summary>
    /// İlanın bilgilerini yapay zekaya verilecek düz metne çevirir.
    /// Ortak alanlar Emlak'tan, türe özgü alanlar alt sınıftan gelir; özet satırı
    /// alt sınıfın kendi OzetBilgi() uygulamasıdır (çok biçimlilik).
    /// </summary>
    public static string IlanBilgileri(Emlak emlak)
    {
        var durum = EmlakListeOgesi.DurumMetni(emlak.Durum);
        var konum = string.Join(", ", new[] { emlak.Mahalle, emlak.Ilce, emlak.Il }
            .Where(s => !string.IsNullOrWhiteSpace(s)));

        var b = new StringBuilder();
        Satir(b, "Tür", $"{emlak.EmlakTuru} ({durum})");
        Satir(b, "Başlık", emlak.Baslik);
        Satir(b, "Konum", konum);
        Satir(b, emlak.Durum == EmlakDurumu.Kiralik ? "Aylık kira" : "Fiyat", Tl(emlak.Fiyat));
        Satir(b, "Alan", $"{emlak.Metrekare.ToString("N0", Turkce)} m²");
        Satir(b, "Özet", emlak.OzetBilgi());

        switch (emlak)
        {
            case Daire d:
                Satir(b, "Oda", $"{d.OdaSayisi}+{d.SalonSayisi}");
                Satir(b, "Bulunduğu kat", $"{d.Kat}. kat / {d.BinaKatSayisi} katlı bina");
                Satir(b, "Bina yaşı", d.BinaYasi == 0 ? "Yeni bina" : $"{d.BinaYasi} yıl");
                Satir(b, "Isıtma", EnumAdlari.Isitma[d.Isitma]);
                if (d.Aidat > 0) Satir(b, "Aidat", Tl(d.Aidat));
                Satir(b, "Asansör", EvetHayir(d.AsansorVarMi));
                Satir(b, "Balkon", EvetHayir(d.BalkonVarMi));
                break;

            case MustakilEv m:
                Satir(b, "Oda", m.OdaSayisi.ToString(Turkce));
                Satir(b, "Kat sayısı", m.KatSayisi.ToString(Turkce));
                if (m.ArsaAlani > 0) Satir(b, "Arsa alanı", $"{m.ArsaAlani.ToString("N0", Turkce)} m²");
                Satir(b, "Isıtma", EnumAdlari.Isitma[m.Isitma]);
                Satir(b, "Bahçe", EvetHayir(m.BahceVarMi));
                Satir(b, "Havuz", EvetHayir(m.HavuzVarMi));
                Satir(b, "Garaj", EvetHayir(m.GarajVarMi));
                break;

            case Arsa a:
                Satir(b, "İmar durumu", EnumAdlari.Imar[a.Imar]);
                if (a.KaksOrani > 0) Satir(b, "KAKS (emsal)", a.KaksOrani.ToString("0.##", Turkce));
                Satir(b, "Tapu hazır", EvetHayir(a.TapuHazirMi));
                break;

            case Isyeri i:
                Satir(b, "Kullanım", i.KullanimAlani);
                Satir(b, "Kat sayısı", i.KatSayisi.ToString(Turkce));
                Satir(b, "Vitrin", EvetHayir(i.VitrinVarMi));
                if (i.DevirBedeli > 0) Satir(b, "Devir bedeli", Tl(i.DevirBedeli));
                break;
        }

        if (!string.IsNullOrWhiteSpace(emlak.Aciklama))
            Satir(b, "Danışmanın mevcut notu", emlak.Aciklama.Trim());

        return b.ToString();
    }

    private static void Satir(StringBuilder b, string etiket, string? deger)
    {
        if (!string.IsNullOrWhiteSpace(deger)) b.Append("- ").Append(etiket).Append(": ").AppendLine(deger);
    }

    private static string Tl(decimal tutar) => $"{tutar.ToString("N0", Turkce)} TL";

    private static string EvetHayir(bool var) => var ? "Var" : "Yok";
}

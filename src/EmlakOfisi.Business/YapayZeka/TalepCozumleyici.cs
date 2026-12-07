using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Enums;
using EmlakOfisi.Domain.Exceptions;

namespace EmlakOfisi.Business;

/// <summary>
/// Yapay zekanın döndürdüğü JSON'u Talep nesnesine çevirir ve değerleri
/// uygulamanın beklediği biçime getirir (tür adları, il/ilçe yazımı, eksi/sıfır değerler).
/// Ağdan bağımsızdır; bu yüzden ayrı sınıftadır ve tek başına test edilebilir.
/// </summary>
public static class TalepCozumleyici
{
    private static readonly CultureInfo Turkce = new("tr-TR");

    private static readonly JsonSerializerOptions Secenekler = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    /// <summary>
    /// Tür adlarının sadeleştirilmiş hâli -> EmlakFabrikasi'ndaki resmi tür adı.
    /// Resmi adların kendileri de (ör. "Müstakil Ev" -> "mustakilev") eklenir.
    /// </summary>
    private static readonly Dictionary<string, string> TurEsAnlamlilari = TurSozluguOlustur();

    /// <summary>Modelden beklenen JSON'un karşılığı; yalnızca Talep alanları.</summary>
    private sealed class TalepJson
    {
        public decimal? MinFiyat { get; set; }
        public decimal? MaxFiyat { get; set; }
        public double? MinMetrekare { get; set; }
        public double? OdaSayisi { get; set; }
        public string? Il { get; set; }
        public string? Ilce { get; set; }
        public string? IstenenTur { get; set; }
        public string? IstenenDurum { get; set; }
    }

    public static Talep Coz(string yanit)
    {
        TalepJson? veri;
        try
        {
            veri = JsonSerializer.Deserialize<TalepJson>(JsonNesnesiniAyikla(yanit), Secenekler);
        }
        catch (JsonException ex)
        {
            throw new YapayZekaException(YapayZekaHataTuru.GecersizYanit,
                "Yapay zekanın yanıtı arama ölçütlerine çevrilemedi. Cümleyi biraz değiştirip tekrar deneyin.", ex);
        }

        if (veri is null)
            throw new YapayZekaException(YapayZekaHataTuru.GecersizYanit,
                "Yapay zeka boş bir yanıt döndürdü. Tekrar deneyin.");

        var talep = new Talep
        {
            MinFiyat = Pozitif(veri.MinFiyat),
            MaxFiyat = Pozitif(veri.MaxFiyat),
            MinMetrekare = veri.MinMetrekare > 0 ? veri.MinMetrekare : null,
            OdaSayisi = veri.OdaSayisi > 0 ? (int)Math.Round(veri.OdaSayisi.Value) : null,
            Il = KonumAdi(veri.Il),
            Ilce = KonumAdi(veri.Ilce),
            IstenenTur = TurAdi(veri.IstenenTur),
            IstenenDurum = DurumDegeri(veri.IstenenDurum)
        };

        // "2 ile 3 milyon arası" ters yazılırsa düzelt.
        if (talep.MinFiyat > talep.MaxFiyat)
            (talep.MinFiyat, talep.MaxFiyat) = (talep.MaxFiyat, talep.MinFiyat);

        if (talep is { MinFiyat: null, MaxFiyat: null, MinMetrekare: null, OdaSayisi: null,
                       Il: null, Ilce: null, IstenenTur: null, IstenenDurum: null })
            throw new GecersizVeriException(
                "Cümleden bir arama ölçütü çıkarılamadı. Örneğin şöyle yazabilirsiniz:\n" +
                "\"3+1, 4 milyon altı, Elazığ merkezde daire\"");

        return talep;
    }

    /// <summary>Model JSON'u ```json ... ``` bloğuna sarmış olabilir; ilk { ile son } arası alınır.</summary>
    private static string JsonNesnesiniAyikla(string metin)
    {
        var bas = metin.IndexOf('{');
        var son = metin.LastIndexOf('}');
        return bas >= 0 && son > bas ? metin[bas..(son + 1)] : metin;
    }

    private static decimal? Pozitif(decimal? deger) => deger > 0 ? deger : null;

    /// <summary>"ELAZIĞ", "elazığ" -> "Elazığ". Boş ya da "null" metni null olur.</summary>
    private static string? KonumAdi(string? ad)
    {
        if (string.IsNullOrWhiteSpace(ad) || ad.Trim().Equals("null", StringComparison.OrdinalIgnoreCase))
            return null;

        return Turkce.TextInfo.ToTitleCase(ad.Trim().ToLower(Turkce));
    }

    /// <summary>Modelin yazdığı tür adını resmi tür adına çevirir; tanınmazsa tür filtresi uygulanmaz.</summary>
    private static string? TurAdi(string? tur)
        => string.IsNullOrWhiteSpace(tur) ? null : TurEsAnlamlilari.GetValueOrDefault(Sadelestir(tur));

    /// <summary>"Kiralık", "KİRALIK", "kiralik" -> EmlakDurumu.Kiralik. Başka bir değer filtre uygulamaz.</summary>
    private static EmlakDurumu? DurumDegeri(string? durum)
        => string.IsNullOrWhiteSpace(durum) ? null : Sadelestir(durum) switch
        {
            "satilik" or "satis" => EmlakDurumu.Satilik,
            "kiralik" or "kira" => EmlakDurumu.Kiralik,
            _ => null
        };

    private static Dictionary<string, string> TurSozluguOlustur()
    {
        var sozluk = EmlakFabrikasi.Turler.ToDictionary(Sadelestir, t => t);

        void Ekle(string resmi, params string[] esAnlamlilar)
        {
            foreach (var e in esAnlamlilar) sozluk[Sadelestir(e)] = resmi;
        }

        Ekle("Daire", "apartman dairesi", "apartman", "residence");
        Ekle("Müstakil Ev", "müstakil", "villa", "müstakil ev", "mustakilev");
        Ekle("Arsa", "tarla", "parsel");
        Ekle("İşyeri", "iş yeri", "dükkan", "dükkân", "mağaza", "ofis", "büro");
        return sozluk;
    }

    /// <summary>"Müstakil Ev" -> "mustakilev": küçük harf, Türkçe harfler sadeleşir, boşluklar atılır.</summary>
    private static string Sadelestir(string metin)
    {
        var b = new StringBuilder(metin.Length);
        foreach (var h in metin.Trim().ToLower(Turkce))
        {
            var sade = h switch
            {
                'ç' => 'c', 'ğ' => 'g', 'ı' => 'i', 'ö' => 'o', 'ş' => 's', 'ü' => 'u', 'â' => 'a', 'î' => 'i', 'û' => 'u',
                _ => h
            };
            if (char.IsLetterOrDigit(sade)) b.Append(sade);
        }
        return b.ToString();
    }
}

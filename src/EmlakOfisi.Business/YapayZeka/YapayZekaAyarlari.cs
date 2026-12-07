using System.Text.RegularExpressions;
using EmlakOfisi.Data;

namespace EmlakOfisi.Business;

/// <summary>
/// appsettings.json'daki "YapayZeka" bölümü. Anahtar koda gömülmez; her istekte
/// dosyadan okunur, böylece program açıkken anahtar değiştirilse de geçerli olur.
/// Bilerek record değil: record'un otomatik ToString'i anahtarı yazdırırdı.
/// </summary>
public sealed class YapayZekaAyarlari
{
    public const string VarsayilanModel = "gemini-3.5-flash-lite";
    public const string VarsayilanAdres = "https://generativelanguage.googleapis.com/v1beta/openai/chat/completions";
    private const int VarsayilanZamanAsimiSaniye = 45;

    public string? ApiAnahtari { get; }
    public string Model { get; }
    public string BaseUrl { get; }
    public TimeSpan ZamanAsimi { get; }

    public YapayZekaAyarlari(string? apiAnahtari, string? model = null, string? baseUrl = null,
        TimeSpan? zamanAsimi = null)
    {
        ApiAnahtari = apiAnahtari?.Trim();
        Model = string.IsNullOrWhiteSpace(model) ? VarsayilanModel : model.Trim();
        BaseUrl = string.IsNullOrWhiteSpace(baseUrl) ? VarsayilanAdres : baseUrl.Trim();
        ZamanAsimi = zamanAsimi ?? TimeSpan.FromSeconds(VarsayilanZamanAsimiSaniye);
    }

    /// <summary>
    /// Anahtar boşsa veya örnek dosyadaki gibi bir yer tutucuysa
    /// (yalnızca büyük harf ve alt çizgi, ör. BURAYA_..._YAZIN) kullanılamaz.
    /// </summary>
    public bool AnahtarTanimliMi
        => !string.IsNullOrWhiteSpace(ApiAnahtari) && !Regex.IsMatch(ApiAnahtari, "^[A-Z_]+$");

    /// <summary>Ayarları appsettings.json'dan okur. Dosya ya da bölüm yoksa anahtarsız döner.</summary>
    public static YapayZekaAyarlari Oku()
    {
        var sure = int.TryParse(Deger("ZamanAsimiSaniye"), out var saniye) && saniye > 0
            ? TimeSpan.FromSeconds(saniye)
            : (TimeSpan?)null;

        return new YapayZekaAyarlari(Deger("ApiAnahtari"), Deger("Model"), Deger("BaseUrl"), sure);
    }

    private static string? Deger(string anahtar)
    {
        try
        {
            return UygulamaAyarlari.Oku("YapayZeka", anahtar);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
                                       or System.Text.Json.JsonException or InvalidOperationException)
        {
            // Dosya yok / bozuk / değer metin değil: bu ayar tanımsız sayılır.
            // Eksik anahtar, ilk yapay zeka çağrısında anlaşılır bir mesajla bildirilir.
            return null;
        }
    }
}

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Enums;
using EmlakOfisi.Domain.Exceptions;

namespace EmlakOfisi.Business;

/// <summary>
/// IYapayZekaServisi'nin OpenAI uyumlu "chat/completions" uç noktası kullanan uygulaması.
/// Varsayılan sağlayıcı Google Gemini'nin OpenAI uyumlu uç noktasıdır
/// (https://generativelanguage.googleapis.com/v1beta/openai/chat/completions, Bearer anahtar);
/// adres ve model appsettings.json'dan değiştirilebilir, aynı kod OpenAI uyumlu başka
/// sağlayıcılarla da çalışır.
///
/// HttpClient ve ayar okuyucu dışarıdan verilir (bağımlılık enjeksiyonu): uygulamada tek bir
/// HttpClient paylaşılır, testlerde sahte bir HttpMessageHandler ile ağa çıkmadan denenebilir.
/// Tüm ağ/HTTP/JSON hataları Türkçe mesajlı YapayZekaException'a çevrilir; API anahtarı
/// hiçbir mesaja, istisnaya veya loga yazılmaz.
/// </summary>
public class OpenAiUyumluYapayZekaServisi : IYapayZekaServisi
{
    private const int HataAyrintisiUzunlugu = 200;

    /// <summary>503 (yoğunluk) yanıtında ilk istekten sonra yapılacak ek deneme sayısı.</summary>
    private const int EkDenemeSayisi = 2;

    /// <summary>503 sonrası iki deneme arasındaki bekleme.</summary>
    private static readonly TimeSpan DenemeAraligi = TimeSpan.FromSeconds(2);

    private readonly HttpClient _http;
    private readonly Func<YapayZekaAyarlari> _ayarlariOku;

    public OpenAiUyumluYapayZekaServisi(HttpClient http, Func<YapayZekaAyarlari> ayarlariOku)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _ayarlariOku = ayarlariOku ?? throw new ArgumentNullException(nameof(ayarlariOku));
    }

    public bool AnahtarTanimliMi => _ayarlariOku().AnahtarTanimliMi;

    public async Task<Talep> TalebeDonusturAsync(string cumle, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(cumle))
            throw new GecersizVeriException("Arama cümlesi boş olamaz.");

        var yanit = await TamamlaAsync(YapayZekaIstemleri.AramaTalimati, cumle.Trim(),
            jsonIste: true, sicaklik: 0, iptal);

        return TalepCozumleyici.Coz(yanit);
    }

    public async Task<string> IlanAciklamasiYazAsync(Emlak emlak, CancellationToken iptal = default)
    {
        ArgumentNullException.ThrowIfNull(emlak);

        var yanit = await TamamlaAsync(YapayZekaIstemleri.AciklamaTalimati,
            YapayZekaIstemleri.IlanBilgileri(emlak), jsonIste: false, sicaklik: 0.7, iptal);

        return AciklamayiTemizle(yanit);
    }

    // ---------------- HTTP ----------------

    /// <summary>Tek bir sohbet tamamlama isteği gönderir ve modelin yanıt metnini döner.</summary>
    private async Task<string> TamamlaAsync(string talimat, string mesaj, bool jsonIste, double sicaklik,
        CancellationToken iptal)
    {
        var ayarlar = _ayarlariOku();

        if (!ayarlar.AnahtarTanimliMi)
            throw new YapayZekaException(YapayZekaHataTuru.AnahtarEksik,
                "Yapay zeka API anahtarı tanımlı değil.\n" +
                "appsettings.json dosyasındaki \"YapayZeka\" bölümünün \"ApiAnahtari\" alanına " +
                "yapay zeka sağlayıcısının API anahtarını (Gemini için Google AI Studio'dan alınan anahtar) yazın.");

        if (!Uri.TryCreate(ayarlar.BaseUrl, UriKind.Absolute, out var adres) ||
            adres.Scheme is not ("https" or "http"))
            throw new YapayZekaException(YapayZekaHataTuru.AyarHatali,
                "appsettings.json'daki YapayZeka:BaseUrl geçerli bir adres değil.");

        var govde = new Dictionary<string, object>
        {
            ["model"] = ayarlar.Model,
            ["temperature"] = sicaklik,
            ["messages"] = new[]
            {
                new { role = "system", content = talimat },
                new { role = "user", content = mesaj }
            }
        };
        if (jsonIste) govde["response_format"] = new { type = "json_object" };

        // 503 (sağlayıcı yoğun) geçici bir durumdur: kullanıcıya göstermeden önce
        // DenemeAraligi arayla EkDenemeSayisi kez daha denenir. Diğer hatalar hemen bildirilir.
        for (var deneme = 1; ; deneme++)
        {
            // HttpRequestMessage yalnızca bir kez gönderilebilir; her denemede yenisi oluşturulur.
            using var istek = new HttpRequestMessage(HttpMethod.Post, adres) { Content = JsonContent.Create(govde) };
            istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ayarlar.ApiAnahtari);
            istek.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Zaman aşımı istek başına uygulanır; kullanıcının kendi iptaliyle karışmasın diye ayrı tutulur.
            using var sure = CancellationTokenSource.CreateLinkedTokenSource(iptal);
            sure.CancelAfter(ayarlar.ZamanAsimi);

            try
            {
                using var yanit = await _http.SendAsync(istek, sure.Token);
                var metin = await yanit.Content.ReadAsStringAsync(sure.Token);

                if (yanit.StatusCode == HttpStatusCode.ServiceUnavailable && deneme <= EkDenemeSayisi)
                {
                    await Task.Delay(DenemeAraligi, iptal);
                    continue;
                }

                if (!yanit.IsSuccessStatusCode)
                    throw DurumHatasi(yanit, metin, ayarlar, deneme);

                return IcerigiAl(metin);
            }
            catch (OperationCanceledException ex) when (!iptal.IsCancellationRequested)
            {
                throw new YapayZekaException(YapayZekaHataTuru.ZamanAsimi,
                    $"Yapay zeka {ayarlar.ZamanAsimi.TotalSeconds:0} saniye içinde yanıt vermedi. " +
                    "Bağlantınızı kontrol edip tekrar deneyin.", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new YapayZekaException(YapayZekaHataTuru.AgHatasi,
                    "Yapay zeka servisine ulaşılamadı. İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
            }
        }
    }

    /// <summary>Başarısız HTTP durum kodunu kullanıcıya anlatılabilir bir hataya çevirir.</summary>
    private static YapayZekaException DurumHatasi(HttpResponseMessage yanit, string govde, YapayZekaAyarlari ayarlar,
        int denemeSayisi)
    {
        var kod = (int)yanit.StatusCode;

        var ayrinti = ApiHataMesaji(govde);

        // Gemini geçersiz anahtarı 401 yerine 400 ("API key not valid") ile bildirir.
        var anahtarHatasi = yanit.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden ||
                            (yanit.StatusCode == HttpStatusCode.BadRequest &&
                             ayrinti?.Contains("API key", StringComparison.OrdinalIgnoreCase) == true);

        return yanit.StatusCode switch
        {
            _ when anahtarHatasi => new YapayZekaException(
                YapayZekaHataTuru.YetkiReddedildi,
                $"Yapay zeka servisi API anahtarını kabul etmedi (HTTP {kod}).\n" +
                "appsettings.json'daki YapayZeka:ApiAnahtari değerinin bu sağlayıcıya ait, geçerli ve " +
                "etkin bir API anahtarı olduğunu kontrol edin (Gemini için Google AI Studio)."),

            HttpStatusCode.TooManyRequests => new YapayZekaException(
                YapayZekaHataTuru.KotaAsildi,
                "Yapay zeka kullanım sınırı aşıldı (HTTP 429). Ücretsiz katmanda sağlayıcı " +
                "dakikalık ve günlük istek sınırı uygular. " + BeklemeOnerisi(yanit)),

            HttpStatusCode.NotFound => new YapayZekaException(
                YapayZekaHataTuru.AyarHatali,
                $"Yapay zeka modeli veya adresi bulunamadı (HTTP 404). appsettings.json'daki " +
                $"YapayZeka:Model (\"{ayarlar.Model}\") ve YapayZeka:BaseUrl ayarlarını kontrol edin."),

            HttpStatusCode.ServiceUnavailable => new YapayZekaException(
                YapayZekaHataTuru.SunucuHatasi,
                $"Yapay zeka servisi şu anda çok yoğun (HTTP 503); {denemeSayisi} kez denendi. " +
                "Biraz sonra tekrar deneyin."),

            _ when kod >= 500 => new YapayZekaException(
                YapayZekaHataTuru.SunucuHatasi,
                $"Yapay zeka servisi şu anda hizmet veremiyor (HTTP {kod}). Biraz sonra tekrar deneyin."),

            _ => new YapayZekaException(
                YapayZekaHataTuru.IstekReddedildi,
                $"Yapay zeka isteği reddedildi (HTTP {kod})." +
                (ayrinti is not null ? $"\nServisin açıklaması: {ayrinti}" : string.Empty))
        };
    }

    private static string BeklemeOnerisi(HttpResponseMessage yanit)
    {
        var bekleme = yanit.Headers.RetryAfter?.Delta
                      ?? (yanit.Headers.RetryAfter?.Date is { } tarih ? tarih - DateTimeOffset.Now : null);

        return bekleme switch
        {
            null => "Bir süre bekleyip tekrar deneyin.",
            { TotalHours: >= 1 } s => $"Yaklaşık {Math.Ceiling(s.TotalHours):0} saat sonra tekrar deneyin (günlük sınır dolmuş olabilir).",
            { TotalMinutes: >= 1 } s => $"Yaklaşık {Math.Ceiling(s.TotalMinutes):0} dakika sonra tekrar deneyin.",
            { } s => $"Yaklaşık {Math.Max(1, Math.Ceiling(s.TotalSeconds)):0} saniye sonra tekrar deneyin."
        };
    }

    /// <summary>
    /// Hata gövdesindeki açıklama ({"error":{"message":...}} veya {"message":...}), kısaltılmış.
    /// Gemini bazı hataları tek elemanlı bir dizi içinde ([{"error":{...}}]) döndürür.
    /// </summary>
    private static string? ApiHataMesaji(string govde)
    {
        try
        {
            using var belge = JsonDocument.Parse(govde);
            var kok = belge.RootElement;
            if (kok.ValueKind == JsonValueKind.Array && kok.GetArrayLength() > 0) kok = kok[0];
            string? mesaj = null;

            if (kok.ValueKind == JsonValueKind.Object && kok.TryGetProperty("error", out var hata))
                mesaj = hata.ValueKind == JsonValueKind.Object && hata.TryGetProperty("message", out var m)
                    ? m.GetString()
                    : hata.ValueKind == JsonValueKind.String ? hata.GetString() : null;
            else if (kok.ValueKind == JsonValueKind.Object && kok.TryGetProperty("message", out var m2))
                mesaj = m2.GetString();

            if (string.IsNullOrWhiteSpace(mesaj)) return null;
            mesaj = mesaj.Trim();
            return mesaj.Length > HataAyrintisiUzunlugu ? mesaj[..HataAyrintisiUzunlugu] + "…" : mesaj;
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException)
        {
            return null; // Gövde JSON değilse ayrıntısız mesaj yeterli.
        }
    }

    /// <summary>Başarılı yanıttan choices[0].message.content metnini çıkarır.</summary>
    private static string IcerigiAl(string govde)
    {
        string? icerik;
        string? bitisNedeni;

        try
        {
            using var belge = JsonDocument.Parse(govde);
            var secim = belge.RootElement.GetProperty("choices")[0];
            bitisNedeni = secim.TryGetProperty("finish_reason", out var b) && b.ValueKind == JsonValueKind.String
                ? b.GetString()
                : null;
            icerik = secim.GetProperty("message").TryGetProperty("content", out var c) &&
                     c.ValueKind == JsonValueKind.String
                ? c.GetString()
                : null;
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException
                                       or IndexOutOfRangeException or ArgumentOutOfRangeException)
        {
            throw new YapayZekaException(YapayZekaHataTuru.GecersizYanit,
                "Yapay zeka servisinden beklenmeyen biçimde bir yanıt geldi. Tekrar deneyin.", ex);
        }

        if (bitisNedeni == "content_filter")
            throw new YapayZekaException(YapayZekaHataTuru.IstekReddedildi,
                "Yapay zeka içerik filtresi nedeniyle yanıt vermedi. Metni değiştirip tekrar deneyin.");

        if (string.IsNullOrWhiteSpace(icerik))
            throw new YapayZekaException(YapayZekaHataTuru.GecersizYanit,
                "Yapay zeka boş bir yanıt döndürdü. Tekrar deneyin.");

        return icerik.Trim();
    }

    /// <summary>Model bazen metni tırnak içine alır veya markdown kalın yazı ekler; bunlar atılır.</summary>
    private static string AciklamayiTemizle(string metin)
    {
        var temiz = metin.Replace("**", string.Empty).Trim().Trim('"', '“', '”').Trim();
        return temiz.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
    }
}

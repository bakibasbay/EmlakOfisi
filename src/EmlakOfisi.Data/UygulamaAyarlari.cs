using System.Text.Json;

namespace EmlakOfisi.Data;

/// <summary>
/// appsettings.json dosyasını bulur ve okur. Dosya uygulama klasöründe ya da
/// üst klasörlerde (çözüm kökü) aranır; böylece hem çalışırken hem de
/// "dotnet ef" komutlarında aynı ayar kullanılır.
/// </summary>
public static class UygulamaAyarlari
{
    private const string DosyaAdi = "appsettings.json";

    public static string AyarDosyasiYolu()
    {
        var baslangiclar = new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() };

        foreach (var baslangic in baslangiclar)
        {
            var klasor = new DirectoryInfo(baslangic);
            for (var i = 0; i < 8 && klasor is not null; i++, klasor = klasor.Parent)
            {
                var yol = Path.Combine(klasor.FullName, DosyaAdi);
                if (File.Exists(yol)) return yol;
            }
        }

        throw new FileNotFoundException(
            "appsettings.json bulunamadı. appsettings.ornek.json dosyasını kopyalayıp " +
            "appsettings.json olarak çözüm klasörüne kaydedin.");
    }

    public static string? Oku(string bolum, string anahtar)
    {
        using var belge = JsonDocument.Parse(File.ReadAllText(AyarDosyasiYolu()));

        return belge.RootElement.TryGetProperty(bolum, out var b) &&
               b.TryGetProperty(anahtar, out var deger)
            ? deger.GetString()
            : null;
    }

    public static string BaglantiDizesi()
        => Oku("ConnectionStrings", "EmlakDb")
           ?? throw new InvalidOperationException(
               "appsettings.json içinde ConnectionStrings:EmlakDb tanımlı değil.");
}

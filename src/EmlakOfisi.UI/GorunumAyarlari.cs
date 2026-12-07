using System.IO;
using System.Text.Json;
using DevExpress.LookAndFeel;
using DevExpress.Skins;

namespace EmlakOfisi.UI;

/// <summary>
/// Kullanıcının seçtiği tema ve paleti hatırlar. Seçim, kullanıcıya özel
/// %LocalAppData%\EmlakOfisi\gorunum.json dosyasına yazılır ve program bir
/// sonraki açılışta aynı görünümle başlar. Dosya yoksa veya bozuksa
/// varsayılan görünüm (WXI, "Freshness" paleti) kullanılır.
/// </summary>
public static class GorunumAyarlari
{
    private static readonly string Dosya = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "EmlakOfisi", "gorunum.json");

    /// <summary>Dosyada saklanan seçim. Palet boşsa temanın varsayılan paletidir.</summary>
    private sealed record Secim(string Tema, string? Palet);

    /// <summary>Kayıtlı görünümü uygular ve sonraki değişiklikleri kaydetmeye başlar.</summary>
    public static void Baslat()
    {
        Uygula(Oku());
        UserLookAndFeel.Default.StyleChanged += (_, _) => Kaydet();
    }

    private static Secim? Oku()
    {
        try
        {
            return File.Exists(Dosya)
                ? JsonSerializer.Deserialize<Secim>(File.ReadAllText(Dosya))
                : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return null; // Bozuk veya okunamayan dosya varsayılan görünümle açılışı engellemez.
        }
    }

    private static void Uygula(Secim? secim)
    {
        // Kayıt yoksa ya da kayıtlı tema bu DevExpress sürümünde bulunmuyorsa varsayılan.
        // "Freshness", WXI'nin varsayılan paletinin listede görünen adıdır (API'de WXI.Default).
        if (secim is null || SkinManager.Default.Skins[secim.Tema] is null)
        {
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI, SkinSvgPalette.WXI.Default);
            return;
        }

        if (string.IsNullOrEmpty(secim.Palet))
            UserLookAndFeel.Default.SetSkinStyle(secim.Tema);
        else
            UserLookAndFeel.Default.SetSkinStyle(secim.Tema, secim.Palet);
    }

    private static void Kaydet()
    {
        var gorunum = UserLookAndFeel.Default;
        var secim = new Secim(gorunum.ActiveSkinName, gorunum.ActiveSvgPaletteName);

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Dosya)!);
            File.WriteAllText(Dosya, JsonSerializer.Serialize(secim));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Görünüm tercihi kritik değil: yazılamazsa program normal çalışmaya devam eder.
        }
    }
}

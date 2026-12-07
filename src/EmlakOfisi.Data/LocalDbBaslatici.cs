using System.ComponentModel;
using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace EmlakOfisi.Data;

/// <summary>
/// SQL Server LocalDB örneği durmuş ya da kendiliğinden başlatılamamışsa
/// (ör. "0x89c5010a" başlatma hatası) "sqllocaldb start" komutuyla başlatır.
/// Yalnızca bağlantı dizesi LocalDB'yi gösteriyorsa kullanılır.
/// </summary>
public static class LocalDbBaslatici
{
    private const string LocalDbOneki = @"(localdb)\";
    private static readonly TimeSpan KomutZamanAsimi = TimeSpan.FromSeconds(60);

    /// <summary>
    /// Bağlantı dizesi LocalDB'yi gösteriyorsa örnek adını döner
    /// ("(localdb)\MSSQLLocalDB" -> "MSSQLLocalDB"), göstermiyorsa null.
    /// </summary>
    public static string? OrnekAdi(string baglantiDizesi)
    {
        string? kaynak;
        try
        {
            kaynak = new SqlConnectionStringBuilder(baglantiDizesi).DataSource?.Trim();
        }
        catch (ArgumentException)
        {
            return null; // Bozuk bağlantı dizesi: başlatılacak bir LocalDB yok.
        }

        if (kaynak is null || !kaynak.StartsWith(LocalDbOneki, StringComparison.OrdinalIgnoreCase))
            return null;

        var ad = kaynak[LocalDbOneki.Length..].Trim();
        return ad.Length > 0 ? ad : null;
    }

    /// <summary>
    /// Hata, sunucuya hiç bağlanılamamasından (LocalDB'nin başlatılamaması, örneğe
    /// ulaşılamaması) kaynaklanıyor olabilir mi? SQL komutu hataları bu gruba girmez.
    /// </summary>
    public static bool BaglantiHatasiMi(Exception hata)
    {
        for (var e = hata; e is not null; e = e.InnerException)
        {
            if (e is not SqlException sql) continue;

            if (sql.Message.Contains("Local Database Runtime", StringComparison.OrdinalIgnoreCase) ||
                sql.Message.Contains("LocalDB", StringComparison.OrdinalIgnoreCase) ||
                sql.Message.Contains("0x89c5", StringComparison.OrdinalIgnoreCase))
                return true;

            // SNI bağlantı hataları: -2 zaman aşımı, 2/53 sunucu bulunamadı, 233/10054 bağlantı koptu.
            foreach (SqlError ayrinti in sql.Errors)
                if (ayrinti.Number is -2 or 2 or 53 or 233 or 10054)
                    return true;
        }

        return false;
    }

    /// <summary>
    /// "sqllocaldb start &lt;örnek&gt;" çalıştırır ve bitmesini bekler.
    /// Komut başarılı olduysa true; sqllocaldb bulunamadıysa, hata verdiyse
    /// ya da zamanında bitmediyse false döner (istisna fırlatmaz).
    /// </summary>
    public static async Task<bool> BaslatAsync(string ornekAdi, CancellationToken iptal = default)
    {
        var bilgi = new ProcessStartInfo("sqllocaldb")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        bilgi.ArgumentList.Add("start");
        bilgi.ArgumentList.Add(ornekAdi);

        try
        {
            using var surec = Process.Start(bilgi);
            if (surec is null) return false;

            // Çıktılar okunmazsa tampon dolunca komut takılabilir.
            var cikti = surec.StandardOutput.ReadToEndAsync(iptal);
            var hataCiktisi = surec.StandardError.ReadToEndAsync(iptal);

            using var sure = CancellationTokenSource.CreateLinkedTokenSource(iptal);
            sure.CancelAfter(KomutZamanAsimi);
            await surec.WaitForExitAsync(sure.Token);
            await Task.WhenAll(cikti, hataCiktisi);

            // sqllocaldb başarısız olduğunda da 0 ile çıkar ("... failed because of the following
            // error"); hatayı yalnızca standart hata akışına yazar. Bu yüzden ikisine birlikte bakılır.
            return surec.ExitCode == 0 && string.IsNullOrWhiteSpace(await hataCiktisi);
        }
        catch (Win32Exception)
        {
            return false; // sqllocaldb kurulu değil / PATH'te yok.
        }
        catch (OperationCanceledException) when (!iptal.IsCancellationRequested)
        {
            return false; // Komut zamanında bitmedi; süreç kendi işini bitirsin, öldürülmez.
        }
    }
}

using EmlakOfisi.Data;
using EmlakOfisi.Domain.Exceptions;

namespace EmlakOfisi.Business;

/// <summary>
/// UI katmanının veritabanını hazırlamak için kullandığı tek giriş noktası.
/// UI doğrudan Data katmanına erişmez, bu servis üzerinden geçer.
/// </summary>
public static class VeritabaniServisi
{
    /// <summary>
    /// Veritabanını son migration'a getirir, boşsa örnek verileri ekler.
    /// LocalDB başlatılamadığı için bağlanılamazsa önce "sqllocaldb start" ile
    /// örneği başlatır ve bir kez daha dener; yine olmazsa VeriErisimException fırlatır.
    /// </summary>
    public static async Task HazirlaAsync()
    {
        try
        {
            await OrnekVeriEkleyici.HazirlaAsync(EmlakDbContextFactory.Olustur);
        }
        catch (Exception ilkHata) when (LocalDbBaslatici.BaglantiHatasiMi(ilkHata) &&
                                        LocalDbOrnegi() is not null)
        {
            var ornek = LocalDbOrnegi()!;
            var baslatildi = await LocalDbBaslatici.BaslatAsync(ornek);

            try
            {
                await OrnekVeriEkleyici.HazirlaAsync(EmlakDbContextFactory.Olustur);
            }
            catch (Exception ikinciHata)
            {
                throw new VeriErisimException(
                    $"LocalDB ({ornek}) örneğine bağlanılamadı. Örnek otomatik olarak başlatılmaya " +
                    (baslatildi ? "çalışıldı ve başlatıldı" : "çalışıldı ama başlatılamadı") +
                    ", bağlantı yine de kurulamadı.\n" +
                    $"Komut isteminde \"sqllocaldb info {ornek}\" ile örneğin durumunu kontrol edin.",
                    ikinciHata);
            }
        }
    }

    private static string? LocalDbOrnegi()
    {
        try
        {
            return LocalDbBaslatici.OrnekAdi(UygulamaAyarlari.BaglantiDizesi());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
                                       or System.Text.Json.JsonException or InvalidOperationException)
        {
            return null;
        }
    }
}

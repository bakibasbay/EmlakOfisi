using EmlakOfisi.Data;

namespace EmlakOfisi.Business;

/// <summary>
/// UI katmanının veritabanını hazırlamak için kullandığı tek giriş noktası.
/// UI doğrudan Data katmanına erişmez, bu servis üzerinden geçer.
/// </summary>
public static class VeritabaniServisi
{
    public static Task HazirlaAsync()
        => OrnekVeriEkleyici.HazirlaAsync(EmlakDbContextFactory.Olustur);
}

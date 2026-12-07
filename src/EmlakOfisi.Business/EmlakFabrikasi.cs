using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Exceptions;

namespace EmlakOfisi.Business;

/// <summary>
/// Kullanıcının seçtiği tür adından doğru Emlak alt sınıfını üretir.
/// Arayüz hangi somut sınıfın oluşacağını bilmez; sadece tür adını verir
/// ve geriye soyut Emlak tipinde bir nesne alır (çok biçimlilik).
/// </summary>
public static class EmlakFabrikasi
{
    // Dictionary: tür adı -> o türü üreten fonksiyon.
    // Anahtarlar alt sınıfların EmlakTuru değerleriyle aynıdır.
    private static readonly Dictionary<string, Func<Emlak>> Ureticiler = new()
    {
        ["Daire"] = () => new Daire(),
        ["Müstakil Ev"] = () => new MustakilEv(),
        ["Arsa"] = () => new Arsa(),
        ["İşyeri"] = () => new Isyeri()
    };

    /// <summary>Formdaki tür listesinde gösterilecek adlar.</summary>
    public static IEnumerable<string> Turler => Ureticiler.Keys;

    public static Emlak Olustur(string tur)
    {
        if (string.IsNullOrWhiteSpace(tur) || !Ureticiler.TryGetValue(tur, out var uretici))
            throw new GecersizVeriException("EmlakTuru", "Geçerli bir ilan türü seçilmelidir.");

        return uretici();
    }
}

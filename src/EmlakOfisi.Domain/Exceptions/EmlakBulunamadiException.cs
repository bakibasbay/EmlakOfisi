namespace EmlakOfisi.Domain.Exceptions;

/// <summary>
/// İlan bulunamadığında fırlatılır. KayitBulunamadiException'ın özelleşmiş halidir;
/// genel "kayıt yok" yakalayan bir catch bloğu bunu da yakalar.
/// </summary>
public class EmlakBulunamadiException : KayitBulunamadiException
{
    public int EmlakId => KayitId;

    public EmlakBulunamadiException(int emlakId)
        : base("Emlak", emlakId, $"{emlakId} numaralı ilan bulunamadı.") { }
}

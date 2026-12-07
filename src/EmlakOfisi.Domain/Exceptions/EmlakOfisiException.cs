namespace EmlakOfisi.Domain.Exceptions;

/// <summary>
/// Uygulamaya özgü tüm istisnaların ortak atasıdır.
/// UI katmanı tek bir catch bloğuyla bu ailenin tamamını yakalayabilir.
/// </summary>
public abstract class EmlakOfisiException : Exception
{
    protected EmlakOfisiException(string mesaj) : base(mesaj) { }

    protected EmlakOfisiException(string mesaj, Exception icHata)
        : base(mesaj, icHata) { }
}

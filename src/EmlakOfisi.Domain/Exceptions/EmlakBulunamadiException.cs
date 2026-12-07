namespace EmlakOfisi.Domain.Exceptions;

public class EmlakBulunamadiException : EmlakOfisiException
{
    public int EmlakId { get; }

    public EmlakBulunamadiException(int emlakId)
        : base($"{emlakId} numaralı ilan bulunamadı.")
    {
        EmlakId = emlakId;
    }
}

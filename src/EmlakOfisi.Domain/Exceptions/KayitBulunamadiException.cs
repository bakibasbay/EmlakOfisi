namespace EmlakOfisi.Domain.Exceptions;

/// <summary>İstenen Id ile veritabanında kayıt bulunamadığında fırlatılır.</summary>
public class KayitBulunamadiException : EmlakOfisiException
{
    public string VarlikAdi { get; }
    public int KayitId { get; }

    public KayitBulunamadiException(string varlikAdi, int kayitId)
        : base($"{kayitId} numaralı {varlikAdi} kaydı bulunamadı.")
    {
        VarlikAdi = varlikAdi;
        KayitId = kayitId;
    }

    protected KayitBulunamadiException(string varlikAdi, int kayitId, string mesaj)
        : base(mesaj)
    {
        VarlikAdi = varlikAdi;
        KayitId = kayitId;
    }
}

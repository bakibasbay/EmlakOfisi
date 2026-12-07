namespace EmlakOfisi.Domain.Exceptions;

/// <summary>
/// Veritabanı işlemi başarısız olduğunda fırlatılır. Alttaki teknik hata
/// (ör. DbUpdateException) InnerException olarak saklanır, kullanıcıya
/// anlaşılır bir mesaj gösterilir.
/// </summary>
public class VeriErisimException : EmlakOfisiException
{
    public VeriErisimException(string mesaj, Exception icHata) : base(mesaj, icHata) { }
}

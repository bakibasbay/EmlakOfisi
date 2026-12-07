namespace EmlakOfisi.Domain.Exceptions;

/// <summary>
/// Veri geçerli olsa bile bir iş kuralı işlemi engellediğinde fırlatılır.
/// Örnek: ilanı olan bir danışmanın silinmek istenmesi.
/// </summary>
public class IsKuraliException : EmlakOfisiException
{
    public IsKuraliException(string mesaj) : base(mesaj) { }
}

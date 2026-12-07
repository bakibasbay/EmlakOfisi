namespace EmlakOfisi.Domain.Exceptions;

/// <summary>
/// Kapsülleme sırasında property setter'larında geçersiz veri
/// atanmaya çalışıldığında fırlatılır.
/// </summary>
public class GecersizVeriException : EmlakOfisiException
{
    public string? AlanAdi { get; }

    public GecersizVeriException(string mesaj) : base(mesaj) { }

    public GecersizVeriException(string alanAdi, string mesaj) : base(mesaj)
    {
        AlanAdi = alanAdi;
    }
}

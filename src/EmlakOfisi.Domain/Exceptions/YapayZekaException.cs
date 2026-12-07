using EmlakOfisi.Domain.Enums;

namespace EmlakOfisi.Domain.Exceptions;

/// <summary>
/// Yapay zeka servisine ulaşılamadığında ya da servis anlamlı bir yanıt
/// vermediğinde fırlatılır. Mesaj her zaman kullanıcıya gösterilebilecek
/// Türkçe bir açıklamadır; API anahtarı gibi gizli bilgi içermez.
/// </summary>
public class YapayZekaException : EmlakOfisiException
{
    public YapayZekaHataTuru HataTuru { get; }

    public YapayZekaException(YapayZekaHataTuru hataTuru, string mesaj) : base(mesaj)
    {
        HataTuru = hataTuru;
    }

    public YapayZekaException(YapayZekaHataTuru hataTuru, string mesaj, Exception icHata)
        : base(mesaj, icHata)
    {
        HataTuru = hataTuru;
    }
}

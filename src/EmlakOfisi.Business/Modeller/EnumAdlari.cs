using EmlakOfisi.Domain.Enums;

namespace EmlakOfisi.Business.Modeller;

/// <summary>
/// Enum değerlerinin Türkçe adları. Hem formlardaki açılır listeler hem de
/// yapay zekaya gönderilen ilan bilgileri aynı adları kullanır.
/// </summary>
public static class EnumAdlari
{
    public static readonly IReadOnlyDictionary<IsitmaTipi, string> Isitma = new Dictionary<IsitmaTipi, string>
    {
        [IsitmaTipi.Yok] = "Yok",
        [IsitmaTipi.Soba] = "Soba",
        [IsitmaTipi.Kombi] = "Kombi",
        [IsitmaTipi.MerkeziSistem] = "Merkezi sistem",
        [IsitmaTipi.KlimaVrv] = "Klima / VRV",
        [IsitmaTipi.YerdenIsitma] = "Yerden ısıtma"
    };

    public static readonly IReadOnlyDictionary<ImarDurumu, string> Imar = new Dictionary<ImarDurumu, string>
    {
        [ImarDurumu.Belirsiz] = "Belirsiz",
        [ImarDurumu.Konut] = "Konut",
        [ImarDurumu.Ticari] = "Ticari",
        [ImarDurumu.Sanayi] = "Sanayi",
        [ImarDurumu.Tarla] = "Tarla",
        [ImarDurumu.Bahce] = "Bahçe"
    };
}

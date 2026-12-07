using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using EmlakOfisi.Business.Modeller;
using EmlakOfisi.Domain.Enums;

namespace EmlakOfisi.UI;

/// <summary>
/// Enum değerlerinin ekranda görünen Türkçe karşılıkları.
/// Açılır listeler (ImageComboBoxEdit) bu sözlüklerden doldurulur;
/// editörün değeri her zaman enum'un kendisidir.
/// </summary>
public static class EnumMetinleri
{
    public static readonly Dictionary<IsitmaTipi, string> Isitma = new()
    {
        [IsitmaTipi.Yok] = "Yok",
        [IsitmaTipi.Soba] = "Soba",
        [IsitmaTipi.Kombi] = "Kombi",
        [IsitmaTipi.MerkeziSistem] = "Merkezi sistem",
        [IsitmaTipi.KlimaVrv] = "Klima / VRV",
        [IsitmaTipi.YerdenIsitma] = "Yerden ısıtma"
    };

    public static readonly Dictionary<ImarDurumu, string> Imar = new()
    {
        [ImarDurumu.Belirsiz] = "Belirsiz",
        [ImarDurumu.Konut] = "Konut",
        [ImarDurumu.Ticari] = "Ticari",
        [ImarDurumu.Sanayi] = "Sanayi",
        [ImarDurumu.Tarla] = "Tarla",
        [ImarDurumu.Bahce] = "Bahçe"
    };

    public static Dictionary<EmlakDurumu, string> Durum { get; } =
        Enum.GetValues<EmlakDurumu>().ToDictionary(d => d, EmlakListeOgesi.DurumMetni);

    /// <summary>Verilen sözlükteki her değeri açılır listeye bir öğe olarak ekler.</summary>
    public static void Doldur<TEnum>(RepositoryItemImageComboBox ozellikler, Dictionary<TEnum, string> metinler)
        where TEnum : struct, Enum
    {
        ozellikler.Items.Clear();
        foreach (var (deger, metin) in metinler)
            ozellikler.Items.Add(new ImageComboBoxItem(metin, deger));
    }
}

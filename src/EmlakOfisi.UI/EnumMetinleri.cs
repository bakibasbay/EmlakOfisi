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
    // Adlar Business katmanındaki tek kaynaktan gelir (yapay zeka da aynılarını kullanır).
    public static IReadOnlyDictionary<IsitmaTipi, string> Isitma => EnumAdlari.Isitma;

    public static IReadOnlyDictionary<ImarDurumu, string> Imar => EnumAdlari.Imar;

    public static IReadOnlyDictionary<EmlakDurumu, string> Durum { get; } =
        Enum.GetValues<EmlakDurumu>().ToDictionary(d => d, EmlakListeOgesi.DurumMetni);

    public static IReadOnlyDictionary<GorusmeSonucu, string> Sonuc { get; } =
        Enum.GetValues<GorusmeSonucu>().ToDictionary(s => s, GorusmeListeOgesi.SonucMetni);

    /// <summary>Verilen sözlükteki her değeri açılır listeye bir öğe olarak ekler.</summary>
    public static void Doldur<TEnum>(RepositoryItemImageComboBox ozellikler, IReadOnlyDictionary<TEnum, string> metinler)
        where TEnum : struct, Enum
    {
        ozellikler.Items.Clear();
        foreach (var (deger, metin) in metinler)
            ozellikler.Items.Add(new ImageComboBoxItem(metin, deger));
    }
}

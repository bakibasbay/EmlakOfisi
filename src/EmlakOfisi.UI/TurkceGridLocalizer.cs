using DevExpress.XtraGrid.Localization;

namespace EmlakOfisi.UI;

/// <summary>
/// GridControl'ün kendi metinlerini (arama paneli düğmeleri gibi) Türkçeleştirir.
/// Program açılırken GridLocalizer.Active olarak atanır; çevrilmeyen
/// metinler için DevExpress'in varsayılan İngilizce metni kullanılır.
/// </summary>
public class TurkceGridLocalizer : GridLocalizer
{
    private static readonly Dictionary<GridStringId, string> Metinler = new()
    {
        [GridStringId.FindControlFindButton] = "Bul",
        [GridStringId.FindControlClearButton] = "Temizle",
        [GridStringId.FindControlNextButton] = "Sonraki",
        [GridStringId.FindControlPrevButton] = "Önceki"
    };

    public override string GetLocalizedString(GridStringId id)
        => Metinler.TryGetValue(id, out var metin) ? metin : base.GetLocalizedString(id);
}

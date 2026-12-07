using DevExpress.Utils.Filtering.Internal;

namespace EmlakOfisi.UI.Yerellestirme;

/// <summary>
/// Filtre penceresindeki değer listesinin ortak metinleri:
/// "(Tümü)", "(Boş olanlar)", "Tümünü Seç" gibi öğeler ve aralık etiketleri.
/// </summary>
public class TurkceFiltrelemeLocalizer : FilteringLocalizer
{
    private static readonly Dictionary<FilteringLocalizerStringId, string> Metinler = new()
    {
        [FilteringLocalizerStringId.FromName] = "Başlangıç",
        [FilteringLocalizerStringId.ToName] = "Bitiş",
        [FilteringLocalizerStringId.TrueName] = "Evet",
        [FilteringLocalizerStringId.FalseName] = "Hayır",
        [FilteringLocalizerStringId.DefaultName] = "Varsayılan",
        [FilteringLocalizerStringId.SelectAllName] = "(Tümü)",
        [FilteringLocalizerStringId.NullName] = "(Boş)",
        [FilteringLocalizerStringId.EmptyName] = "(Boş)",
        [FilteringLocalizerStringId.BlanksName] = "(Boş olanlar)",
        [FilteringLocalizerStringId.NonBlanksName] = "(Boş olmayanlar)",
        [FilteringLocalizerStringId.MenuSelectAllName] = "Tümünü Seç",
        [FilteringLocalizerStringId.MenuClearSelectionName] = "Seçimi Temizle",
        [FilteringLocalizerStringId.MenuInvertSelectionName] = "Seçimi Tersine Çevir",
        [FilteringLocalizerStringId.MenuResetFilter] = "Filtreyi Sıfırla",
        [FilteringLocalizerStringId.MenuResetAllFilters] = "Tüm Filtreleri Sıfırla"
    };

    public override string GetLocalizedString(FilteringLocalizerStringId id)
        => Metinler.TryGetValue(id, out var metin) ? metin : base.GetLocalizedString(id);
}

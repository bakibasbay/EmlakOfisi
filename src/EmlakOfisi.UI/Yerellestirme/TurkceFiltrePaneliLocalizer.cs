using DevExpress.XtraEditors;

namespace EmlakOfisi.UI.Yerellestirme;

/// <summary>Grid'in altındaki filtre panelinde, uygulanan filtre metnini oluşturan bağlaçlar.</summary>
public class TurkceFiltrePaneliLocalizer : FilterPanelLocalizer
{
    private static readonly Dictionary<FilterPanelLocalizerStringId, string> Metinler = new()
    {
        [FilterPanelLocalizerStringId.FromSeparator] = "başlangıç",
        [FilterPanelLocalizerStringId.ToSeparator] = "bitiş",
        [FilterPanelLocalizerStringId.AndSeparator] = "ve",
        [FilterPanelLocalizerStringId.EmptyFilterText] = "Filtre uygulanmadı"
    };

    public override string GetLocalizedString(FilterPanelLocalizerStringId id)
        => Metinler.TryGetValue(id, out var metin) ? metin : base.GetLocalizedString(id);
}

using DevExpress.Utils.DragDrop.Internal;

namespace EmlakOfisi.UI.Yerellestirme;

/// <summary>Birden fazla satır sürüklenirken görünen "{0} öğe seçildi" metni.</summary>
public class TurkceSurukleBirakLocalizer : DragDropLocalizer
{
    public override string GetLocalizedString(DragDropLocalizerStringId id)
        => id == DragDropLocalizerStringId.ItemsSelected ? "{0} öğe seçildi" : base.GetLocalizedString(id);
}

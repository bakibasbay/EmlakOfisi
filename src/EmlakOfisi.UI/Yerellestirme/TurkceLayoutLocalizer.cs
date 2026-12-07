using DevExpress.XtraLayout.Localization;

namespace EmlakOfisi.UI.Yerellestirme;

/// <summary>
/// LayoutControl metinleri: formlarda boş bir alana sağ tıklayınca açılan
/// "Düzeni Özelleştir" menüsü ve özelleştirme penceresi.
/// </summary>
public class TurkceLayoutLocalizer : LayoutLocalizer
{
    private static readonly Dictionary<LayoutStringId, string> Metinler = new()
    {
        [LayoutStringId.DefaultItemText] = "Öğe",
        [LayoutStringId.DefaultEmptyText] = "yok",
        [LayoutStringId.CustomizationFormTitle] = "Özelleştirme",
        [LayoutStringId.HiddenItemsPageTitle] = "Gizli Öğeler",
        [LayoutStringId.HiddenItemsNodeText] = "Gizli Öğeler",
        [LayoutStringId.TreeViewPageTitle] = "Düzen Ağacı",
        [LayoutStringId.TreeViewRootNodeName] = "Kök",
        [LayoutStringId.RenameSelected] = "Yeniden Adlandır",
        [LayoutStringId.RenameMenuText] = "Yeniden Adlandır",
        [LayoutStringId.HideItemMenutext] = "Öğeyi Gizle",
        [LayoutStringId.LockItemSizeMenuText] = "Öğe Boyutunu Kilitle",
        [LayoutStringId.UnLockItemSizeMenuText] = "Öğe Boyutunun Kilidini Aç",
        [LayoutStringId.GroupItemsMenuText] = "Grupla",
        [LayoutStringId.UnGroupItemsMenuText] = "Grubu Dağıt",
        [LayoutStringId.CreateTabbedGroupMenuText] = "Sekmeli Grup Oluştur",
        [LayoutStringId.AddTabMenuText] = "Sekme Ekle",
        [LayoutStringId.UnGroupTabbedGroupMenuText] = "Sekmeli Grubu Dağıt",
        [LayoutStringId.ShowCustomizationFormMenuText] = "Düzeni Özelleştir",
        [LayoutStringId.HideCustomizationFormMenuText] = "Özelleştirme Penceresini Gizle",
        [LayoutStringId.EmptySpaceItemDefaultText] = "Boşluk",
        [LayoutStringId.SplitterItemDefaultText] = "Ayırıcı",
        [LayoutStringId.SimpleLabelItemDefaultText] = "Etiket",
        [LayoutStringId.SimpleSeparatorItemDefaultText] = "Ayraç",
        [LayoutStringId.ControlGroupDefaultText] = "Grup",
        [LayoutStringId.EmptyRootGroupText] = "Kontrolleri buraya bırakın",
        [LayoutStringId.EmptyTabbedGroupText] = "Grupları sekmeli grup alanına sürükleyin",
        [LayoutStringId.ResetLayoutMenuText] = "Düzeni Sıfırla",
        [LayoutStringId.CreateTemplate] = "Şablon Oluştur",
        [LayoutStringId.TextPositionMenuText] = "Etiket Konumu",
        [LayoutStringId.TextPositionLeftMenuText] = "Sol",
        [LayoutStringId.TextPositionRightMenuText] = "Sağ",
        [LayoutStringId.TextPositionTopMenuText] = "Üst",
        [LayoutStringId.TextPositionBottomMenuText] = "Alt",
        [LayoutStringId.ShowTextMenuItem] = "Etiketi Göster",
        [LayoutStringId.HideTextMenuItem] = "Etiketi Gizle",
        [LayoutStringId.ShowSpaceMenuItem] = "Etiket Alanını Göster",
        [LayoutStringId.HideSpaceMenuItem] = "Etiket Alanını Daralt",
        [LayoutStringId.LockSizeMenuItem] = "Boyutu Kilitle",
        [LayoutStringId.LockWidthMenuItem] = "Genişliği Kilitle",
        [LayoutStringId.LockHeightMenuItem] = "Yüksekliği Kilitle",
        [LayoutStringId.LockMenuGroup] = "Boyut Sınırları",
        [LayoutStringId.ResetConstraintsToDefaultsMenuItem] = "Varsayılana Döndür",
        [LayoutStringId.FreeSizingMenuItem] = "Serbest Boyutlandırma",
        [LayoutStringId.CreateEmptySpaceItem] = "Boşluk Ekle",
        [LayoutStringId.UndoHintCaption] = "Geri Al (Ctrl+Z)",
        [LayoutStringId.RedoHintCaption] = "Yinele (Ctrl+Y)",
        [LayoutStringId.LoadHintCaption] = "Yükle (Ctrl+O)",
        [LayoutStringId.SaveHintCaption] = "Kaydet (Ctrl+S)",
        [LayoutStringId.UndoButtonHintText] = "Son işlemi geri al",
        [LayoutStringId.RedoButtonHintText] = "Son işlemi yinele",
        [LayoutStringId.SaveButtonHintText] = "Düzeni XML dosyasına kaydet",
        [LayoutStringId.LoadButtonHintText] = "Düzeni XML dosyasından yükle",
        [LayoutStringId.LayoutResetConfirmationText] =
            "Düzende yaptığınız özelleştirmeler sıfırlanacak. Devam etmek istiyor musunuz?",
        [LayoutStringId.LayoutResetConfirmationDialogCaption] = "Düzeni sıfırlama onayı",
        [LayoutStringId.BestFitMenuText] = "En Uygun Boyut",
        [LayoutStringId.ConvertToTableLayoutText] = "Tablo Düzenine Dönüştür",
        [LayoutStringId.ConvertToRegularLayoutText] = "Normal Düzene Dönüştür",
        [LayoutStringId.ConvertToText] = "Dönüştür",
        [LayoutStringId.FlowLayoutText] = "Akış Düzeni",
        [LayoutStringId.RegularLayoutText] = "Normal Düzen",
        [LayoutStringId.TableLayoutText] = "Tablo Düzeni",
        [LayoutStringId.DeleteTemplateText] = "Sil",
        [LayoutStringId.EditRows] = "Satırları Düzenle",
        [LayoutStringId.EditColumns] = "Sütunları Düzenle",
        [LayoutStringId.AddItem] = "Öğe Ekle",
        [LayoutStringId.GroupStyleMenuText] = "Grup Stili",
        [LayoutStringId.GroupStyleInherited] = "Devralınan",
        [LayoutStringId.GroupStyleCard] = "Kart",
        [LayoutStringId.GroupStyleLight] = "Sade",
        [LayoutStringId.GroupStyleTitle] = "Başlık"
    };

    public override string GetLocalizedString(LayoutStringId id)
        => Metinler.TryGetValue(id, out var metin) ? metin : base.GetLocalizedString(id);
}

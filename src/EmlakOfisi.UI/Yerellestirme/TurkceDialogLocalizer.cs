using DevExpress.Dialogs.Core.Localization;

namespace EmlakOfisi.UI.Yerellestirme;

/// <summary>
/// XtraSaveFileDialog / XtraOpenFileDialog metinleri ("Excel'e Aktar" bu pencereyi açar):
/// düğmeler, görünüm modları, sütun başlıkları, sağ tık menüsü ve uyarılar.
/// </summary>
public class TurkceDialogLocalizer : DialogsLocalizer
{
    private static readonly Dictionary<DialogsStringId, string> Metinler = new()
    {
        [DialogsStringId.DragDrop_MoveTooltip] = "Şuraya taşı:",
        [DialogsStringId.DragDrop_LinkTooltip] = "Şurada kısayol oluştur:",
        [DialogsStringId.DragDrop_CopyTooltip] = "Şuraya kopyala:",
        [DialogsStringId.PathError_Caption] = "Dosya Gezgini",
        [DialogsStringId.PathError_MessageFormatString] = "'{0}' bulunamadı. Yazımı kontrol edip tekrar deneyin.",
        [DialogsStringId.PathNotExistsMessage] = "Yol bulunamadı.\nYolu kontrol edip tekrar deneyin.",
        [DialogsStringId.FileNotFoundMessage] = "Dosya bulunamadı.\nDosya adını kontrol edip tekrar deneyin.",
        [DialogsStringId.InvalidFileNameMessage] = "Dosya adı geçerli değil.",
        [DialogsStringId.CancelButtonText] = "İptal",
        [DialogsStringId.OkButtonText] = "Tamam",
        [DialogsStringId.MakeNewFolderButtonText] = "Yeni Klasör Oluştur",
        [DialogsStringId.OpenFileDialogOkButtonText] = "Aç",
        [DialogsStringId.SaveFileDialogOkButtonText] = "Kaydet",
        [DialogsStringId.OpenFileDialogDefaultTitle] = "Aç",
        [DialogsStringId.SaveFileDialogDefaultTitle] = "Farklı Kaydet",
        [DialogsStringId.FolderBrowserDialogDefaultTitle] = "Klasöre Gözat",
        [DialogsStringId.NewStyleFolderBrowserFileNameLabelText] = "Klasör:",
        [DialogsStringId.OverwritePromptMessage] = "{0} zaten var.\nDeğiştirmek istiyor musunuz?",
        [DialogsStringId.CreatePromptMessage] = "{0} yok.\nOluşturulsun mu?",
        [DialogsStringId.InvalidFolderNameMessage] = "Klasör adı geçerli değil.",
        [DialogsStringId.WideFolderBrowserInvalidFolderLocation] =
            "Bu konum bu programla açılamaz.\nLütfen başka bir konum deneyin.",
        [DialogsStringId.SaveFileDialogFolderWritePermissionMessage] =
            "{0}\nBu konuma kaydetme izniniz yok.\nİzin almak için yöneticinize başvurun.\n\n" +
            "Bunun yerine {1} klasörüne kaydetmek ister misiniz?",
        [DialogsStringId.PromptMessagesCaption] = "Farklı Kaydetmeyi Onayla",
        [DialogsStringId.FileIsReadOnlyMessage] = "Bu dosya salt okunur.\nFarklı bir dosya adıyla tekrar deneyin.",
        [DialogsStringId.MessageBoxCaption] = "Hata!",
        [DialogsStringId.DragDropConfirmationDialog_Move] = "\"{0}\" öğesini \"{1}\" konumuna taşımak istediğinize emin misiniz?",
        [DialogsStringId.DragDropConfirmationDialog_CreateLink] =
            "\"{0}\" için \"{1}\" klasörüne kısayol eklemek istediğinize emin misiniz?",
        [DialogsStringId.DragDropConfirmationDialog_Copy] = "\"{0}\" öğesini \"{1}\" konumuna kopyalamak istediğinize emin misiniz?",

        // Görünüm modları ve sütunlar
        [DialogsStringId.ExtraLargeViewMode] = "Çok büyük simgeler",
        [DialogsStringId.LargeViewMode] = "Büyük simgeler",
        [DialogsStringId.MediumViewMode] = "Orta boyutlu simgeler",
        [DialogsStringId.SmallViewMode] = "Küçük simgeler",
        [DialogsStringId.ListViewMode] = "Liste",
        [DialogsStringId.DetailsViewMode] = "Ayrıntılar",
        [DialogsStringId.TilesViewMode] = "Döşemeler",
        [DialogsStringId.ContentViewMode] = "İçerik",
        [DialogsStringId.FileNameLabelText] = "Dosya adı:",
        [DialogsStringId.NewFolderButtonText] = "Yeni Klasör",
        [DialogsStringId.NewFolderText] = "Yeni Klasör",
        [DialogsStringId.DetailsView_NameColumnCaption] = "Ad",
        [DialogsStringId.DetailsView_DateModifiedColumnCaption] = "Değiştirilme tarihi",
        [DialogsStringId.DetailsView_TypeColumnCaption] = "Tür",
        [DialogsStringId.DetailsView_SizeColumnCaption] = "Boyut",

        // Sağ tık menüsü
        [DialogsStringId.ContextMenuSelectCommandText] = "&Seç",
        [DialogsStringId.ContextMenuExpandCommandText] = "&Genişlet",
        [DialogsStringId.ContextMenuCollapseCommandText] = "&Daralt",
        [DialogsStringId.ContextMenuOpenCommandText] = "&Aç",
        [DialogsStringId.ContextMenuOpenAsCommandText] = "&Birlikte aç",
        [DialogsStringId.ContextMenuOpenContainingCommandText] = "Dosya &konumunu aç",
        [DialogsStringId.ContextMenuCutCommandText] = "&Kes",
        [DialogsStringId.ContextMenuCopyCommandText] = "K&opyala",
        [DialogsStringId.ContextMenuPasteCommandText] = "&Yapıştır",
        [DialogsStringId.ContextMenuRenameCommandText] = "&Yeniden adlandır",
        [DialogsStringId.ContextMenuDeleteCommandText] = "&Sil",
        [DialogsStringId.ContextMenuEditCommandText] = "&Düzenle",
        [DialogsStringId.ContextMenuPrintCommandText] = "&Yazdır",
        [DialogsStringId.ContextMenuFormatCommandText] = "&Biçimlendir...",
        [DialogsStringId.ContextMenuEjectCommandText] = "&Çıkar",
        [DialogsStringId.ContextMenuLinkCommandText] = "&Kısayol oluştur",
        [DialogsStringId.ContextMenuExtractCommandText] = "&Tümünü ayıkla...",
        [DialogsStringId.ContextMenuPreviousVersionsCommandText] = "Önceki &sürümleri geri yükle",
        [DialogsStringId.ContextMenuWindowsShareCommandText] = "&Erişim ver",
        [DialogsStringId.ContextMenuUpdateEncryptionSettingsWorkCommandText] = "Dosya sahipliği",
        [DialogsStringId.ContextMenuPinToHomeCommandText] = "Hızlı erişime sabitle",
        [DialogsStringId.ContextMenuManageCommandText] = "&Yönet",
        [DialogsStringId.ContextMenuConnectNetworkDriveCommandText] = "&Ağ sürücüsüne bağlan...",
        [DialogsStringId.ContextMenuDisconnectNetworkDriveCommandText] = "Ağ sürücüsü &bağlantısını kes...",
        [DialogsStringId.ContextMenuPersonalizeCommandText] = "&Kişiselleştir",
        [DialogsStringId.ContextMenuDisplaySettingsCommandText] = "&Ekran ayarları",
        [DialogsStringId.ContextMenuPropertiesCommandText] = "Ö&zellikler",
        [DialogsStringId.ContextMenuAddNetworkPlaceCommandText] = "Ağ &konumu ekle",
        [DialogsStringId.ItemsEnumerationViewText] = "Hazırlanıyor...",
        [DialogsStringId.EmptyViewText] = "Bu klasör boş.",
        [DialogsStringId.FileNotSelectedText] = "Önizlemek için bir dosya seçin.",
        [DialogsStringId.NoPreviewAvailableText] = "Önizleme yok.",
        [DialogsStringId.UserCustomWildcard] = "Özel"
    };

    public override string GetLocalizedString(DialogsStringId id)
        => Metinler.TryGetValue(id, out var metin) ? metin : base.GetLocalizedString(id);
}

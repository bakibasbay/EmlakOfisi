using DevExpress.XtraGrid.Localization;

namespace EmlakOfisi.UI.Yerellestirme;

/// <summary>
/// GridControl'ün kendi metinleri: sütun başlığı sağ tık menüsü, grup paneli,
/// arama paneli, eski tip özel filtre penceresi, filtre düzenleyici, sütun seçici.
/// Uygulamada kullanılmayan görünümlerin (LayoutView, CardView) ve yazdırma
/// tasarımcısının metinleri çevrilmez; onlar için DevExpress'in İngilizce metni kalır.
/// </summary>
public class TurkceGridLocalizer : GridLocalizer
{
    private static readonly Dictionary<GridStringId, string> Metinler = new()
    {
        [GridStringId.FileIsNotFoundError] = "{0} dosyası bulunamadı",
        [GridStringId.ColumnViewExceptionMessage] = "Değeri düzeltmek ister misiniz?",
        [GridStringId.CustomizationCaption] = "Özelleştirme",
        [GridStringId.CustomizationColumns] = "Sütunlar",
        [GridStringId.CustomizationBands] = "Bantlar",
        [GridStringId.FilterPanelCustomizeButton] = "Filtreyi Düzenle",
        [GridStringId.PopupFilterAll] = "(Tümü)",
        [GridStringId.PopupFilterCustom] = "(Özel)",
        [GridStringId.PopupFilterBlanks] = "(Boş olanlar)",
        [GridStringId.PopupFilterNonBlanks] = "(Boş olmayanlar)",
        [GridStringId.CustomFilterDialogFormCaption] = "Özel Otomatik Filtre",
        [GridStringId.CustomFilterDialogCaption] = "Şu satırları göster:",
        [GridStringId.CustomFilterDialogRadioAnd] = "&Ve",
        [GridStringId.CustomFilterDialogRadioOr] = "&Veya",
        [GridStringId.CustomFilterDialogOkButton] = "&Tamam",
        [GridStringId.CustomFilterDialogClearFilter] = "Filtreyi &Temizle",
        [GridStringId.CustomFilterDialog2FieldCheck] = "Alan",
        [GridStringId.CustomFilterDialogCancelButton] = "&İptal",
        [GridStringId.CustomFilterDialogEmptyValue] = "(Bir değer girin)",
        [GridStringId.CustomFilterDialogEmptyOperator] = "(Bir işleç seçin)",
        [GridStringId.CustomFilterDialogHint] =
            "Tek bir karakter yerine _ kullanın#Herhangi bir karakter dizisi yerine % kullanın",
        [GridStringId.WindowErrorCaption] = "Hata",
        [GridStringId.WindowWarningCaption] = "Uyarı",

        // Alt bilgi (footer) özetleri
        [GridStringId.MenuFooterSum] = "Toplam",
        [GridStringId.MenuFooterMin] = "En küçük",
        [GridStringId.MenuFooterMax] = "En büyük",
        [GridStringId.MenuFooterCount] = "Sayı",
        [GridStringId.MenuFooterAverage] = "Ortalama",
        [GridStringId.MenuFooterNone] = "Yok",
        [GridStringId.MenuFooterSumFormat] = "TOPLAM={0:0.##}",
        [GridStringId.MenuFooterMinFormat] = "EN KÜÇÜK={0}",
        [GridStringId.MenuFooterMaxFormat] = "EN BÜYÜK={0}",
        [GridStringId.MenuFooterAverageFormat] = "ORT={0:0.##}",
        [GridStringId.MenuFooterCustomFormat] = "Özel={0}",
        [GridStringId.MenuFooterCountGroupFormat] = "Sayı={0}",
        [GridStringId.MenuFooterAddSummaryItem] = "Yeni Özet Ekle",
        [GridStringId.MenuFooterClearSummaryItems] = "Özetleri Temizle",
        [GridStringId.MenuFooterShow] = "Alt Bilgiyi Göster",
        [GridStringId.MenuFooterHide] = "Alt Bilgiyi Gizle",
        [GridStringId.MenuFooterMode] = "Mod",
        [GridStringId.MenuFooterAllRows] = "Tüm Satırlar",
        [GridStringId.MenuFooterSelection] = "Seçim",
        [GridStringId.MenuFooterMixed] = "Karma",

        // Sütun başlığı sağ tık menüsü
        [GridStringId.MenuColumnSortAscending] = "Artan Sırala",
        [GridStringId.MenuColumnSortDescending] = "Azalan Sırala",
        [GridStringId.MenuColumnClearSorting] = "Sıralamayı Kaldır",
        [GridStringId.MenuColumnClearAllSorting] = "Tüm Sıralamaları Kaldır",
        [GridStringId.MenuColumnShowColumn] = "Bu Sütunu Göster",
        [GridStringId.MenuColumnRemoveColumn] = "Bu Sütunu Gizle",
        [GridStringId.MenuColumnGroup] = "Bu Sütuna Göre Grupla",
        [GridStringId.MenuColumnUnGroup] = "Gruplamayı Kaldır",
        [GridStringId.MenuColumnColumnCustomization] = "Sütun Seçici",
        [GridStringId.MenuColumnBandCustomization] = "Sütun/Bant Seçici",
        [GridStringId.MenuColumnBestFit] = "En Uygun Genişlik",
        [GridStringId.MenuColumnBestFitAllColumns] = "En Uygun Genişlik (tüm sütunlar)",
        [GridStringId.MenuColumnFilter] = "Filtrelenebilir",
        [GridStringId.MenuColumnShowAutoFilter] = "Sütun Filtresini Göster",
        [GridStringId.MenuColumnClearFilter] = "Filtreyi Temizle",
        [GridStringId.MenuColumnFilterEditor] = "Filtre Düzenleyici...",
        [GridStringId.MenuColumnAutoFilterRowHide] = "Otomatik Filtre Satırını Gizle",
        [GridStringId.MenuColumnAutoFilterRowShow] = "Otomatik Filtre Satırını Göster",
        [GridStringId.MenuColumnFindFilterHide] = "Arama Panelini Gizle",
        [GridStringId.MenuColumnFindFilterShow] = "Arama Panelini Göster",
        [GridStringId.MenuColumnGroupBox] = "Gruplama Paneli",
        [GridStringId.MenuColumnResetGroupSummarySort] = "Özete Göre Sıralamayı Kaldır",
        [GridStringId.MenuColumnGroupSummarySortFormat] = "'{0}' {1} - {2}",
        [GridStringId.MenuColumnSumSummaryTypeDescription] = "Toplam",
        [GridStringId.MenuColumnMinSummaryTypeDescription] = "En küçük",
        [GridStringId.MenuColumnMaxSummaryTypeDescription] = "En büyük",
        [GridStringId.MenuColumnCountSummaryTypeDescription] = "Sayı",
        [GridStringId.MenuColumnAverageSummaryTypeDescription] = "Ortalama",
        [GridStringId.MenuColumnCustomSummaryTypeDescription] = "Özel",
        [GridStringId.MenuColumnSortGroupBySummaryMenu] = "Özete Göre Sırala",
        [GridStringId.MenuColumnGroupIntervalMenu] = "Gruplama Aralığı",
        [GridStringId.MenuColumnGroupIntervalNone] = "Yok",
        [GridStringId.MenuColumnGroupIntervalDay] = "Gün",
        [GridStringId.MenuColumnGroupIntervalMonth] = "Ay",
        [GridStringId.MenuColumnGroupIntervalYear] = "Yıl",
        [GridStringId.MenuColumnGroupIntervalSmart] = "Akıllı",
        [GridStringId.MenuColumnGroupSummaryEditor] = "Grup Özeti Düzenleyici...",
        [GridStringId.MenuColumnExpressionEditor] = "İfade Düzenleyici...",
        [GridStringId.MenuColumnConditionalFormatting] = "Koşullu Biçimlendirme",
        [GridStringId.MenuColumnConditionalFiltering] = "Koşullu Biçim Filtreleri",
        [GridStringId.MenuColumnFilterMode] = "Filtre Modu",
        [GridStringId.MenuColumnFilterModeValue] = "Değer",
        [GridStringId.MenuColumnFilterModeDisplayText] = "Görünen Metin",
        [GridStringId.MenuShowSplitItem] = "Böl",
        [GridStringId.MenuHideSplitItem] = "Bölmeyi Kaldır",

        // Grup satırı ve grup paneli menüsü
        [GridStringId.MenuGroupRowExpand] = "Genişlet",
        [GridStringId.MenuGroupRowCollapse] = "Daralt",
        [GridStringId.MenuGroupPanelFullExpand] = "Tümünü Genişlet",
        [GridStringId.MenuGroupPanelFullCollapse] = "Tümünü Daralt",
        [GridStringId.MenuGroupPanelClearGrouping] = "Gruplamayı Temizle",
        [GridStringId.MenuGroupPanelShow] = "Gruplama Panelini Göster",
        [GridStringId.MenuGroupPanelHide] = "Gruplama Panelini Gizle",
        [GridStringId.GridGroupPanelText] = "Gruplamak için bir sütun başlığını buraya sürükleyin",
        [GridStringId.GridNewRowText] = "Yeni satır eklemek için buraya tıklayın",
        [GridStringId.GridOutlookIntervals] =
            "Daha eski;Geçen ay;Bu ayın başında;Üç hafta önce;İki hafta önce;Geçen hafta;;;;;;;;" +
            "Dün;Bugün;Yarın;;;;;;;;Gelecek hafta;İki hafta sonra;Üç hafta sonra;Bu ayın sonunda;" +
            "Gelecek ay;Gelecek aydan sonra;",

        // Filtre düzenleyici penceresi
        [GridStringId.FilterBuilderOkButton] = "&Tamam",
        [GridStringId.FilterBuilderCancelButton] = "&İptal",
        [GridStringId.FilterBuilderApplyButton] = "&Uygula",
        [GridStringId.FilterBuilderCaption] = "Filtre Düzenleyici",

        // Sütun seçici
        [GridStringId.CustomizationFormColumnHint] = "Düzeni özelleştirmek için sütunları buraya sürükleyin",
        [GridStringId.CustomizationFormBandHint] = "Düzeni özelleştirmek için bantları buraya sürükleyin",
        [GridStringId.SearchForBand] = "Bant ara...",
        [GridStringId.NoSearchResults] = "Sonuç bulunamadı.",
        [GridStringId.LayoutModifiedWarning] = "Düzen değiştirildi.\nDeğişiklikler kaydedilsin mi?",

        // Grup özeti düzenleyici
        [GridStringId.GroupSummaryEditorFormCaption] = "Grup Özeti Düzenleyici",
        [GridStringId.GroupSummaryEditorFormOkButton] = "Tamam",
        [GridStringId.GroupSummaryEditorFormCancelButton] = "İptal",
        [GridStringId.GroupSummaryEditorFormItemsTabCaption] = "Öğeler",
        [GridStringId.GroupSummaryEditorFormOrderTabCaption] = "Sıra",
        [GridStringId.GroupSummaryEditorSummaryMin] = "En küçük",
        [GridStringId.GroupSummaryEditorSummaryMax] = "En büyük",
        [GridStringId.GroupSummaryEditorSummaryAverage] = "Ortalama",
        [GridStringId.GroupSummaryEditorSummarySum] = "Toplam",
        [GridStringId.GroupSummaryEditorSummaryCount] = "Sayı",

        // Arama paneli
        [GridStringId.FindControlFindButton] = "Bul",
        [GridStringId.FindControlClearButton] = "Temizle",
        [GridStringId.FindControlNextButton] = "Sonraki",
        [GridStringId.FindControlPrevButton] = "Önceki",
        [GridStringId.FindNullPrompt] = "Aramak için metin girin...",
        [GridStringId.SearchLookUpMissingRows] =
            "Tüm satırları görmek için ENTER'a basın veya Bul'a tıklayın.\n" +
            "Satır aramak için bir metin yazıp ENTER'a basın veya Bul'a tıklayın.",
        [GridStringId.SearchLookUpAddNewButton] = "Yeni Ekle",

        // Satır içi düzenleme formu
        [GridStringId.EditFormUpdateButton] = "Güncelle",
        [GridStringId.EditFormCancelButton] = "İptal",
        [GridStringId.EditFormCancelMessage] = "Düzenlemeden vazgeçmek istiyor musunuz?",
        [GridStringId.EditFormSaveMessage] = "Veriler değiştirildi. Değişiklikler kaydedilsin mi?",
        [GridStringId.CheckboxSelectorColumnCaption] = "Seçim",
        [GridStringId.ServerRequestError] = "İstek işlenirken hata oluştu ({0}...)"
    };

    public override string GetLocalizedString(GridStringId id)
        => Metinler.TryGetValue(id, out var metin) ? metin : base.GetLocalizedString(id);
}

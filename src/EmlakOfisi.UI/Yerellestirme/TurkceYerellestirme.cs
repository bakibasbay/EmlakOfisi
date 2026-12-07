using DevExpress.Dialogs.Core.Localization;
using DevExpress.Utils.DragDrop.Internal;
using DevExpress.Utils.Filtering.Internal;
using DevExpress.XtraBars.Localization;
using DevExpress.XtraCharts.Localization;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraLayout.Localization;

namespace EmlakOfisi.UI.Yerellestirme;

/// <summary>
/// DevExpress bileşenlerinin yerleşik İngilizce metinlerini Türkçeleştirir.
/// Her DevExpress kütüphanesinin kendi Localizer sınıfı vardır; bunlardan türeyen
/// Türkçe sınıflar (TurkceGridLocalizer vb.) burada "Active" olarak atanır.
/// Formlar açılmadan önce, program başında bir kez çağrılmalıdır.
/// </summary>
public static class TurkceYerellestirme
{
    public static void Uygula()
    {
        GridLocalizer.Active = new TurkceGridLocalizer();                      // grid menüleri, arama paneli
        FilterUIElementLocalizer.Active = new TurkceFiltrePenceresiLocalizer(); // Excel tarzı filtre penceresi
        FilteringLocalizer.Active = new TurkceFiltrelemeLocalizer();            // filtre değer listesi
        FilterPanelLocalizer.Active = new TurkceFiltrePaneliLocalizer();        // filtre paneli metni
        Localizer.Active = new TurkceEditorLocalizer();                         // editörler, XtraMessageBox
        LayoutLocalizer.Active = new TurkceLayoutLocalizer();                   // form düzeni sağ tık menüsü
        BarLocalizer.Active = new TurkceBarLocalizer();                         // Ribbon
        DialogsLocalizer.Active = new TurkceDialogLocalizer();                  // dosya kaydetme penceresi
        ChartLocalizer.Active = new TurkceGrafikLocalizer();                    // grafikler
        DragDropLocalizer.Active = new TurkceSurukleBirakLocalizer();           // sürükle-bırak
    }
}

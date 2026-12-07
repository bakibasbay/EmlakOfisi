using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Localization;
using EmlakOfisi.Business;

namespace EmlakOfisi.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        // Varsayılan görünüm: WXI teması, "Freshness" paleti. DevExpress API'sinde bu palet
        // SkinSvgPalette.WXI.Default olarak geçer; palet listesinde "Freshness" adıyla görünür.
        // Kullanıcı Ribbon'daki "Görünüm" sayfasından tema ve paleti çalışırken değiştirebilir.
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI, SkinSvgPalette.WXI.Default);

        // Grid'in arama paneli düğmeleri ("Find", "Clear") Türkçe görünsün.
        GridLocalizer.Active = new TurkceGridLocalizer();

        try
        {
            // Veritabanını oluştur / güncelle ve boşsa örnek verileri ekle.
            VeritabaniServisi.HazirlaAsync().GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(
                "Veritabanına bağlanılamadı:\n\n" + ex.GetBaseException().Message,
                "Emlak Ofisi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new AnaForm());
    }
}

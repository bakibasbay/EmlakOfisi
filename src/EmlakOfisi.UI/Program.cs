using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using EmlakOfisi.Business;

namespace EmlakOfisi.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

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

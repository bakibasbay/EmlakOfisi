using EmlakOfisi.Business;

namespace EmlakOfisi.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            // Veritabanını oluştur / güncelle ve boşsa örnek verileri ekle.
            VeritabaniServisi.HazirlaAsync().GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Veritabanına bağlanılamadı:\n\n" + ex.GetBaseException().Message,
                "Emlak Ofisi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new AnaForm());
    }
}

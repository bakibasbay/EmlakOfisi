using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using EmlakOfisi.Business;
using EmlakOfisi.Domain.Exceptions;
using EmlakOfisi.UI.Yerellestirme;

namespace EmlakOfisi.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        // Son kullanılan tema ve palet (ilk açılışta WXI "Freshness").
        // Kullanıcı Ribbon'daki "Görünüm" sayfasından değiştirdikçe seçim kaydedilir.
        GorunumAyarlari.Baslat();

        // DevExpress'in yerleşik metinleri (grid menüleri, filtre penceresi, mesaj kutusu
        // düğmeleri, Ribbon menüleri...) Türkçe görünsün. İlk mesaj kutusundan önce çağrılır.
        TurkceYerellestirme.Uygula();

        try
        {
            // Veritabanını oluştur / güncelle ve boşsa örnek verileri ekle.
            // LocalDB başlatılamamışsa servis önce kendisi başlatıp bir kez daha dener.
            VeritabaniServisi.HazirlaAsync().GetAwaiter().GetResult();
        }
        catch (VeriErisimException ex)
        {
            XtraMessageBox.Show(
                ex.Message + "\n\nAyrıntı: " + ex.GetBaseException().Message,
                "Emlak Ofisi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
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

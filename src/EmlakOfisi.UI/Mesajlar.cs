using DevExpress.XtraEditors;
using EmlakOfisi.Domain.Exceptions;

namespace EmlakOfisi.UI;

/// <summary>
/// Kullanıcıya gösterilen tüm mesaj kutuları tek yerden geçer.
/// İstisnalar türüne göre farklı gösterilir: iş kuralı ve geçersiz veri
/// beklenen durumlardır (uyarı), diğerleri gerçek hatadır (teknik ayrıntıyla).
/// </summary>
public static class Mesajlar
{
    private const string UygulamaAdi = "Emlak Ofisi";

    public static void Bilgi(IWin32Window? sahip, string mesaj)
        => XtraMessageBox.Show(sahip, mesaj, UygulamaAdi, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Onayla(IWin32Window? sahip, string mesaj, string baslik)
        => XtraMessageBox.Show(sahip, mesaj, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
           == DialogResult.Yes;

    public static void Hata(IWin32Window? sahip, string baslik, Exception ex)
    {
        switch (ex)
        {
            // Ör. "ilanı olan danışman silinemez": hata değil, kullanıcının bilmesi gereken bir kural.
            // Yapay zeka hataları (eksik anahtar, kota, bağlantı...) uygulamanın hatası değildir;
            // mesajı zaten kullanıcıya ne yapacağını anlatır.
            case IsKuraliException:
            case GecersizVeriException:
            case YapayZekaException:
                XtraMessageBox.Show(sahip, ex.Message, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                break;

            case EmlakOfisiException:
                XtraMessageBox.Show(sahip, ex.Message, baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);
                break;

            default:
                XtraMessageBox.Show(sahip, $"{ex.Message}\n\n{ex.GetBaseException().Message}",
                    baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);
                break;
        }
    }
}

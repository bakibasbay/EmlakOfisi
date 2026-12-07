using System.Globalization;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Colors;
using DevExpress.XtraEditors;

namespace EmlakOfisi.UI;

/// <summary>
/// Özet sayfasındaki bir sayaç kutusu: başlık, büyük sayı ve alt yazıdan oluşan geniş bir TileItem.
/// Zemin rengi temanın renginden (DXSkinColors) çözülür; yazı rengi zeminin
/// parlaklığına göre beyaz veya koyu seçilir, böylece her palette okunur kalır.
/// </summary>
internal sealed class SayacKutusu
{
    private static readonly CultureInfo Turkce = new("tr-TR");
    private static readonly Color KoyuYazi = Color.FromArgb(32, 32, 32);

    private readonly TileItem _oge = new() { ItemSize = TileItemSize.Wide };
    private readonly TileItemElement _baslik = new();
    private readonly TileItemElement _sayi = new();
    private readonly TileItemElement _altYazi = new();
    private readonly Color _temaRengi;

    public SayacKutusu(TileControl kontrol, string baslik, Color temaRengi)
    {
        _temaRengi = temaRengi;

        if (kontrol.Groups.Count == 0) kontrol.Groups.Add(new TileGroup());
        kontrol.Groups[0].Items.Add(_oge);

        var yazi = AppearanceObject.DefaultFont.FontFamily;
        _baslik.Text = baslik;
        _baslik.TextAlignment = TileItemContentAlignment.TopLeft;
        _baslik.Appearance.Normal.Font = new Font(yazi, 11f, FontStyle.Bold);

        _sayi.Text = "–";
        _sayi.TextAlignment = TileItemContentAlignment.MiddleLeft;
        _sayi.Appearance.Normal.Font = new Font(yazi, 26f, FontStyle.Bold);

        _altYazi.TextAlignment = TileItemContentAlignment.BottomLeft;
        _altYazi.Appearance.Normal.Font = new Font(yazi, 9f);

        foreach (var oge in new[] { _baslik, _sayi, _altYazi })
            _oge.Elements.Add(oge);
        RenkleriUygula();
    }

    public void Guncelle(int sayi, string altYazi)
    {
        _sayi.Text = sayi.ToString("N0", Turkce);
        _altYazi.Text = altYazi;
    }

    /// <summary>Temanın o anki rengini uygular (tema/palet değişince yeniden çağrılır).</summary>
    public void RenkleriUygula()
    {
        var zemin = DXSkinColorHelper.GetDXSkinColor(_temaRengi, UserLookAndFeel.Default);
        var yazi = Kontrast(zemin, Color.White) >= Kontrast(zemin, KoyuYazi) ? Color.White : KoyuYazi;

        foreach (var gorunum in new[] { _oge.AppearanceItem.Normal, _oge.AppearanceItem.Hovered })
        {
            gorunum.BackColor = zemin;
            gorunum.BorderColor = zemin;
            gorunum.ForeColor = yazi;
        }
        foreach (var oge in new[] { _baslik, _sayi, _altYazi })
            oge.Appearance.Normal.ForeColor = yazi;
    }

    /// <summary>WCAG kontrast oranı (1-21): yazı rengi olarak hangisi daha okunaklıysa o seçilir.</summary>
    private static double Kontrast(Color a, Color b)
    {
        var (la, lb) = (Parlaklik(a), Parlaklik(b));
        return (Math.Max(la, lb) + 0.05) / (Math.Min(la, lb) + 0.05);
    }

    /// <summary>WCAG göreli parlaklık (sRGB doğrusallaştırılarak).</summary>
    private static double Parlaklik(Color renk)
    {
        static double Kanal(byte deger)
        {
            var c = deger / 255.0;
            return c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        }
        return 0.2126 * Kanal(renk.R) + 0.7152 * Kanal(renk.G) + 0.0722 * Kanal(renk.B);
    }
}

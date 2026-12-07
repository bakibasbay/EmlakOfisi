using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using EmlakOfisi.Business.Modeller;
using EmlakOfisi.Domain.Enums;

namespace EmlakOfisi.UI;

/// <summary>
/// İlan listelerinde "Durum" sütununa koşullu renk verir (Portföy listesi ve
/// Özet sayfasındaki son ilanlar aynı kuralları kullanır).
/// Renkler DXSkinColors'tan alınır; seçilen tema ve palete göre tonları
/// otomatik ayarlanır, koyu paletlerde de okunur kalır.
/// </summary>
public static class DurumRenkleri
{
    public static void Uygula(GridView view, string alan = "Durum")
    {
        if (view.Columns[alan] is not { } sutun) return;

        // Not: WXI'de Information yeşil, Question mavi tonundadır.
        KuralEkle(view, sutun, EmlakDurumu.Satilik, DXSkinColors.ForeColors.Information);    // yeşil
        KuralEkle(view, sutun, EmlakDurumu.Kiralik, DXSkinColors.ForeColors.Question);       // mavi
        KuralEkle(view, sutun, EmlakDurumu.Satildi, DXSkinColors.ForeColors.DisabledText);   // gri
        KuralEkle(view, sutun, EmlakDurumu.Kiralandi, DXSkinColors.ForeColors.DisabledText); // gri
    }

    private static void KuralEkle(GridView view, GridColumn sutun, EmlakDurumu durum, Color renk)
    {
        var kural = new FormatConditionRuleValue
        {
            Condition = FormatCondition.Equal,
            Value1 = EmlakListeOgesi.DurumMetni(durum) // grid'deki metinle birebir aynı kaynak
        };
        kural.Appearance.ForeColor = renk;
        kural.Appearance.Options.UseForeColor = true;
        kural.Appearance.Options.HighPriority = true; // seçili satırda da renk korunsun

        view.FormatRules.Add(new GridFormatRule { Name = $"Durum_{durum}", Column = sutun, Rule = kural });
    }
}

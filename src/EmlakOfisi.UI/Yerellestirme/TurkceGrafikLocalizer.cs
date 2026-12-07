using DevExpress.XtraCharts.Localization;

namespace EmlakOfisi.UI.Yerellestirme;

/// <summary>
/// ChartControl'ün çalışma anında görünebilen metinleri (Özet sayfasındaki grafikler).
/// Grafik tasarımcısına ait yüzlerce metin uygulamada açılmadığı için çevrilmez.
/// </summary>
public class TurkceGrafikLocalizer : ChartLocalizer
{
    private static readonly Dictionary<ChartStringId, string> Metinler = new()
    {
        [ChartStringId.OthersArgument] = "Diğer",
        [ChartStringId.DefaultSmallChartText] = "Grafiği görmek için\nalanı büyütün.",
        [ChartStringId.MsgEmptyChart] = "Grafikte görünür seri yok.",
        [ChartStringId.EmptySankeyDefaultText] = "Diyagramda veri yok.",
        [ChartStringId.TotalSeriesLabelHeader] = "Toplam",
        [ChartStringId.DefaultChartTitle] = "Grafik Başlığı",
        [ChartStringId.LegendEmptyText] = "Boş Gösterge"
    };

    public override string GetLocalizedString(ChartStringId id)
        => Metinler.TryGetValue(id, out var metin) ? metin : base.GetLocalizedString(id);
}

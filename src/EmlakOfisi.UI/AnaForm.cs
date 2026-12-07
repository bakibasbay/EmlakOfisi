namespace EmlakOfisi.UI;

/// <summary>
/// Uygulamanın ana penceresi.
/// TODO: DevExpress kurulduktan sonra bu sınıf DevExpress.XtraEditors.XtraForm
/// sınıfından türetilecek ve içine RibbonControl + GridControl yerleştirilecek.
/// Şimdilik iskeletin derlenebilmesi için boş bir pencere.
/// </summary>
public class AnaForm : Form
{
    public AnaForm()
    {
        Text = "Emlak Ofisi Portföy Yönetimi";
        Width = 1200;
        Height = 700;
        StartPosition = FormStartPosition.CenterScreen;
    }
}

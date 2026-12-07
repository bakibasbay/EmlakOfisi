using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using EmlakOfisi.Business.Modeller;

namespace EmlakOfisi.UI;

/// <summary>
/// Seçili talebe uyan ilanları (Talep.Uyuyor ile eşleşenler) salt okunur bir listede gösterir.
/// Kullanıcı bir ilan seçip "Görüşme Planla" derse form OK ile kapanır ve
/// SecilenIlanId dolar; müşteri formu bu ilan için yeni görüşme formunu açar.
/// </summary>
public class UygunIlanlarForm : XtraForm
{
    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _view;
    private readonly SimpleButton _gorusmePlanla = new() { Text = "Görüşme Planla" };
    private readonly SimpleButton _kapat = new() { Text = "Kapat", DialogResult = DialogResult.Cancel };

    /// <summary>"Görüşme Planla" ile seçilen ilan; pencere kapatıldıysa null.</summary>
    public int? SecilenIlanId { get; private set; }

    /// <param name="talepOzeti">Başlık çubuğunda gösterilecek talep ölçütleri.</param>
    /// <param name="ilanlar">Talebe uyan ilanlar (boş olmamalı).</param>
    public UygunIlanlarForm(string talepOzeti, IReadOnlyList<EmlakListeOgesi> ilanlar)
    {
        Text = $"Talebe Uygun İlanlar ({ilanlar.Count})";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(1320, 560); // 125% ölçekte başlık ve tarih sütunları kesilmesin
        MinimumSize = new Size(800, 380);
        MinimizeBox = false;
        ShowInTaskbar = false;

        var ozet = new LabelControl
        {
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            AllowHtmlString = true,
            Padding = new Padding(12, 10, 12, 10),
            Text = $"<b>Talep:</b> {talepOzeti}"
        };

        _view = new GridView(_grid);
        _grid.MainView = _view;
        _grid.DataSource = ilanlar;
        GridHazirla();

        Controls.Add(_grid);
        Controls.Add(ozet);
        Controls.Add(DugmePaneli());
        _grid.BringToFront(); // Dock sırası: üstteki özet ve alttaki düğmeler önce yerleşir.

        CancelButton = _kapat;
        _gorusmePlanla.Click += (_, _) => GorusmePlanla();
        _view.DoubleClick += (_, _) =>
        {
            var hit = _view.CalcHitInfo(_grid.PointToClient(MousePosition));
            if (hit.InRow && _view.IsDataRow(hit.RowHandle)) GorusmePlanla();
        };
    }

    private void GridHazirla()
    {
        _view.OptionsBehavior.Editable = false;
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsView.ShowIndicator = false;
        _view.OptionsSelection.EnableAppearanceFocusedCell = false;

        // Sütunlar açıkça tanımlanır: grid ekrana gelmeden veriye bağlanmadığı için
        // otomatik üretilen sütunlar burada henüz yoktur (Id sütunu hiç eklenmez).
        _view.OptionsBehavior.AutoPopulateColumns = false;
        Sutun("Tur", "Tür", 0);
        Sutun("Baslik", "Başlık", 1);
        Sutun("Ozet", "Özet", 2);
        Sutun("Konum", "Konum", 3);
        Sutun("Fiyat", "Fiyat (₺)", 4, "N0");
        Sutun("Metrekare", "Alan (m²)", 5, "N0");
        Sutun("MetrekareFiyati", "m² Fiyatı (₺)", 6, "N0");
        Sutun("Durum", "Durum", 7);
        Sutun("Danisman", "Danışman", 8);
        Sutun("YayinTarihi", "Yayın", 9, "dd.MM.yyyy");

        DurumRenkleri.Uygula(_view); // Satılık yeşil, Kiralık mavi (portföy listesiyle aynı)
        Shown += (_, _) => _view.BestFitColumns(); // veriler yüklendikten sonra
    }

    private void Sutun(string alan, string baslik, int sira, string? bicim = null)
    {
        var sutun = _view.Columns.AddVisible(alan, baslik);
        sutun.VisibleIndex = sira;
        if (bicim is null) return;
        sutun.DisplayFormat.FormatType = FormatType.Custom;
        sutun.DisplayFormat.FormatString = bicim;
    }

    private void GorusmePlanla()
    {
        if (_view.GetFocusedRow() is not EmlakListeOgesi ilan)
        {
            Mesajlar.Bilgi(this, "Lütfen görüşme planlamak için bir ilan seçin.");
            return;
        }

        SecilenIlanId = ilan.Id;
        DialogResult = DialogResult.OK;
    }

    private PanelControl DugmePaneli()
    {
        var panel = new PanelControl { Dock = DockStyle.Bottom, Height = 52, BorderStyle = BorderStyles.NoBorder };

        _gorusmePlanla.ImageOptions.ImageUri.Uri = "Add;Size16x16";
        _gorusmePlanla.ToolTip = "Seçili ilan için bu müşteriyle yeni bir görüşme kaydı açar.";
        _gorusmePlanla.Size = new Size(150, 32);
        _kapat.Size = new Size(110, 32);
        _gorusmePlanla.Anchor = _kapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _kapat.Location = new Point(panel.Width - _kapat.Width - 16, 8);
        _gorusmePlanla.Location = new Point(_kapat.Left - _gorusmePlanla.Width - 8, 8);

        panel.Controls.Add(_gorusmePlanla);
        panel.Controls.Add(_kapat);
        return panel;
    }
}

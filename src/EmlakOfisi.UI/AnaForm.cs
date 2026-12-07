using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Helpers;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using EmlakOfisi.Business;
using EmlakOfisi.Business.Modeller;
using EmlakOfisi.Domain.Enums;
using EmlakOfisi.Domain.Exceptions;

namespace EmlakOfisi.UI;

/// <summary>
/// Ana pencere: üstte Ribbon menü, ortada ilan listesi (GridControl),
/// altta durum çubuğu. Form iş mantığı içermez; her şeyi servislere sorar.
/// </summary>
public class AnaForm : RibbonForm
{
    private readonly RibbonControl _ribbon = new();
    private readonly RibbonStatusBar _durumCubugu = new();
    private readonly BarStaticItem _kayitSayisi = new();
    private readonly GridControl _grid = new();
    private readonly GridView _gridView;

    public AnaForm()
    {
        Text = "Emlak Ofisi Portföy Yönetimi";
        Size = new Size(1300, 760);
        StartPosition = FormStartPosition.CenterScreen;

        _gridView = new GridView(_grid);

        RibbonOlustur();
        GridOlustur();

        _durumCubugu.Ribbon = _ribbon;
        _ribbon.Items.Add(_kayitSayisi);
        _durumCubugu.ItemLinks.Add(_kayitSayisi);

        // Dock sırası: önce dolduran grid, sonra alt çubuk ve üst ribbon.
        Controls.Add(_grid);
        Controls.Add(_durumCubugu);
        Controls.Add(_ribbon);
        _grid.BringToFront();

        Ribbon = _ribbon;
        StatusBar = _durumCubugu;

        Load += async (_, _) => await IlanlariYukleAsync();
    }

    // ---------------- Ribbon ----------------

    private void RibbonOlustur()
    {
        var sayfa = new RibbonPage("Portföy");

        var ilanGrubu = new RibbonPageGroup("İlanlar");
        ilanGrubu.ItemLinks.Add(Dugme("Yenile", "Refresh", async () => await IlanlariYukleAsync()));
        ilanGrubu.ItemLinks.Add(Dugme("Yeni İlan", "AddItem", async () => await IlanFormuAcAsync(null)));
        ilanGrubu.ItemLinks.Add(Dugme("Düzenle", "Edit", async () => await SeciliIlaniDuzenleAsync()));
        ilanGrubu.ItemLinks.Add(Dugme("Sil", "Delete", async () => await SeciliIlaniSilAsync()));

        var disaAktarGrubu = new RibbonPageGroup("Dışa Aktar");
        disaAktarGrubu.ItemLinks.Add(Dugme("Excel'e Aktar", "ExportToXLSX", ExceleAktar));

        sayfa.Groups.Add(ilanGrubu);
        sayfa.Groups.Add(disaAktarGrubu);
        _ribbon.Pages.Add(sayfa);
        _ribbon.Pages.Add(GorunumSayfasiOlustur());

        _ribbon.ShowApplicationButton = DefaultBoolean.False;
        _ribbon.ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden;
    }

    /// <summary>
    /// Tema ve renk paletini çalışırken değiştirmeye yarayan hazır DevExpress öğeleri.
    /// Seçim UserLookAndFeel.Default'a uygulanır, açık tüm formlar anında güncellenir.
    /// </summary>
    private RibbonPage GorunumSayfasiOlustur()
    {
        var tema = new SkinDropDownButtonItem(_ribbon.Manager) { Caption = "Tema" };
        var palet = new SkinPaletteDropDownButtonItem(_ribbon.Manager) { Caption = "Renk Paleti" };
        foreach (var oge in new BarItem[] { tema, palet })
        {
            oge.RibbonStyle = RibbonItemStyles.Large;
            _ribbon.Items.Add(oge);
        }

        var grup = new RibbonPageGroup("Tema");
        grup.ItemLinks.Add(tema);
        grup.ItemLinks.Add(palet);

        var sayfa = new RibbonPage("Görünüm");
        sayfa.Groups.Add(grup);
        return sayfa;
    }

    private BarButtonItem Dugme(string baslik, string ikon, Action tiklaninca)
    {
        var dugme = new BarButtonItem(_ribbon.Manager, baslik);
        dugme.ImageOptions.ImageUri.Uri = ikon;
        dugme.RibbonStyle = RibbonItemStyles.Large;
        dugme.ItemClick += (_, _) => tiklaninca();
        _ribbon.Items.Add(dugme);
        return dugme;
    }

    // ---------------- Grid ----------------

    private void GridOlustur()
    {
        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _gridView;

        _gridView.OptionsBehavior.Editable = false;
        _gridView.OptionsView.ShowAutoFilterRow = true;
        _gridView.OptionsView.ShowGroupPanel = true;
        _gridView.OptionsFind.AlwaysVisible = true;
        _gridView.OptionsFind.FindNullPrompt = "İlanlarda ara...";
        _gridView.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
        _gridView.OptionsSelection.EnableAppearanceFocusedCell = false;

        // Bir ilan satırına çift tıklamak düzenleme formunu açar.
        _gridView.DoubleClick += async (_, _) =>
        {
            var nokta = _grid.PointToClient(MousePosition);
            var hit = _gridView.CalcHitInfo(nokta);
            if (hit.InRow && _gridView.IsDataRow(hit.RowHandle))
                await SeciliIlaniDuzenleAsync();
        };
    }

    private void SutunlariDuzenle()
    {
        void Sutun(string alan, string baslik, string? bicim = null, int sira = -1)
        {
            var sutun = _gridView.Columns[alan];
            if (sutun is null) return;
            sutun.Caption = baslik;
            if (bicim is not null)
            {
                sutun.DisplayFormat.FormatType = FormatType.Custom;
                sutun.DisplayFormat.FormatString = bicim;
            }
            if (sira >= 0) sutun.VisibleIndex = sira;
        }

        if (_gridView.Columns["Id"] is { } id) id.Visible = false;

        Sutun("Tur", "Tür", sira: 0);
        Sutun("Baslik", "Başlık", sira: 1);
        Sutun("Ozet", "Özet", sira: 2);
        Sutun("Konum", "Konum", sira: 3);
        Sutun("Fiyat", "Fiyat (₺)", "N0", 4);
        Sutun("Metrekare", "m²", "N0", 5);
        Sutun("MetrekareFiyati", "m² Fiyatı (₺)", "N0", 6);
        Sutun("Durum", "Durum", sira: 7);
        Sutun("Danisman", "Danışman", sira: 8);
        Sutun("YayinTarihi", "Yayın Tarihi", "dd.MM.yyyy", 9);

        _gridView.BestFitColumns();

        // ColumnAutoWidth açıkken grid, sütunları pencereye sığdırmak için orantılı
        // daraltır ve "Müstakil Ev", "Mehmet Demir" gibi değerler kesilir.
        // Kısa ve sabit içerikli bu iki sütun içeriğe göre ölçülüp sabitlenir;
        // kalan genişliği Başlık, Özet ve Konum paylaşır.
        SutunuSabitle("Tur", 100);
        SutunuSabitle("Danisman", 120);

        BicimKurallariniEkle();
    }

    /// <summary>
    /// Koşullu biçimlendirme: durum metnine göre renk, yüksek fiyatlarda kalın yazı.
    /// Renkler DXSkinColors'tan alınır; seçilen tema ve palete göre tonları
    /// otomatik ayarlanır, koyu paletlerde de okunur kalır.
    /// </summary>
    private void BicimKurallariniEkle()
    {
        if (_gridView.Columns["Durum"] is { } durum)
        {
            // Not: WXI'de Information yeşil, Question mavi tonundadır.
            DurumRengiEkle(durum, EmlakDurumu.Satilik, DXSkinColors.ForeColors.Information);    // yeşil
            DurumRengiEkle(durum, EmlakDurumu.Kiralik, DXSkinColors.ForeColors.Question);       // mavi
            DurumRengiEkle(durum, EmlakDurumu.Satildi, DXSkinColors.ForeColors.DisabledText);   // gri
            DurumRengiEkle(durum, EmlakDurumu.Kiralandi, DXSkinColors.ForeColors.DisabledText); // gri
        }

        if (_gridView.Columns["Fiyat"] is { } fiyat)
        {
            var kural = new FormatConditionRuleValue
            {
                Condition = FormatCondition.Greater,
                Value1 = BuyukFiyatSiniri
            };
            kural.Appearance.FontStyleDelta = FontStyle.Bold;
            kural.Appearance.Options.UseFont = true;
            _gridView.FormatRules.Add(new GridFormatRule { Name = "BuyukFiyat", Column = fiyat, Rule = kural });
        }
    }

    /// <summary>Bu tutarın üzerindeki fiyatlar listede kalın yazılır.</summary>
    private const decimal BuyukFiyatSiniri = 5_000_000m;

    private void DurumRengiEkle(GridColumn sutun, EmlakDurumu durum, Color renk)
    {
        var kural = new FormatConditionRuleValue
        {
            Condition = FormatCondition.Equal,
            Value1 = EmlakListeOgesi.DurumMetni(durum) // grid'deki metinle birebir aynı kaynak
        };
        kural.Appearance.ForeColor = renk;
        kural.Appearance.Options.UseForeColor = true;
        kural.Appearance.Options.HighPriority = true; // seçili satırda da renk korunsun

        _gridView.FormatRules.Add(new GridFormatRule { Name = $"Durum_{durum}", Column = sutun, Rule = kural });
    }

    private void SutunuSabitle(string alan, int enAz)
    {
        if (_gridView.Columns[alan] is not { } sutun) return;
        sutun.MinWidth = enAz;
        sutun.Width = Math.Max(sutun.GetBestWidth(), enAz);
        sutun.OptionsColumn.FixedWidth = true;
    }

    // ---------------- İşlemler ----------------

    private async Task IlanlariYukleAsync()
    {
        try
        {
            UseWaitCursor = true;
            var ilanlar = await Servisler.Emlak.ListeOgeleriniGetirAsync();

            var ilkYukleme = _grid.DataSource is null;
            _grid.DataSource = ilanlar;
            if (ilkYukleme) SutunlariDuzenle();

            _kayitSayisi.Caption = $"Toplam {ilanlar.Count} ilan";
        }
        catch (Exception ex)
        {
            Hata("İlanlar yüklenemedi", ex);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private async Task SeciliIlaniDuzenleAsync()
    {
        if (_gridView.GetFocusedRow() is not EmlakListeOgesi secili)
        {
            Bilgi("Lütfen düzenlemek için bir ilan seçin.");
            return;
        }

        try
        {
            // Grid satırı düzleştirilmiş bir görünümdür; form için asıl nesne
            // (Daire, Arsa vb.) servisten tüm alanlarıyla birlikte alınır.
            var emlak = await Servisler.Emlak.DetayGetirAsync(secili.Id);
            await IlanFormuAcAsync(emlak);
        }
        catch (Exception ex)
        {
            Hata("İlan açılamadı", ex);
        }
    }

    /// <param name="emlak">Düzenlenecek ilan; null ise yeni ilan formu açılır.</param>
    private async Task IlanFormuAcAsync(Domain.Entities.Emlak? emlak)
    {
        using var form = new IlanForm(emlak);
        if (form.ShowDialog(this) != DialogResult.OK) return;

        await IlanlariYukleAsync();

        // Eklenen veya güncellenen ilanı listede seçili getir.
        var satir = _gridView.LocateByValue(nameof(EmlakListeOgesi.Id), form.KaydedilenId);
        if (_gridView.IsValidRowHandle(satir))
        {
            _gridView.FocusedRowHandle = satir;
            _gridView.MakeRowVisible(satir);
        }
    }

    private async Task SeciliIlaniSilAsync()
    {
        if (_gridView.GetFocusedRow() is not EmlakListeOgesi secili)
        {
            Bilgi("Lütfen silmek için bir ilan seçin.");
            return;
        }

        var onay = XtraMessageBox.Show(
            $"\"{secili.Baslik}\" ilanı ve ona bağlı görüşmeler silinecek.\nEmin misiniz?",
            "İlanı Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (onay != DialogResult.Yes) return;

        try
        {
            await Servisler.Emlak.SilAsync(secili.Id);
            await IlanlariYukleAsync();
        }
        catch (Exception ex)
        {
            Hata("İlan silinemedi", ex);
        }
    }

    private void ExceleAktar()
    {
        using var dialog = new XtraSaveFileDialog
        {
            Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
            FileName = $"Portfoy_{DateTime.Today:yyyyMMdd}.xlsx"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            _grid.ExportToXlsx(dialog.FileName);
            Bilgi("Portföy Excel dosyasına aktarıldı.");
        }
        catch (Exception ex)
        {
            Hata("Dışa aktarma başarısız", ex);
        }
    }

    // ---------------- Mesajlar ----------------

    private void Bilgi(string mesaj)
        => XtraMessageBox.Show(this, mesaj, "Emlak Ofisi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    /// <summary>
    /// Uygulamanın kendi istisnalarında (EmlakOfisiException) anlaşılır mesajı,
    /// beklenmeyen hatalarda teknik ayrıntıyı gösterir.
    /// </summary>
    private void Hata(string baslik, Exception ex)
    {
        var mesaj = ex is EmlakOfisiException
            ? ex.Message
            : $"{ex.Message}\n\n{ex.GetBaseException().Message}";

        XtraMessageBox.Show(this, mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

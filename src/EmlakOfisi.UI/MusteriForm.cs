using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using EmlakOfisi.Business;
using EmlakOfisi.Domain.Entities;

namespace EmlakOfisi.UI;

/// <summary>
/// Yeni müşteri ekleme ve müşteri düzenleme formu.
/// Düzenlemede altta iki sekme açılır: müşterinin talepleri ve görüşmeleri
/// (salt okunur; kayıtlar servisten ayrı sorgularla gelir).
/// </summary>
public class MusteriForm : KayitFormu
{
    private readonly Musteri? _mevcut;

    private readonly TextEdit _ad = new();
    private readonly TextEdit _soyad = new();
    private readonly TextEdit _telefon = new();
    private readonly TextEdit _eposta = new();
    private readonly SpinEdit _butceMin = SayiEditoru(0, 100_000_000_000m, "N0", 50_000);
    private readonly SpinEdit _butceMax = SayiEditoru(0, 100_000_000_000m, "N0", 50_000);
    private readonly MemoEdit _notlar = new();

    private readonly GridControl _talepGrid = SaltOkunurGrid();
    private readonly GridControl _gorusmeGrid = SaltOkunurGrid();
    private LayoutControlGroup _talepSekmesi = null!;
    private LayoutControlGroup _gorusmeSekmesi = null!;

    /// <param name="mevcut">Düzenlenecek müşteri; null ise yeni müşteri eklenir.</param>
    public MusteriForm(Musteri? mevcut = null)
    {
        _mevcut = mevcut;

        Text = mevcut is null ? "Yeni Müşteri" : $"Müşteriyi Düzenle — {mevcut.AdSoyad}";
        Size = mevcut is null ? new Size(760, 480) : new Size(900, 720);
        MinimumSize = new Size(640, 420);

        _ad.Properties.MaxLength = 50;
        _soyad.Properties.MaxLength = 50;
        _telefon.Properties.MaxLength = 20;
        _telefon.Properties.NullValuePrompt = "05xx xxx xx xx";
        _eposta.Properties.MaxLength = 100;
        _notlar.Properties.MaxLength = 1000;

        DuzeniOlustur();

        Zorunlu(_ad, "Ad boş olamaz.");
        Zorunlu(_soyad, "Soyad boş olamaz.");
        Zorunlu(_telefon, "Telefon boş olamaz.");
        Dogrulayici.SetValidationRule(_eposta, new EpostaKurali());

        AlanEsle(nameof(Kisi.Ad), _ad);
        AlanEsle(nameof(Kisi.Soyad), _soyad);
        AlanEsle(nameof(Kisi.Telefon), _telefon);
        AlanEsle(nameof(Musteri.ButceMax), _butceMax);

        if (mevcut is not null)
        {
            _ad.Text = mevcut.Ad;
            _soyad.Text = mevcut.Soyad;
            _telefon.Text = mevcut.Telefon;
            _eposta.Text = mevcut.Eposta;
            _butceMin.Value = mevcut.ButceMin;
            _butceMax.Value = mevcut.ButceMax;
            _notlar.Text = mevcut.Notlar;
        }
    }

    private void DuzeniOlustur()
    {
        Duzen.BeginUpdate();
        var kok = Duzen.Root;

        var kisi = kok.AddGroup("Müşteri Bilgileri");
        IkiliSatir(kisi, "Ad", _ad, "Soyad", _soyad);
        IkiliSatir(kisi, "Telefon", _telefon, "E-posta", _eposta);

        var butce = kok.AddGroup("Bütçe ve Notlar");
        IkiliSatir(butce, "Alt bütçe (₺)", _butceMin, "Üst bütçe (₺)", _butceMax);
        var notlar = butce.AddItem("Notlar", _notlar);
        notlar.SizeConstraintsType = SizeConstraintsType.Custom;
        notlar.MinSize = new Size(100, 60);
        notlar.MaxSize = new Size(0, 60);

        if (_mevcut is null)
        {
            // Yeni müşterinin henüz talebi ve görüşmesi olmaz; sekmeler gösterilmez.
            kok.AddItem(new EmptySpaceItem());
        }
        else
        {
            var sekmeler = kok.AddTabbedGroup();
            _talepSekmesi = sekmeler.AddTabPage("Talepler");
            _talepSekmesi.AddItem(string.Empty, _talepGrid).TextVisible = false;
            _gorusmeSekmesi = sekmeler.AddTabPage("Görüşmeler");
            _gorusmeSekmesi.AddItem(string.Empty, _gorusmeGrid).TextVisible = false;
            sekmeler.SelectedTabPage = _talepSekmesi;
        }

        Duzen.EndUpdate();
    }

    /// <summary>Düzenlemede müşterinin talep ve görüşme kayıtlarını yükler.</summary>
    protected override async Task YukleAsync()
    {
        if (_mevcut is null) return;

        var talepler = await Servisler.Musteri.TalepleriGetirAsync(_mevcut.Id);
        var gorusmeler = await Servisler.Musteri.GorusmeleriGetirAsync(_mevcut.Id);

        _talepGrid.DataSource = talepler;
        Basliklar((GridView)_talepGrid.MainView,
            ("IstenenDurum", "Satılık/Kiralık", null), ("Tur", "İstenen Tür", null),
            ("FiyatAraligi", "Fiyat Aralığı", null), ("Konum", "Konum", null),
            ("OdaSayisi", "Oda", null), ("MinMetrekare", "En Az Alan", null), ("Durum", "Durum", null),
            ("OlusturmaTarihi", "Oluşturma", "dd.MM.yyyy"));

        _gorusmeGrid.DataSource = gorusmeler;
        Basliklar((GridView)_gorusmeGrid.MainView,
            ("Tarih", "Tarih", "dd.MM.yyyy"), ("Ilan", "İlan", null), ("Sonuc", "Sonuç", null),
            ("VerilenTeklif", "Teklif (₺)", "N0"), ("Notlar", "Notlar", null));

        _talepSekmesi.Text = $"Talepler ({talepler.Count})";
        _gorusmeSekmesi.Text = $"Görüşmeler ({gorusmeler.Count})";
    }

    protected override async Task<int> KaydetCoreAsync()
    {
        var musteri = _mevcut ?? new Musteri();
        musteri.Ad = _ad.Text;
        musteri.Soyad = _soyad.Text;
        musteri.Telefon = _telefon.Text;
        musteri.Eposta = BosIseNull(_eposta.Text);
        // Sıra önemli: ButceMax setter'ı alt bütçeyle karşılaştırır.
        musteri.ButceMin = _butceMin.Value;
        musteri.ButceMax = _butceMax.Value;
        musteri.Notlar = BosIseNull(_notlar.Text);

        if (_mevcut is null) await Servisler.Musteri.EkleAsync(musteri);
        else await Servisler.Musteri.GuncelleAsync(musteri);

        return musteri.Id;
    }

    // ---------------- Salt okunur alt listeler ----------------

    private static GridControl SaltOkunurGrid()
    {
        var grid = new GridControl();
        var view = new GridView(grid);
        grid.MainView = view;
        view.OptionsBehavior.Editable = false;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ShowIndicator = false;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        return grid;
    }

    private static void Basliklar(GridView view, params (string Alan, string Baslik, string? Bicim)[] sutunlar)
    {
        if (view.Columns["Id"] is { } id) id.Visible = false;

        for (var i = 0; i < sutunlar.Length; i++)
        {
            var (alan, baslik, bicim) = sutunlar[i];
            if (view.Columns[alan] is not { } sutun) continue;
            sutun.Caption = baslik;
            sutun.VisibleIndex = i;
            if (bicim is null) continue;
            sutun.DisplayFormat.FormatType = FormatType.Custom;
            sutun.DisplayFormat.FormatString = bicim;
        }

        view.BestFitColumns();
    }
}

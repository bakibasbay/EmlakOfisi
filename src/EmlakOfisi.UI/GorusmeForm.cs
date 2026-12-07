using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Mask;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using EmlakOfisi.Business;
using EmlakOfisi.Business.Modeller;
using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Enums;

namespace EmlakOfisi.UI;

/// <summary>
/// Müşteri görüşmesi (ilan gezme, teklif) ekleme ve düzenleme formu.
/// İlan LookUpEdit ile portföyden seçilir. "Teklif verildi" sonucunda teklif tutarının
/// zorunlu olması GorusmeServisi'ndeki iş kuralıdır; hata teklif kutusunun yanında görünür.
/// </summary>
public class GorusmeForm : KayitFormu
{
    private const string TarihBicimi = "dd.MM.yyyy HH:mm";

    private readonly int _musteriId;
    private readonly Gorusme? _mevcut;

    private readonly LookUpEdit _ilan = new();
    private readonly DateEdit _tarih = new();
    private readonly ImageComboBoxEdit _sonuc = new();
    private readonly SpinEdit _teklif = IstegeBagliSayi(100_000_000_000m, 10_000, "Teklif yok");
    private readonly MemoEdit _notlar = new();

    /// <param name="musteriId">Görüşmeyi yapan müşteri.</param>
    /// <param name="mevcut">Düzenlenecek görüşme; null ise yeni görüşme eklenir.</param>
    /// <param name="onSeciliIlanId">Yeni görüşmede önceden seçili gelecek ilan (Uygun İlanlar penceresinden).</param>
    public GorusmeForm(int musteriId, Gorusme? mevcut = null, int? onSeciliIlanId = null)
    {
        _musteriId = musteriId;
        _mevcut = mevcut;

        Text = mevcut is null ? "Yeni Görüşme" : "Görüşmeyi Düzenle";
        Size = new Size(760, 580);
        MinimumSize = new Size(640, 520);

        EditorleriHazirla();
        DuzeniOlustur();

        Zorunlu(_ilan, "Görüşülen ilan seçilmelidir.");
        Zorunlu(_tarih, "Görüşme tarihi girilmelidir.");
        Zorunlu(_sonuc, "Görüşme sonucu seçilmelidir.");

        AlanEsle(nameof(Gorusme.EmlakId), _ilan);
        AlanEsle(nameof(Gorusme.VerilenTeklif), _teklif);

        if (mevcut is null)
        {
            _ilan.EditValue = onSeciliIlanId;
            _tarih.DateTime = DateTime.Now;
            _sonuc.EditValue = GorusmeSonucu.Beklemede;
        }
        else
        {
            _ilan.EditValue = mevcut.EmlakId;
            _tarih.DateTime = mevcut.Tarih;
            _sonuc.EditValue = mevcut.Sonuc;
            _teklif.Value = mevcut.VerilenTeklif ?? 0;
            _notlar.Text = mevcut.Notlar;
        }
    }

    private void EditorleriHazirla()
    {
        _ilan.Properties.ValueMember = nameof(EmlakListeOgesi.Id);
        _ilan.Properties.DisplayMember = nameof(EmlakListeOgesi.Baslik);
        _ilan.Properties.NullText = "İlan seçin";
        _ilan.Properties.SearchMode = SearchMode.AutoFilter;
        _ilan.Properties.PopupWidth = 760;
        _ilan.Properties.DropDownRows = 12;
        _ilan.Properties.Columns.Add(new LookUpColumnInfo(nameof(EmlakListeOgesi.Baslik), "İlan", 220));
        _ilan.Properties.Columns.Add(new LookUpColumnInfo(nameof(EmlakListeOgesi.Tur), "Tür", 80));
        _ilan.Properties.Columns.Add(new LookUpColumnInfo(nameof(EmlakListeOgesi.Konum), "Konum", 170));
        _ilan.Properties.Columns.Add(new LookUpColumnInfo(nameof(EmlakListeOgesi.Fiyat), "Fiyat (₺)", 100)
        {
            FormatType = FormatType.Numeric,
            FormatString = "N0"
        });
        _ilan.Properties.Columns.Add(new LookUpColumnInfo(nameof(EmlakListeOgesi.Durum), "Durum", 80));

        _tarih.Properties.CalendarTimeEditing = DefaultBoolean.True;
        _tarih.Properties.DisplayFormat.FormatType = FormatType.DateTime;
        _tarih.Properties.DisplayFormat.FormatString = TarihBicimi;
        _tarih.Properties.EditFormat.FormatType = FormatType.DateTime;
        _tarih.Properties.EditFormat.FormatString = TarihBicimi;
        _tarih.Properties.MaskSettings.Configure<MaskSettings.DateTime>(m => m.MaskExpression = TarihBicimi);

        EnumMetinleri.Doldur(_sonuc.Properties, EnumMetinleri.Sonuc);

        _teklif.ToolTip = "Müşterinin verdiği teklif. Sonuç \"Teklif verildi\" ise zorunludur.";
        _notlar.Properties.MaxLength = 1000;
    }

    private void DuzeniOlustur()
    {
        Duzen.BeginUpdate();
        var kok = Duzen.Root;

        var gorusme = kok.AddGroup("Görüşme");
        gorusme.AddItem("İlan", _ilan);
        IkiliSatir(gorusme, "Tarih", _tarih, "Sonuç", _sonuc);
        // Teklif kutusu satırın yarısını kaplasın; sağındaki boşluk diğer satırlarla hizalar.
        var teklif = gorusme.AddItem("Verilen teklif (₺)", _teklif);
        gorusme.AddItem(new EmptySpaceItem(), teklif, InsertType.Right);

        var notlarGrubu = kok.AddGroup("Notlar");
        var notlar = notlarGrubu.AddItem(string.Empty, _notlar);
        notlar.TextVisible = false;
        notlar.SizeConstraintsType = SizeConstraintsType.Custom;
        notlar.MinSize = new Size(100, 90);
        notlar.MaxSize = new Size(0, 0);

        Duzen.EndUpdate();
    }

    /// <summary>İlan açılır listesini portföyle doldurur (satılmış/kiralanmış ilanlar da görünür).</summary>
    protected override async Task YukleAsync()
    {
        var ilanlar = await Servisler.Emlak.ListeOgeleriniGetirAsync();
        _ilan.Properties.DataSource = ilanlar.OrderBy(i => i.Baslik).ToList();
    }

    protected override async Task<int> KaydetCoreAsync()
    {
        var gorusme = _mevcut ?? new Gorusme { MusteriId = _musteriId };
        // Güncellemede ilişkili müşteri ve ilan kayıtları da güncellenmeye çalışılmasın.
        gorusme.Musteri = null;
        gorusme.Emlak = null;

        gorusme.EmlakId = Convert.ToInt32(_ilan.EditValue);
        gorusme.Tarih = _tarih.DateTime;
        gorusme.Sonuc = (GorusmeSonucu)_sonuc.EditValue;
        gorusme.VerilenTeklif = SifirsaNull(_teklif.Value);
        gorusme.Notlar = BosIseNull(_notlar.Text);

        if (_mevcut is null) await Servisler.Gorusme.EkleAsync(gorusme);
        else await Servisler.Gorusme.GuncelleAsync(gorusme);

        return gorusme.Id;
    }
}

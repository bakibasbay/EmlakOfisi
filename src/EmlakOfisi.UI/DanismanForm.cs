using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using EmlakOfisi.Business;
using EmlakOfisi.Domain.Entities;

namespace EmlakOfisi.UI;

/// <summary>
/// Yeni danışman ekleme ve danışman düzenleme formu.
/// Ad, soyad, telefon ve komisyon kuralları Kisi/Danisman sınıflarının
/// setter'larındadır; ihlal edilirse hata ilgili alanın yanında görünür.
/// </summary>
public class DanismanForm : KayitFormu
{
    private readonly Danisman? _mevcut;

    private readonly TextEdit _ad = new();
    private readonly TextEdit _soyad = new();
    private readonly TextEdit _telefon = new();
    private readonly TextEdit _eposta = new();
    private readonly SpinEdit _komisyon = SayiEditoru(0, 100, "0.##", 0.5m);
    private readonly DateEdit _iseBaslama = new();
    private readonly CheckEdit _aktif = new() { Text = "Aktif (yeni ilanlarda seçilebilir)" };

    /// <param name="mevcut">Düzenlenecek danışman; null ise yeni danışman eklenir.</param>
    public DanismanForm(Danisman? mevcut = null)
    {
        _mevcut = mevcut;

        Text = mevcut is null ? "Yeni Danışman" : $"Danışmanı Düzenle — {mevcut.AdSoyad}";
        Size = new Size(640, 360);
        MinimumSize = new Size(520, 340);

        _ad.Properties.MaxLength = 50;
        _soyad.Properties.MaxLength = 50;
        _telefon.Properties.MaxLength = 20;
        _telefon.Properties.NullValuePrompt = "05xx xxx xx xx";
        _eposta.Properties.MaxLength = 100;
        _iseBaslama.Properties.DisplayFormat.FormatType = FormatType.DateTime;
        _iseBaslama.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";

        Duzen.BeginUpdate();
        var grup = Duzen.Root.AddGroup("Danışman Bilgileri");
        IkiliSatir(grup, "Ad", _ad, "Soyad", _soyad);
        IkiliSatir(grup, "Telefon", _telefon, "E-posta", _eposta);
        IkiliSatir(grup, "Komisyon (%)", _komisyon, "İşe başlama", _iseBaslama);
        IkiliSatir(grup, null, _aktif);
        Duzen.Root.AddItem(new EmptySpaceItem());
        Duzen.EndUpdate();

        Zorunlu(_ad, "Ad boş olamaz.");
        Zorunlu(_soyad, "Soyad boş olamaz.");
        Zorunlu(_telefon, "Telefon boş olamaz.");
        Zorunlu(_iseBaslama, "İşe başlama tarihi girilmelidir.");
        Dogrulayici.SetValidationRule(_eposta, new EpostaKurali());

        AlanEsle(nameof(Kisi.Ad), _ad);
        AlanEsle(nameof(Kisi.Soyad), _soyad);
        AlanEsle(nameof(Kisi.Telefon), _telefon);
        AlanEsle(nameof(Danisman.KomisyonOrani), _komisyon);

        var kaynak = mevcut ?? new Danisman();
        _ad.Text = mevcut?.Ad;
        _soyad.Text = mevcut?.Soyad;
        _telefon.Text = mevcut?.Telefon;
        _eposta.Text = kaynak.Eposta;
        _komisyon.Value = kaynak.KomisyonOrani;
        _iseBaslama.DateTime = mevcut?.IseBaslamaTarihi ?? DateTime.Today;
        _aktif.Checked = kaynak.AktifMi;
    }

    protected override async Task<int> KaydetCoreAsync()
    {
        var danisman = _mevcut ?? new Danisman();
        danisman.Ad = _ad.Text;
        danisman.Soyad = _soyad.Text;
        danisman.Telefon = _telefon.Text;
        danisman.Eposta = BosIseNull(_eposta.Text);
        danisman.KomisyonOrani = _komisyon.Value;
        danisman.IseBaslamaTarihi = _iseBaslama.DateTime;
        danisman.AktifMi = _aktif.Checked;

        if (_mevcut is null) await Servisler.Danisman.EkleAsync(danisman);
        else await Servisler.Danisman.GuncelleAsync(danisman);

        return danisman.Id;
    }
}

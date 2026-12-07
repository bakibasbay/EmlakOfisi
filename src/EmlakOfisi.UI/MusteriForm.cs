using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using DevExpress.XtraSplashScreen;
using EmlakOfisi.Business;
using EmlakOfisi.Business.Modeller;
using EmlakOfisi.Domain.Entities;

namespace EmlakOfisi.UI;

/// <summary>
/// Yeni müşteri ekleme ve müşteri düzenleme formu.
/// Düzenlemede altta iki sekme açılır: müşterinin talepleri ve görüşmeleri.
/// Sekmelerdeki listeler KayitListesi'nden türer (TalepListesi, GorusmeListesi);
/// Ekle / Düzenle / Sil anında veritabanına kaydedilir, müşteri formunun
/// Kaydet / İptal düğmelerinden bağımsızdır.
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

    // Yalnızca düzenlemede oluşturulur (yeni müşterinin henüz Id'si yoktur).
    private readonly TalepListesi? _talepler;
    private readonly GorusmeListesi? _gorusmeler;
    private readonly SimpleButton _uygunIlanlar = new() { Text = "Uygun İlanları Bul" };
    private LayoutControlGroup _talepSekmesi = null!;
    private LayoutControlGroup _gorusmeSekmesi = null!;
    private TabbedControlGroup _sekmeler = null!;

    /// <summary>
    /// Formda talep veya görüşme eklendi / düzenlendi / silindi. Müşteri listesi,
    /// form İptal ile kapansa bile talep ve görüşme sayılarını yenilemek için kullanır.
    /// </summary>
    public bool AltKayitlarDegisti { get; private set; }

    /// <param name="mevcut">Düzenlenecek müşteri; null ise yeni müşteri eklenir.</param>
    public MusteriForm(Musteri? mevcut = null)
    {
        _mevcut = mevcut;

        Text = mevcut is null ? "Yeni Müşteri" : $"Müşteriyi Düzenle — {mevcut.AdSoyad}";
        Size = mevcut is null ? new Size(760, 480) : new Size(980, 840);
        MinimumSize = new Size(640, 420);

        _ad.Properties.MaxLength = 50;
        _soyad.Properties.MaxLength = 50;
        _telefon.Properties.MaxLength = 20;
        _telefon.Properties.NullValuePrompt = "05xx xxx xx xx";
        _eposta.Properties.MaxLength = 100;
        _notlar.Properties.MaxLength = 1000;

        if (mevcut is not null)
        {
            _talepler = new TalepListesi(mevcut.Id);
            _gorusmeler = new GorusmeListesi(mevcut.Id);
            AltListeOlaylariniBagla();
        }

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

    private void AltListeOlaylariniBagla()
    {
        _talepler!.KayitSayisiDegisti += (_, _) =>
            _talepSekmesi.Text = $"Talepler ({_talepler.KayitSayisi})";
        _gorusmeler!.KayitSayisiDegisti += (_, _) =>
            _gorusmeSekmesi.Text = $"Görüşmeler ({_gorusmeler.KayitSayisi})";

        _talepler.KayitlarDegisti += (_, _) => AltKayitlarDegisti = true;
        _gorusmeler.KayitlarDegisti += (_, _) => AltKayitlarDegisti = true;

        _uygunIlanlar.Click += async (_, _) => await UygunIlanlariBulAsync();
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

        if (_talepler is null || _gorusmeler is null)
        {
            // Yeni müşterinin henüz talebi ve görüşmesi olmaz; sekmeler gösterilmez.
            kok.AddItem(new EmptySpaceItem());
        }
        else
        {
            _sekmeler = kok.AddTabbedGroup();

            _talepSekmesi = _sekmeler.AddTabPage("Talepler");
            AltListeSekmesi(_talepSekmesi, _talepler,
                Dugme("Ekle", "Add", async () => await _talepler.YeniAsync()),
                Dugme("Düzenle", "Edit", async () => await _talepler.DuzenleAsync()),
                Dugme("Sil", "Delete", async () => await _talepler.SilAsync()),
                UygunIlanlarDugmesi());

            _gorusmeSekmesi = _sekmeler.AddTabPage("Görüşmeler");
            AltListeSekmesi(_gorusmeSekmesi, _gorusmeler,
                Dugme("Ekle", "Add", async () => await _gorusmeler.YeniAsync()),
                Dugme("Düzenle", "Edit", async () => await _gorusmeler.DuzenleAsync()),
                Dugme("Sil", "Delete", async () => await _gorusmeler.SilAsync()));

            _sekmeler.SelectedTabPage = _talepSekmesi;
        }

        Duzen.EndUpdate();
    }

    /// <summary>Sekmenin üstüne düğme satırını, altına listeyi yerleştirir.</summary>
    private static void AltListeSekmesi(LayoutControlGroup sekme, Control liste, params SimpleButton[] dugmeler)
    {
        LayoutControlItem? onceki = null;
        foreach (var dugme in dugmeler)
        {
            var oge = onceki is null
                ? sekme.AddItem(string.Empty, dugme)
                : sekme.AddItem(string.Empty, dugme, onceki, InsertType.Right);
            oge.TextVisible = false;
            oge.SizeConstraintsType = SizeConstraintsType.Custom;
            oge.MinSize = oge.MaxSize = new Size(dugme.Width, 32);
            onceki = oge;
        }

        // Düğmeler sola yaslı kalsın: kalan genişliği boşluk öğesi alır.
        var bosluk = new EmptySpaceItem
        {
            SizeConstraintsType = SizeConstraintsType.Custom,
            MinSize = new Size(1, 32),
            MaxSize = new Size(0, 32)
        };
        sekme.AddItem(bosluk, onceki!, InsertType.Right);

        var listeOgesi = sekme.AddItem(string.Empty, liste, onceki!, InsertType.Bottom);
        listeOgesi.TextVisible = false;
        listeOgesi.SizeConstraintsType = SizeConstraintsType.Custom;
        listeOgesi.MinSize = new Size(200, 140);
        listeOgesi.MaxSize = new Size(0, 0);
    }

    private static SimpleButton Dugme(string metin, string simge, Func<Task> islem, int genislik = 100)
    {
        var dugme = new SimpleButton { Text = metin, Width = genislik };
        dugme.ImageOptions.ImageUri.Uri = $"{simge};Size16x16";
        dugme.Click += async (_, _) => await islem();
        return dugme;
    }

    private SimpleButton UygunIlanlarDugmesi()
    {
        _uygunIlanlar.Width = 170;
        _uygunIlanlar.ImageOptions.ImageUri.Uri = "Find;Size16x16";
        _uygunIlanlar.ToolTip = "Seçili talebin ölçütlerine uyan, yayındaki ilanları listeler.";
        return _uygunIlanlar;
    }

    /// <summary>Düzenlemede müşterinin talep ve görüşme listelerini yükler.</summary>
    protected override async Task YukleAsync()
    {
        if (_talepler is null || _gorusmeler is null) return;

        await _talepler.YukleAsync();
        await _gorusmeler.YukleAsync();
    }

    // ---------------- Uygun ilanları bulma ----------------

    /// <summary>
    /// Seçili talebe uyan ilanları (Talep.Uyuyor) gösterir. Kullanıcı oradan bir ilan
    /// seçerse o ilan için yeni görüşme formu açılır.
    /// </summary>
    private async Task UygunIlanlariBulAsync()
    {
        if (_talepler?.SeciliTalep is not { } talep || _gorusmeler is null)
        {
            Mesajlar.Bilgi(this, "Lütfen uygun ilanları bulmak için bir talep seçin.");
            return;
        }

        List<EmlakListeOgesi> ilanlar;
        _uygunIlanlar.Enabled = false;
        var bekleme = SplashScreenManager.ShowOverlayForm(_talepler);
        try
        {
            ilanlar = await Servisler.Talep.UygunIlanlariBulAsync(talep.Id);
        }
        catch (Exception ex)
        {
            SplashScreenManager.CloseOverlayForm(bekleme);
            bekleme = null;
            Mesajlar.Hata(this, "Uygun ilanlar bulunamadı", ex);
            return;
        }
        finally
        {
            if (bekleme is not null) SplashScreenManager.CloseOverlayForm(bekleme);
            _uygunIlanlar.Enabled = true;
        }

        var ozet = TalepOzeti(talep);
        if (ilanlar.Count == 0)
        {
            Mesajlar.Bilgi(this, $"Bu talebe uyan, yayında ilan bulunamadı.\n\nTalep: {ozet}");
            return;
        }

        int? ilanId;
        using (var form = new UygunIlanlarForm(ozet, ilanlar))
            ilanId = form.ShowDialog(this) == DialogResult.OK ? form.SecilenIlanId : null;

        if (ilanId is { } id)
        {
            _sekmeler.SelectedTabPage = _gorusmeSekmesi;
            await _gorusmeler.IlanIcinYeniAsync(id);
        }
    }

    private static string TalepOzeti(TalepListeOgesi t)
        => string.Join(" · ", new[]
        {
            t.IstenenDurum == "Fark etmez" ? "Satılık veya kiralık" : t.IstenenDurum,
            t.Tur,
            t.FiyatAraligi == "Belirtilmedi" ? "her fiyat" : t.FiyatAraligi,
            t.Konum,
            t.OdaSayisi == "-" ? null : $"{t.OdaSayisi} oda",
            t.MinMetrekare == "-" ? null : $"en az {t.MinMetrekare}"
        }.Where(s => !string.IsNullOrWhiteSpace(s)));

    // ---------------- Kaydet ----------------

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
}

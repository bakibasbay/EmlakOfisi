using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using DevExpress.XtraSplashScreen;
using EmlakOfisi.Business;
using EmlakOfisi.Domain.Entities;
using EmlakOfisi.Domain.Enums;
using EmlakOfisi.Domain.Exceptions;

namespace EmlakOfisi.UI;

/// <summary>
/// Yeni ilan ekleme ve mevcut ilanı düzenleme formu.
/// Ortak alanlar her zaman görünür; türe özgü alanlar (Daire, Müstakil Ev,
/// Arsa, İşyeri) seçilen türe göre açılıp kapanan ayrı gruplardadır.
/// Doğrulama iki katmanlıdır: boş/sıfır kontrolleri DXValidationProvider ile
/// formda, iş kuralları ise Emlak sınıfının setter'larında (kapsülleme) yapılır.
/// Kaydetme akışı ve doğrulama altyapısı KayitFormu atasından gelir.
/// </summary>
public class IlanForm : KayitFormu
{
    private readonly Emlak? _mevcut;

    // Ortak alanlar
    private readonly ComboBoxEdit _tur = new();
    private readonly ImageComboBoxEdit _durum = new();
    private readonly TextEdit _baslik = new();
    private readonly SpinEdit _fiyat = SayiEditoru(0, 100_000_000_000m, "N0", 1000);
    private readonly SpinEdit _metrekare = SayiEditoru(0, 10_000_000m, "#,##0.##", 5);
    private readonly LookUpEdit _danisman = new();
    private readonly DateEdit _yayinTarihi = new();
    private readonly TextEdit _il = new();
    private readonly TextEdit _ilce = new();
    private readonly TextEdit _mahalle = new();
    private readonly MemoEdit _aciklama = new();
    private readonly SimpleButton _aciklamaYaz = new() { Text = "Yapay Zeka ile Açıklama Yaz" };

    /// <summary>Form kapanırsa süren yapay zeka isteği iptal edilir.</summary>
    private readonly CancellationTokenSource _kapaninca = new();

    // Daire
    private readonly SpinEdit _daireOda = SayiEditoru(0, 20);
    private readonly SpinEdit _daireSalon = SayiEditoru(0, 5);
    private readonly SpinEdit _daireKat = SayiEditoru(-3, 80);
    private readonly SpinEdit _daireBinaKat = SayiEditoru(0, 80);
    private readonly SpinEdit _daireBinaYasi = SayiEditoru(0, 200);
    private readonly SpinEdit _daireAidat = SayiEditoru(0, 1_000_000m, "N0", 50);
    private readonly ImageComboBoxEdit _daireIsitma = new();
    private readonly CheckEdit _daireAsansor = new() { Text = "Asansör var" };
    private readonly CheckEdit _daireBalkon = new() { Text = "Balkon var" };

    // Müstakil ev
    private readonly SpinEdit _evOda = SayiEditoru(0, 30);
    private readonly SpinEdit _evKat = SayiEditoru(1, 10);
    private readonly SpinEdit _evArsaAlani = SayiEditoru(0, 10_000_000m, "#,##0.##", 10);
    private readonly ImageComboBoxEdit _evIsitma = new();
    private readonly CheckEdit _evBahce = new() { Text = "Bahçe var" };
    private readonly CheckEdit _evHavuz = new() { Text = "Havuz var" };
    private readonly CheckEdit _evGaraj = new() { Text = "Garaj var" };

    // Arsa
    private readonly ImageComboBoxEdit _arsaImar = new();
    private readonly SpinEdit _arsaKaks = SayiEditoru(0, 20, "0.##", 0.05m);
    private readonly TextEdit _arsaAda = new();
    private readonly TextEdit _arsaParsel = new();
    private readonly CheckEdit _arsaTapu = new() { Text = "Tapu hazır" };

    // İşyeri
    private readonly ComboBoxEdit _isyeriKullanim = new();
    private readonly SpinEdit _isyeriKat = SayiEditoru(1, 100);
    private readonly SpinEdit _isyeriDevir = SayiEditoru(0, 100_000_000_000m, "N0", 1000);
    private readonly CheckEdit _isyeriVitrin = new() { Text = "Vitrin var" };
    private readonly CheckEdit _isyeriKdv = new() { Text = "KDV dahil" };

    /// <summary>Tür adı -> o türün somut sınıfı (ör. "Daire" -> typeof(Daire)).</summary>
    private readonly Dictionary<string, Type> _turTipleri = new();

    /// <summary>Somut sınıf -> o türe özgü alanların bulunduğu layout grubu.</summary>
    private readonly Dictionary<Type, LayoutControlGroup> _turGruplari = new();

    /// <param name="mevcut">Düzenlenecek ilan; null ise yeni ilan oluşturulur.</param>
    public IlanForm(Emlak? mevcut = null)
    {
        _mevcut = mevcut;

        Text = mevcut is null ? "Yeni İlan" : $"İlanı Düzenle — {mevcut.Baslik}";
        Size = new Size(820, 880);
        MinimumSize = new Size(700, 560);

        // Domain'deki property adı -> hatanın gösterileceği editör
        AlanEsle(nameof(Emlak.Baslik), _baslik);
        AlanEsle(nameof(Emlak.Fiyat), _fiyat);
        AlanEsle(nameof(Emlak.Metrekare), _metrekare);
        AlanEsle(nameof(Daire.Kat), _daireKat);
        AlanEsle("EmlakTuru", _tur);

        EditorleriHazirla();
        DuzeniOlustur();
        DogrulamaKurallariniEkle();

        // Her türün kendi varsayılanlarıyla (ör. dairede kombi, müstakilde
        // yerden ısıtma) türe özgü alanları önceden doldur.
        foreach (var tur in EmlakFabrikasi.Turler)
        {
            var ornek = EmlakFabrikasi.Olustur(tur);
            _turTipleri[tur] = ornek.GetType();
            TureOzguAlanlariYaz(ornek);
        }

        if (mevcut is null) YeniIlanVarsayilanlari();
        else FormuDoldur(mevcut);

        TurGruplariniGoster();
        _tur.SelectedIndexChanged += (_, _) => TurGruplariniGoster();

        _aciklamaYaz.Click += async (_, _) => await AciklamaYazAsync();
        FormClosed += (_, _) => _kapaninca.Cancel();
    }

    // ---------------- Editörler ----------------

    private void EditorleriHazirla()
    {
        _tur.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _tur.Properties.Items.AddRange(EmlakFabrikasi.Turler.ToArray());

        EnumMetinleri.Doldur(_durum.Properties, EnumMetinleri.Durum);
        EnumMetinleri.Doldur(_daireIsitma.Properties, EnumMetinleri.Isitma);
        EnumMetinleri.Doldur(_evIsitma.Properties, EnumMetinleri.Isitma);
        EnumMetinleri.Doldur(_arsaImar.Properties, EnumMetinleri.Imar);

        _baslik.Properties.MaxLength = 150;
        _il.Properties.MaxLength = 50;
        _ilce.Properties.MaxLength = 50;
        _mahalle.Properties.MaxLength = 100;
        _aciklama.Properties.MaxLength = 2000;
        _aciklamaYaz.ImageOptions.ImageUri.Uri = "Edit;Size16x16";
        _aciklamaYaz.ToolTip = "Formdaki bilgilerden kısa bir Türkçe ilan açıklaması yazar " +
                               "(tür, başlık, fiyat, alan ve konum dolu olmalıdır).";

        _danisman.Properties.DisplayMember = nameof(Danisman.AdSoyad);
        _danisman.Properties.ValueMember = nameof(Danisman.Id);
        _danisman.Properties.NullText = "Danışman seçin";
        _danisman.Properties.Columns.Add(new LookUpColumnInfo(nameof(Danisman.AdSoyad), "Danışman"));
        _danisman.Properties.Columns.Add(new LookUpColumnInfo(nameof(Danisman.Telefon), "Telefon"));
        _danisman.Properties.SearchMode = SearchMode.AutoFilter;

        _yayinTarihi.Properties.DisplayFormat.FormatType = FormatType.DateTime;
        _yayinTarihi.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";

        _isyeriKullanim.Properties.Items.AddRange(new[] { "Dükkan", "Ofis", "Mağaza", "Depo", "Kafe", "Restoran", "Atölye" });
    }

    // ---------------- Yerleşim (LayoutControl) ----------------

    private void DuzeniOlustur()
    {
        Duzen.BeginUpdate();
        var kok = Duzen.Root;

        var genel = kok.AddGroup("Genel Bilgiler");
        IkiliSatir(genel, "Tür", _tur, "Durum", _durum);
        genel.AddItem("Başlık", _baslik);
        IkiliSatir(genel, "Fiyat (₺)", _fiyat, "Alan (m²)", _metrekare);
        IkiliSatir(genel, "Danışman", _danisman, "Yayın tarihi", _yayinTarihi);

        // Konum ve Açıklama yan yana: form dikeyde kısa kalır.
        var konum = kok.AddGroup("Konum");
        IkiliSatir(konum, "İl", _il, "İlçe", _ilce);
        konum.AddItem("Mahalle", _mahalle);

        var aciklamaGrubu = kok.AddGroup("Açıklama", konum, InsertType.Right);
        var aciklama = aciklamaGrubu.AddItem(string.Empty, _aciklama);
        aciklama.TextVisible = false;
        aciklama.SizeConstraintsType = SizeConstraintsType.Custom;
        aciklama.MinSize = new Size(100, 96); // en az 4-5 satır görünsün
        aciklama.MaxSize = new Size(0, 0);    // 0 = sınırsız: genişlik ve yükseklik serbest

        // Düğme sabit genişlikte, sağa yaslı: solundaki boşluk öğesi kalan genişliği alır.
        var bosluk = new EmptySpaceItem();
        aciklamaGrubu.AddItem(bosluk, aciklama, InsertType.Bottom);
        var aciklamaDugmesi = aciklamaGrubu.AddItem(string.Empty, _aciklamaYaz, bosluk, InsertType.Right);
        aciklamaDugmesi.TextVisible = false;
        aciklamaDugmesi.SizeConstraintsType = SizeConstraintsType.Custom;
        aciklamaDugmesi.MinSize = aciklamaDugmesi.MaxSize = new Size(230, 32);
        bosluk.SizeConstraintsType = SizeConstraintsType.Custom;
        bosluk.MinSize = new Size(1, 32);
        bosluk.MaxSize = new Size(0, 32);

        var daire = kok.AddGroup("Daire Özellikleri");
        IkiliSatir(daire, "Oda sayısı", _daireOda, "Salon sayısı", _daireSalon);
        IkiliSatir(daire, "Bulunduğu kat", _daireKat, "Binanın kat sayısı", _daireBinaKat);
        IkiliSatir(daire, "Bina yaşı", _daireBinaYasi, "Aidat (₺)", _daireAidat);
        IkiliSatir(daire, "Isıtma", _daireIsitma, null, _daireAsansor, _daireBalkon);
        _turGruplari[typeof(Daire)] = daire;

        var ev = kok.AddGroup("Müstakil Ev Özellikleri");
        IkiliSatir(ev, "Oda sayısı", _evOda, "Kat sayısı", _evKat);
        IkiliSatir(ev, "Arsa alanı (m²)", _evArsaAlani, "Isıtma", _evIsitma);
        IkiliSatir(ev, null, _evBahce, null, _evHavuz, _evGaraj);
        _turGruplari[typeof(MustakilEv)] = ev;

        var arsa = kok.AddGroup("Arsa Özellikleri");
        IkiliSatir(arsa, "İmar durumu", _arsaImar, "KAKS (emsal)", _arsaKaks);
        IkiliSatir(arsa, "Ada", _arsaAda, "Parsel", _arsaParsel);
        IkiliSatir(arsa, null, _arsaTapu);
        _turGruplari[typeof(Arsa)] = arsa;

        var isyeri = kok.AddGroup("İşyeri Özellikleri");
        IkiliSatir(isyeri, "Kullanım alanı", _isyeriKullanim, "Kat sayısı", _isyeriKat);
        IkiliSatir(isyeri, "Devir bedeli (₺)", _isyeriDevir, null, _isyeriVitrin, _isyeriKdv);
        _turGruplari[typeof(Isyeri)] = isyeri;

        // Tür grupları gizlenince kalan dikey boşluğu bu öğe doldurur.
        kok.AddItem(new EmptySpaceItem());

        Duzen.EndUpdate();
    }

    private void TurGruplariniGoster()
    {
        _turTipleri.TryGetValue(_tur.Text, out var seciliTip);

        Duzen.BeginUpdate();
        foreach (var (tip, grup) in _turGruplari)
            grup.Visibility = tip == seciliTip ? LayoutVisibility.Always : LayoutVisibility.Never;
        Duzen.EndUpdate();
    }

    // ---------------- Doğrulama ----------------

    private void DogrulamaKurallariniEkle()
    {
        Zorunlu(_tur, "İlan türü seçilmelidir.");
        Zorunlu(_baslik, "İlan başlığı boş olamaz.");
        Zorunlu(_durum, "İlan durumu seçilmelidir.");
        Zorunlu(_danisman, "Sorumlu danışman seçilmelidir.");
        Zorunlu(_yayinTarihi, "Yayın tarihi girilmelidir.");
        Zorunlu(_il, "İl boş olamaz.");
        Zorunlu(_ilce, "İlçe boş olamaz.");
        SifirdanBuyuk(_fiyat, "Fiyat sıfırdan büyük olmalıdır.");
        SifirdanBuyuk(_metrekare, "Metrekare sıfırdan büyük olmalıdır.");
    }

    // ---------------- Veri: form <-> nesne ----------------

    /// <summary>Danışman açılır listesini doldurur (hata olursa atadaki akış gösterir).</summary>
    protected override async Task YukleAsync()
    {
        // Pasif danışmanlar listelenmez; ancak düzenlenen ilanın danışmanı
        // pasif olsa bile seçili kalabilmesi için listeye eklenir.
        var danismanlar = (await Servisler.Danisman.ListeleAsync())
            .Where(d => d.AktifMi || d.Id == _mevcut?.DanismanId)
            .OrderBy(d => d.Ad)
            .ToList();

        _danisman.Properties.DataSource = danismanlar;
    }

    private void YeniIlanVarsayilanlari()
    {
        _tur.SelectedIndex = 0;
        _durum.EditValue = EmlakDurumu.Satilik;
        _yayinTarihi.DateTime = DateTime.Today;
        _il.Text = "Elazığ";
        _ilce.Text = "Merkez";
    }

    private void FormuDoldur(Emlak emlak)
    {
        // TPH'de bir kaydın türünü değiştirmek ayrı bir işlemdir; düzenlemede tür sabit kalır.
        _tur.EditValue = emlak.EmlakTuru;
        _tur.Properties.ReadOnly = true;

        _baslik.Text = emlak.Baslik;
        _fiyat.Value = emlak.Fiyat;
        _metrekare.Value = (decimal)emlak.Metrekare;
        _durum.EditValue = emlak.Durum;
        _danisman.EditValue = emlak.DanismanId;
        _yayinTarihi.DateTime = emlak.YayinTarihi;
        _il.Text = emlak.Il;
        _ilce.Text = emlak.Ilce;
        _mahalle.Text = emlak.Mahalle;
        _aciklama.Text = emlak.Aciklama;

        TureOzguAlanlariYaz(emlak);
    }

    /// <summary>Nesnenin türüne özgü alanlarını ilgili editörlere yazar.</summary>
    private void TureOzguAlanlariYaz(Emlak emlak)
    {
        switch (emlak)
        {
            case Daire d:
                _daireOda.Value = d.OdaSayisi;
                _daireSalon.Value = d.SalonSayisi;
                _daireKat.Value = d.Kat;
                _daireBinaKat.Value = d.BinaKatSayisi;
                _daireBinaYasi.Value = d.BinaYasi;
                _daireAidat.Value = d.Aidat;
                _daireIsitma.EditValue = d.Isitma;
                _daireAsansor.Checked = d.AsansorVarMi;
                _daireBalkon.Checked = d.BalkonVarMi;
                break;

            case MustakilEv m:
                _evOda.Value = m.OdaSayisi;
                _evKat.Value = m.KatSayisi;
                _evArsaAlani.Value = (decimal)m.ArsaAlani;
                _evIsitma.EditValue = m.Isitma;
                _evBahce.Checked = m.BahceVarMi;
                _evHavuz.Checked = m.HavuzVarMi;
                _evGaraj.Checked = m.GarajVarMi;
                break;

            case Arsa a:
                _arsaImar.EditValue = a.Imar;
                _arsaKaks.Value = (decimal)a.KaksOrani;
                _arsaAda.Text = a.Ada;
                _arsaParsel.Text = a.Parsel;
                _arsaTapu.Checked = a.TapuHazirMi;
                break;

            case Isyeri i:
                _isyeriKullanim.Text = i.KullanimAlani;
                _isyeriKat.Value = i.KatSayisi;
                _isyeriDevir.Value = i.DevirBedeli;
                _isyeriVitrin.Checked = i.VitrinVarMi;
                _isyeriKdv.Checked = i.KdvDahilMi;
                break;
        }
    }

    /// <summary>
    /// Form değerlerini nesneye aktarır. Geçersiz bir değer, ilgili property'nin
    /// setter'ında GecersizVeriException fırlatır.
    /// </summary>
    private void FormdanAktar(Emlak emlak)
    {
        emlak.Baslik = _baslik.Text;
        emlak.Fiyat = _fiyat.Value;
        emlak.Metrekare = (double)_metrekare.Value;
        emlak.Durum = (EmlakDurumu)_durum.EditValue;
        emlak.DanismanId = Convert.ToInt32(_danisman.EditValue);
        emlak.Danisman = null; // Güncellemede danışman kaydı da güncellenmeye çalışılmasın.
        emlak.YayinTarihi = _yayinTarihi.DateTime;
        emlak.Il = _il.Text.Trim();
        emlak.Ilce = _ilce.Text.Trim();
        emlak.Mahalle = BosIseNull(_mahalle.Text);
        emlak.Aciklama = BosIseNull(_aciklama.Text);

        switch (emlak)
        {
            case Daire d:
                d.OdaSayisi = (int)_daireOda.Value;
                d.SalonSayisi = (int)_daireSalon.Value;
                d.Kat = (int)_daireKat.Value;
                d.BinaKatSayisi = (int)_daireBinaKat.Value;
                d.BinaYasi = (int)_daireBinaYasi.Value;
                d.Aidat = _daireAidat.Value;
                d.Isitma = (IsitmaTipi)_daireIsitma.EditValue;
                d.AsansorVarMi = _daireAsansor.Checked;
                d.BalkonVarMi = _daireBalkon.Checked;
                break;

            case MustakilEv m:
                m.OdaSayisi = (int)_evOda.Value;
                m.KatSayisi = (int)_evKat.Value;
                m.ArsaAlani = (double)_evArsaAlani.Value;
                m.Isitma = (IsitmaTipi)_evIsitma.EditValue;
                m.BahceVarMi = _evBahce.Checked;
                m.HavuzVarMi = _evHavuz.Checked;
                m.GarajVarMi = _evGaraj.Checked;
                break;

            case Arsa a:
                a.Imar = (ImarDurumu)_arsaImar.EditValue;
                a.KaksOrani = (double)_arsaKaks.Value;
                a.Ada = BosIseNull(_arsaAda.Text);
                a.Parsel = BosIseNull(_arsaParsel.Text);
                a.TapuHazirMi = _arsaTapu.Checked;
                break;

            case Isyeri i:
                i.KullanimAlani = BosIseNull(_isyeriKullanim.Text) ?? "Dükkan";
                i.KatSayisi = (int)_isyeriKat.Value;
                i.DevirBedeli = _isyeriDevir.Value;
                i.VitrinVarMi = _isyeriVitrin.Checked;
                i.KdvDahilMi = _isyeriKdv.Checked;
                break;
        }
    }

    // ---------------- Yapay zeka ile açıklama ----------------

    /// <summary>
    /// Formdaki bilgilerden geçici bir ilan nesnesi kurar (asıl kayıt değişmez),
    /// yapay zekaya açıklama yazdırır ve sonucu Açıklama kutusuna koyar.
    /// </summary>
    private async Task AciklamaYazAsync()
    {
        foreach (var e in new BaseEdit[] { _baslik, _fiyat, _metrekare }) e.ErrorText = string.Empty;

        // Açıklama için gereken alanlar formun kendi kurallarıyla denetlenir (danışman vb. gerekmez).
        var gerekenler = new BaseEdit[] { _tur, _baslik, _fiyat, _metrekare, _il, _ilce };
        var gecersiz = gerekenler.Where(e => !Dogrulayici.Validate(e)).ToList();
        if (gecersiz.Count > 0)
        {
            gecersiz[0].Focus();
            return;
        }

        Emlak taslak;
        try
        {
            taslak = EmlakFabrikasi.Olustur(_tur.Text);
            FormdanAktar(taslak);   // Setter kuralları (ör. başlık en az 5 karakter) burada da çalışır.
            taslak.Aciklama = null; // Eski metin yeniden yazdırılmasın, bilgiler esas alınsın.
        }
        catch (GecersizVeriException ex)
        {
            AlanHatasiGoster(ex);
            return;
        }

        if (!string.IsNullOrWhiteSpace(_aciklama.Text) &&
            !Mesajlar.Onayla(this, "Açıklama kutusundaki mevcut metin, yapay zekanın yazacağı " +
                                   "metinle değiştirilecek.\nDevam edilsin mi?", "Açıklamayı Değiştir"))
            return;

        _aciklamaYaz.Enabled = false;
        IOverlaySplashScreenHandle? bekleme = SplashScreenManager.ShowOverlayForm(_aciklama);
        try
        {
            var metin = await Servisler.YapayZeka.IlanAciklamasiYazAsync(taslak, _kapaninca.Token);
            if (IsDisposed) return;

            _aciklama.Text = metin.Length > _aciklama.Properties.MaxLength
                ? metin[.._aciklama.Properties.MaxLength]
                : metin;
        }
        catch (OperationCanceledException) when (_kapaninca.IsCancellationRequested)
        {
            // Form kapatıldı; sonuç artık gösterilmez.
        }
        catch (Exception ex)
        {
            SplashScreenManager.CloseOverlayForm(bekleme);
            bekleme = null;
            Mesajlar.Hata(this, "Açıklama yazılamadı", ex);
        }
        finally
        {
            if (bekleme is not null) SplashScreenManager.CloseOverlayForm(bekleme);
            if (!IsDisposed) _aciklamaYaz.Enabled = true;
        }
    }

    // ---------------- Kaydet ----------------

    /// <summary>
    /// Doğrulamadan geçen formu kaydeder. Yeni ilanda doğru alt sınıf
    /// (Daire, Arsa vb.) EmlakFabrikasi'ndan gelir.
    /// </summary>
    protected override async Task<int> KaydetCoreAsync()
    {
        var emlak = _mevcut ?? EmlakFabrikasi.Olustur(_tur.Text);
        FormdanAktar(emlak);

        if (_mevcut is null) await Servisler.Emlak.EkleAsync(emlak);
        else await Servisler.Emlak.GuncelleAsync(emlak);

        return emlak.Id;
    }
}

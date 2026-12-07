# Emlak Ofisi Portföy ve Akıllı Arama Otomasyonu

## Dil

- Kullanıcıya her zaman **Türkçe** cevap ver: ara açıklamalar, ilerleme notları, özetler ve
  commit mesajları dahil. Teknik terimler ve kod içindeki isimler (sınıf, metot, dosya adları) olduğu gibi kalır.
- Türkçe metinlerde Türkçe karakterleri (ç, ğ, ı, İ, ö, ş, ü) doğru kullan.

Nesne Tabanlı Programlama dersi dönem projesi (bireysel).
Geliştirici: Muhammed Baki Başbay — GitHub: bakibasbay

## Teknoloji kararları (değiştirme)

- C# / .NET 10, Windows Forms masaüstü uygulaması
- Arayüzde **sadece DevExpress** bileşenleri: XtraForm, GridControl, LayoutControl,
  RibbonControl, DXValidationProvider, ChartControl, TileControl
- Veritabanı: **SQL Server LocalDB** + Entity Framework Core (Code First)
- Bağlantı dizesi ve API anahtarı `appsettings.json` içinde, bu dosya .gitignore'da

## Mimari: 4 katman, bağımlılık tek yöne akar

UI -> Business -> Data -> Domain

- `EmlakOfisi.Domain`   : varlık sınıfları, interface'ler, enum'lar, exception'lar. Başka projeye referans vermez.
- `EmlakOfisi.Data`     : DbContext, EF Core yapılandırması, Migrations, repository implementasyonları
- `EmlakOfisi.Business` : servis sınıfları, iş kuralları, yapay zeka servisi
- `EmlakOfisi.UI`       : DevExpress formları. İçinde iş mantığı veya SQL OLMAZ.

## Kodlama kuralları

- Sınıf, property ve metot isimleri Türkçe, ASCII harflerle: `Emlak`, `OdaSayisi`, `MetrekareFiyati()`
- Türkçe karakter sadece string ve yorumlarda kullanılır, isimlerde kullanılmaz
- Dosya başına bir sınıf, dosya adı sınıf adıyla aynı
- Asenkron metotlar `Async` ile biter ve `Task` döner
- Her dosya UTF-8 BOM ile kaydedilir (Türkçe metinler bozulmasın)

## OOP zorunlulukları — bunlar puanlanıyor, kaldırma

Bu bir OOP dersi projesi. Aşağıdakiler kodda **görünür** olmak zorunda:

1. **Soyut sınıf + kalıtım**: `Emlak` soyut sınıfı -> `Daire`, `MustakilEv`, `Arsa`, `Isyeri`
2. **Çok biçimlilik**: her alt sınıf `MetrekareFiyati()` ve `OzetBilgi()` metodunu kendi uygular
3. **İkinci hiyerarşi**: `Kisi` soyut sınıfı -> `Danisman`, `Musteri`
4. **Arayüz**: `IRaporlanabilir`, `IYapayZekaServisi`
5. **Generic yapı**: `IRepository<T>` ve `EfRepository<T>`
6. **Kapsülleme**: property setter'larında doğrulama yapılır, geçersiz veri atanamaz
7. **Koleksiyonlar**: `List<T>`, `Dictionary<,>`, `IEnumerable<T>`
8. **İstisna yönetimi**: özel exception sınıfları + servis ve UI katmanında try/catch

EF Core'da `Emlak` hiyerarşisi **TPH (Table-Per-Hierarchy)** ile tek tabloya,
`EmlakTipi` discriminator kolonuyla eşlenir. Raporda bu anlatılacak.

## Yasaklar

- Standart WinForms kontrolü kullanma (Button, DataGridView, TextBox) — DevExpress karşılığını kullan
- UI katmanında SQL veya DbContext kullanma, servis üzerinden geç
- API anahtarını, bağlantı dizesini koda gömme
- Hiçbir yere `Console.WriteLine` bırakma

## Çalışma şekli

Her anlamlı adımdan sonra tek bir commit at, mesajı Türkçe ve açıklayıcı olsun.
Örnek: "Domain katmanı: Emlak hiyerarşisi ve IRaporlanabilir eklendi"

Test programları ve LocalDB:
- Test programlarını (deneme uygulamaları, test harness'ları) her zaman düzgün kapat: formu kapat /
  `Application.Exit()` / programın kendi zaman aşımı. İşlem öldürme (kill, `Stop-Process`, `taskkill`) kullanma.
  Sebep: LocalDB'nin `sqlservr.exe` süreci, örneği ilk başlatan istemci sürecin altında açılır; o süreç
  öldürülürse örnek sahipsiz kalır, `sqllocaldb` onu "Stopped" görür ve yeniden başlatamaz.
- Test programları LocalDB örneğini kendileri başlatmasın: `(localdb)\MSSQLLocalDB` yerine çalışan örneğin
  pipe'ına (`Server=np:\\.\pipe\LOCALDB#...\tsql\query`) doğrudan bağlansın (test harness'ı bağlantı dizesini
  argüman olarak alır). Sebep: Claude'un araç ortamında başlatılan süreçlerin altında açılan `sqlservr.exe`,
  araç/tur bitince kapanış kaydı bırakmadan sonlanabiliyor (7 Aralık'ta error.log'da böyle bir kesinti görüldü)
  ve ardından gelen açılış 0x89c5010a ile başarısız oluyor. Örnek kapalıysa kullanıcıdan başlatmasını iste
  ya da araç süreç ağacının dışında başlat (ör. `Invoke-CimMethod Win32_Process Create`).
- İş bitince `sqllocaldb info MSSQLLocalDB` ile LocalDB'nin çalıştığını (State: Running) kontrol et.
  Ayrıca `sqlservr.exe` süreçlerine bak: State "Stopped" iken çalışan bir `sqlservr.exe` varsa örnek sahipsizdir.
- Sahipsiz kalmış bir örnek varsa öldürme: error.log'daki pipe adına (`np:\\.\pipe\LOCALDB#...\tsql\query`)
  bağlanıp T-SQL `SHUTDOWN` ile kapat, sonra `sqllocaldb start MSSQLLocalDB`.
- (7 Aralık gözlemi) Claude'un araç ortamındaki `sqllocaldb info`, sağlıklı çalışan bir örneği de
  "Stopped" (pipe adı boş) gösterebiliyor. "Sahipsiz" kararı vermeden önce aynı komutu Terminal panelinden
  (`run_in_terminal`) çalıştırıp karşılaştır. `Win32_Process Create` ile başlatma da araç ortamından
  "Stopped" göründü. Güvenilir yol: örneği ve test için uygulamayı Terminal panelinden başlatmak
  (`sqllocaldb start MSSQLLocalDB`, `dotnet run --project src/EmlakOfisi.UI --no-build`). Örneği başlatan
  Terminal sekmesini kapatma, örnek o sekmenin süreç ağacında açılıyor.

## Mevcut durum (8 Aralık 2026)

Sunumlar 21 Aralık'ta başlıyor. DevExpress denemesi 6 Ocak 2027'de bitiyor.

Tamamlananlar:
- Domain: Emlak (Daire/MustakilEv/Arsa/Isyeri), Kisi (Danisman/Musteri), Talep, Gorusme,
  IRaporlanabilir, IRepository<T>, exception hiyerarşisi (EmlakOfisiException altında)
- Data: EmlakDbContext, TPH eşlemesi, IEntityTypeConfiguration sınıfları, EfRepository<T>,
  EmlakRepository, IlkKurulum migration'ı, OrnekVeriEkleyici (Elazığ'dan 10 ilan)
- Business: CrudServisi<T> -> EmlakServisi/DanismanServisi/MusteriServisi, IstatistikServisi,
  EmlakListeOgesi, PortfoyOzeti, Servisler (composition root), VeritabaniServisi
- Yapay zeka (Business/YapayZeka): IYapayZekaServisi, OpenAiUyumluYapayZekaServisi (HttpClient,
  Google Gemini), YapayZekaAyarlari, YapayZekaIstemleri, TalepCozumleyici; Domain'de YapayZekaException
  (+ YapayZekaHataTuru). UI: Portföy'de "Yapay Zeka ile Ara" + filtre bilgi çubuğu (AramaFiltresi),
  ilan formunda "Yapay Zeka ile Açıklama Yaz"
- UI: AnaForm (RibbonForm) — Özet / Portföy / Danışmanlar / Müşteriler / Görünüm sayfaları; her veri sayfası
  bir KayitListesi<T>; IlanForm, DanismanForm, MusteriForm (KayitFormu'ndan türer)
- Dashboard: Ribbon'da en baştaki "Özet" sayfası (uygulama bununla ve tam ekran açılır) — OzetPaneli:
  TileControl'de 4 SayacKutusu (Adaptive yerleşim), ChartControl halka (türe göre) + sütun (danışman başına),
  son eklenen 5 ilan grid'i (çift tıklama düzenler). Veriler IstatistikServisi.OzetGetirAsync'ten.
  Sayfaya her dönüşte yeniden yüklenir. Kutu renkleri DXSkinColors.FillColors'tan çözülür, tema değişince
  yeniden uygulanır; yazı rengi WCAG kontrastına göre beyaz/koyu seçilir. Durum renkleri ortak: DurumRenkleri.
- Talep / Görüşme yönetimi (8 Aralık): Business'ta TalepServisi (UygunIlanlariBulAsync) ve GorusmeServisi
  (CrudServisi<T>'den, Dogrula ile iş kuralları: üst fiyat >= alt fiyat, "Teklif verildi" ise teklif zorunlu).
  Talep ve Gorusme setter'ları negatif/sıfır değerleri GecersizVeriException ile reddeder (min > max kontrolü
  setter'da değil serviste, çünkü TalepCozumleyici değerleri yer değiştirerek atıyor).
  UI: TalepListesi/GorusmeListesi (KayitListesi<T>, SadeGorunum), TalepForm, GorusmeForm (ilan LookUpEdit),
  UygunIlanlarForm. KayitListesi'nde KayitlarDegisti olayı ve SeciliId.
- Türkçeleştirme (8 Aralık): UI/Yerellestirme klasörü — TurkceYerellestirme.Uygula() (Program.cs'te) 10 Localizer'ı
  Active yapar: Grid, FilterUIElement (Excel tarzı filtre penceresi), Filtering, FilterPanel, Editor (Localizer,
  XtraMessageBox), Layout, Bar, Dialogs, Chart, DragDrop. Hepsi Dictionary<StringId,string> + base'e düşüş.

Teknik notlar (önemli):
- EF Core paketleri `10.*` sürümüne sabit. EF Core 11 .NET 11 istiyor, `dotnet add package` kullanma,
  sürümü elle yaz.
- DevExpress paketi: `DevExpress.Win.Design` 26.1.* (yerel DevExpress kaynağından)
- Formlar Designer kullanmadan, tamamen kodla yazılıyor (.Designer.cs dosyası yok)
- Repository'ler her işlemde kısa ömürlü DbContext açıyor (Func<EmlakDbContext>)
- UI sadece `Servisler.*` üzerinden çalışır, Data katmanını doğrudan kullanmaz
- Çalıştırma: `dotnet run --project src/EmlakOfisi.UI` (açılışta DevExpress deneme bildirimi çıkar, normal)
- DX1000 derleme uyarısı deneme lisansından gelir, hata değildir
- Tema/palet tercihi `%LocalAppData%\EmlakOfisi\gorunum.json` dosyasında (repo dışında, kullanıcıya özel).
  Silinirse program varsayılan görünümle (WXI, Freshness) açılır.
- Uygulama açıkken `dotnet build` exe kilitli olduğu için kopyalama adımında hata verir; önce uygulamayı kapat.
- Yapay zeka: sağlayıcı Google Gemini, OpenAI uyumlu uç nokta (Bearer anahtar), `appsettings.json` ->
  `YapayZeka` bölümü: `Saglayici` (`gemini`, bilgi amaçlı), `ApiAnahtari` (Google AI Studio anahtarı),
  `Model` (`gemini-3.5-flash-lite`),
  `BaseUrl` (`https://generativelanguage.googleapis.com/v1beta/openai/chat/completions`),
  isteğe bağlı `ZamanAsimiSaniye` (varsayılan 45). Ayarlar her istekte okunur. Anahtar yalnızca büyük harf/alt çizgiden oluşuyorsa yer tutucu sayılır.
  Anahtarı hiçbir dosyaya (appsettings.json hariç), log'a, test raporuna ya da commit'e yazma.
- Talep.IstenenDurum (EmlakDurumu?, yalnızca Satılık/Kiralık; boşsa ikisi de) — TalepIstenenDurum
  migration'ı. Yapay zeka JSON'unda "istenenDurum"; "kiralık daire" yalnızca kiralıkları getirir.
- Model seçimi (7 Aralık 2026, `/v1beta/openai/models` listesi + deneme isteği, ücretsiz katman):
  `gemini-2.5-flash` yeni kullanıcılara kapalı (404); `gemini-3.5-flash` ~45 sn sürüyor (zaman aşımına
  takılıyor); `gemini-3.6/3.7/3.8-flash` ve `gemini-flash-latest` sık sık 503 "high demand" dönüyor.
  `gemini-3.5-flash-lite` ~5 sn, JSON modu sorunsuz. Gemini de ara sıra 503 verebilir: kullanıcıya
  "biraz sonra tekrar deneyin" uyarısı çıkar, tekrar denemek yeterli.
- 503 (yoğunluk) yanıtında servis kullanıcıya göstermeden önce 2 sn arayla 2 kez daha dener
  (toplam 3 istek); yine 503 ise "çok yoğun ... 3 kez denendi" uyarısı. 429, 500 vb. yeniden denenmez.
- Arama istemi akıllı çıkarım yapar: "öğrenci(ye uygun)" -> Kiralık + en fazla 20.000 ₺,
  "geniş/kalabalık aile" -> en az 3 oda, "yatırımlık" -> Satılık. Açık yazılan değer çıkarımdan önce gelir;
  "ucuz", "uygun fiyatlı" gibi belirsiz ifadelerden değer uydurulmaz. Çıkarılan ölçütler bilgi çubuğunda görünür.
- LocalDB otomatik başlatma: açılışta bağlantı hatası (LocalDB/SNI hatası, ör. 0x89c5010a) olursa
  VeritabaniServisi `sqllocaldb start <örnek>` çalıştırıp (Data/LocalDbBaslatici) bir kez daha dener; olmazsa
  VeriErisimException ile anlaşılır mesaj. `sqllocaldb` hata verse de 0 ile çıkar, başarı stderr'in boş
  olmasıyla anlaşılır. Sahipsiz örnekte (`sqlservr.exe` çalışıyor ama State Stopped) `start` da başarısız
  olur; o durumda yukarıdaki SHUTDOWN yöntemi gerekir.
- Gemini geçersiz anahtarda 401 değil 400 ("API key not valid") döner, hata gövdesi dizi olabilir;
  servis bunu da anahtar hatası (YetkiReddedildi) sayar.
- GitHub Models terk edildi: models.github.ai her isteğe (anahtarsız da) GitHub'ın kendi sunucusundan
  "200 text/plain OK" döndü; araya giren bir şey yoktu (sertifika Sectigo). Geri dönülmeyecek.

## Sıradaki işler (bu sırayla)

1. ✅ (tamamlandı) Rötuş: arama panelindeki "Find" düğmesini Türkçeleştir (GridLocalizer), "Tür" ve "Danışman"
   sütunlarının genişliğini düzelt
2. ✅ (tamamlandı) İlan formu (IlanForm, XtraForm + LayoutControl): Yeni İlan ve Düzenle. Seçilen türe göre
   (Daire/MustakilEv/Arsa/Isyeri) ilgili alanlar görünsün. Danışman seçimi LookUpEdit ile.
   DXValidationProvider ile doğrulama. Grid'de çift tıklama da düzenlemeyi açsın.
   - ✅ (tamamlandı) Görünüm: Ribbon'da "Görünüm" sayfası (SkinDropDownButtonItem +
     SkinPaletteDropDownButtonItem), varsayılan WXI "Freshness" paleti (API'de SkinSvgPalette.WXI.Default).
     Durum sütununda koşullu renk (Satılık yeşil, Kiralık mavi, Satıldı/Kiralandı gri, DXSkinColors ile),
     5 milyon ₺ üzeri fiyatlar kalın.
3. Danışman ve Müşteri yönetim ekranları (Ribbon'a yeni sayfalar), Talep ve Görüşme kayıtları
   - ✅ (tamamlandı) Ribbon'da "Danışmanlar" ve "Müşteriler" sayfaları: liste, Yeni / Düzenle / Sil,
     Excel'e aktar. DanismanForm ve MusteriForm (DXValidationProvider + e-posta kuralı, domain hataları
     alanın yanında). İlanı olan danışmanı silmede IsKuraliException uyarı olarak gösterilir.
     Müşteri formunda talepler ve görüşmeler salt okunur sekmelerde görünür.
   - ✅ (tamamlandı) Ortak UI temelleri: KayitListesi<T> (IlanListesi, DanismanListesi, MusteriListesi),
     KayitFormu (Template Method; IlanForm, DanismanForm, MusteriForm), IKayitListesi, Mesajlar.
   - ✅ (tamamlandı) Seçilen tema ve palet kaydedilir (GorunumAyarlari), sonraki açılışta aynı görünüm.
   - ✅ (tamamlandı) Talep ve Görüşme ekleme / düzenleme / silme: müşteri formunun Talepler ve Görüşmeler
     sekmelerinde Ekle / Düzenle / Sil (TalepListesi, GorusmeListesi; TalepForm, GorusmeForm).
     "Uygun İlanları Bul" seçili talebe uyan ilanları UygunIlanlarForm'da gösterir; "Görüşme Planla"
     o ilan için yeni görüşme formunu açar.
4. ✅ (tamamlandı) Dashboard ("Özet" sayfası): TileControl ile 4 sayaç (toplam ilan, satılık, kiralık,
   müşteri; alt yazılarda yayında/kapanan, portföy değeri + ort. m², ortalama kira, aktif talep) +
   ChartControl ile türe göre dağılım (halka) ve danışman başına ilan (sütun) + son eklenen 5 ilan.
   Açık (Freshness) ve koyu (Darkness) palette ekran görüntüsüyle kontrol edildi.
5. ✅ (tamamlandı, gerçek Gemini API ile denendi) Yapay zeka (IYapayZekaServisi, Business katmanında):
   a) ✅ Doğal dil arama: kullanıcı cümlesi -> LLM -> JSON -> Talep nesnesi -> EmlakServisi.TalebeUygunlariBulAsync.
      Portföy sayfasında arama kutusu (Enter da arar), "Yapay Zeka ile Ara", "Filtreyi Temizle";
      grid üstünde uygulanan ölçütleri gösteren bilgi çubuğu.
   b) ✅ İlan açıklaması üretme: ilan formunda "Yapay Zeka ile Açıklama Yaz" (geçici nesne, mevcut metin onayla değişir)
   c) ✅ Hatalar (eksik anahtar, 401/403, 429 kota, 404, 5xx, ağ, zaman aşımı, bozuk yanıt) YapayZekaException ile
      Türkçe uyarı olarak gösterilir, uygulama çökmez.
   ✅ Gerçek API testi (gemini-3.5-flash-lite): "öğrenciye uygun kiralık daire" -> #4, "4 milyon altı 3+1
      daire" -> #3, "yatırımlık arsa" -> #1, #2; ilan #3 için açıklama üretildi.
   ✅ 503 için otomatik yeniden deneme ve akıllı çıkarım (gerçek API: "öğrenciye uygun" -> Kiralık, ≤20.000 ₺, #4;
      "geniş aile için ev" -> oda ≥ 3, 4 ilan; "yatırımlık" -> Satılık, 8 ilan).
   API anahtarı appsettings.json'daki YapayZeka bölümünden okunur (UygulamaAyarlari.Oku)
6. Raporlama (XtraReport veya grid yazdırma), README güncellemesi, ekran görüntüleri

Her adımdan sonra `dotnet build` ile derle, uygulamayı çalıştırıp kontrol et, sonra commit at.

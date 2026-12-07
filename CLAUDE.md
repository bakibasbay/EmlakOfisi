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

## Mevcut durum (7 Aralık 2026)

Sunumlar 21 Aralık'ta başlıyor. DevExpress denemesi 6 Ocak 2027'de bitiyor.

Tamamlananlar:
- Domain: Emlak (Daire/MustakilEv/Arsa/Isyeri), Kisi (Danisman/Musteri), Talep, Gorusme,
  IRaporlanabilir, IRepository<T>, exception hiyerarşisi (EmlakOfisiException altında)
- Data: EmlakDbContext, TPH eşlemesi, IEntityTypeConfiguration sınıfları, EfRepository<T>,
  EmlakRepository, IlkKurulum migration'ı, OrnekVeriEkleyici (Elazığ'dan 10 ilan)
- Business: CrudServisi<T> -> EmlakServisi/DanismanServisi/MusteriServisi, IstatistikServisi,
  EmlakListeOgesi, PortfoyOzeti, Servisler (composition root), VeritabaniServisi
- UI: AnaForm (RibbonForm) — Portföy / Danışmanlar / Müşteriler / Görünüm sayfaları; her veri sayfası
  bir KayitListesi<T>; IlanForm, DanismanForm, MusteriForm (KayitFormu'ndan türer)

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
   - ⏳ Talep ve Görüşme ekleme / düzenleme / silme (şimdilik sadece müşteri formunda görüntüleme var)
4. Dashboard: TileControl ile 4 sayaç (toplam ilan, satılık, kiralık, müşteri) +
   ChartControl ile türe göre dağılım (IstatistikServisi.OzetGetirAsync)
5. Yapay zeka (IYapayZekaServisi, Business katmanında):
   a) Doğal dil arama: kullanıcı cümlesi -> LLM -> JSON -> Talep nesnesi -> EmlakServisi.TalebeUygunlariBulAsync
   b) İlan açıklaması üretme
   API anahtarı appsettings.json'daki YapayZeka bölümünden okunur (UygulamaAyarlari.Oku)
6. Raporlama (XtraReport veya grid yazdırma), README güncellemesi, ekran görüntüleri

Her adımdan sonra `dotnet build` ile derle, uygulamayı çalıştırıp kontrol et, sonra commit at.

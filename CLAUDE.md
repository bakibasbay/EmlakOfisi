# Emlak Ofisi Portföy ve Akıllı Arama Otomasyonu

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
Örnek: "Domain katmani: Emlak hiyerarsisi ve IRaporlanabilir eklendi"

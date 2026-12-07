# Emlak Ofisi Portföy ve Akıllı Arama Otomasyonu

Nesne Tabanlı Programlama dersi dönem projesi — masaüstü emlak ofisi yönetim uygulaması.

Emlak danışmanlarının portföylerini (daire, müstakil ev, arsa, işyeri) yönetmesini,
müşteri taleplerini kaydetmesini ve talebe uygun ilanları bulmasını sağlar.
Yapay zeka desteğiyle doğal dilde arama yapılabilir:
"3+1, 150 m² üzeri, 2 milyon altı daire" gibi bir cümle otomatik filtreye çevrilir.

## Kullanılan teknolojiler

| Katman | Teknoloji |
|---|---|
| Geliştirme ortamı | Visual Studio 2026, C#, .NET 10 |
| Arayüz | Windows Forms + DevExpress (GridControl, LayoutControl, ChartControl) |
| Veritabanı | Microsoft SQL Server Express LocalDB |
| Veri erişimi | Entity Framework Core (Code First, TPH kalıtım eşlemesi) |
| Yapay zeka | LLM API'si (HttpClient ile doğal dil arama ve ilan metni üretimi) |
| Sürüm kontrolü | Git / GitHub |

## Mimari

Katmanlı yapı, bağımlılık tek yöne akar:

```
EmlakOfisi.UI  ->  EmlakOfisi.Business  ->  EmlakOfisi.Data  ->  EmlakOfisi.Domain
```

- **Domain** — varlık sınıfları, soyut sınıflar, interface'ler, enum'lar
- **Data** — DbContext, EF Core yapılandırması, generic repository
- **Business** — iş kuralları, servisler, yapay zeka entegrasyonu
- **UI** — DevExpress formları

## Kurulum ve çalıştırma

1. Depoyu klonlayın:
   ```
   git clone https://github.com/bakibasbay/EmlakOfisi.git
   ```
2. `appsettings.ornek.json` dosyasını `appsettings.json` olarak kopyalayın ve
   yapay zeka API anahtarınızı yazın. Veritabanı (EmlakOfisiDb) ilk çalıştırmada otomatik oluşturulur ve örnek verilerle doldurulur.
3. Veritabanını oluşturun:
   ```
   dotnet ef database update --project src/EmlakOfisi.Data --startup-project src/EmlakOfisi.UI
   ```
4. `EmlakOfisi.sln` dosyasını Visual Studio 2026 ile açıp `EmlakOfisi.UI` projesini başlatın.

> DevExpress bileşenleri gereklidir. 30 günlük ücretsiz deneme sürümü
> devexpress.com/products/try adresinden edinilebilir.

## Veritabanı tasarımı

| Tablo | Açıklama | İlişki |
|---|---|---|
| `Danismanlar` | Emlak danışmanları | 1 danışman → N emlak |
| `Emlaklar` | Portföydeki ilanlar (TPH: Daire / MustakilEv / Arsa / Isyeri) | 1 emlak → N görüşme |
| `Musteriler` | Alıcı ve kiracı adayları | 1 müşteri → N talep |
| `Talepler` | Müşterilerin arama kriterleri | eşleştirmede kullanılır |
| `Gorusmeler` | Müşteri–emlak görüşme kayıtları | müşteri ve emlağı bağlar |

## Geliştirici

Muhammed Baki Başbay — 250541016

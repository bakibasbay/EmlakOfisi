using EmlakOfisi.Business;
using EmlakOfisi.Business.Modeller;
using EmlakOfisi.Domain.Exceptions;

namespace EmlakOfisi.UI;

/// <summary>
/// Müşteri formundaki "Talepler" sekmesinin listesi. Ekle / Düzenle / Sil, çift tıklama,
/// silme onayı ve hata gösterimi KayitListesi atasından gelir; burada yalnızca
/// talebe özgü kısımlar yazılır.
/// </summary>
public class TalepListesi : KayitListesi<TalepListeOgesi>
{
    private readonly int _musteriId;

    public TalepListesi(int musteriId)
    {
        _musteriId = musteriId;
        SadeGorunum();
    }

    public override string KayitAdi => "talep";
    protected override string DisaAktarimAdi => "Talepler";

    /// <summary>Seçili satır (Uygun İlanları Bul penceresinin başlığında özet olarak kullanılır).</summary>
    public TalepListeOgesi? SeciliTalep => Secili;

    protected override Task<List<TalepListeOgesi>> VerileriGetirAsync()
        => Servisler.Musteri.TalepleriGetirAsync(_musteriId);

    protected override int IdAl(TalepListeOgesi oge) => oge.Id;

    protected override async Task<int?> FormAcAsync(TalepListeOgesi? secili)
    {
        if (secili is null)
            return FormuGoster(new TalepForm(_musteriId));

        var talep = await Servisler.Talep.GetirAsync(secili.Id)
                    ?? throw new KayitBulunamadiException(KayitAdi, secili.Id);
        return FormuGoster(new TalepForm(_musteriId, talep));
    }

    protected override string SilmeOnayMetni(TalepListeOgesi oge)
        => $"Seçili talep ({oge.IstenenDurum}, {oge.Tur}, {oge.FiyatAraligi}) silinecek.\nEmin misiniz?";

    protected override Task KaydiSilAsync(TalepListeOgesi oge) => Servisler.Talep.SilAsync(oge.Id);

    protected override void SutunlariDuzenle()
    {
        Sutun("IstenenDurum", "Satılık/Kiralık", sira: 0);
        Sutun("Tur", "İstenen Tür", sira: 1);
        Sutun("FiyatAraligi", "Fiyat Aralığı", sira: 2);
        Sutun("Konum", "Konum", sira: 3);
        Sutun("OdaSayisi", "Oda", sira: 4);
        Sutun("MinMetrekare", "En Az Alan", sira: 5);
        Sutun("Durum", "Durum", sira: 6);
        Sutun("OlusturmaTarihi", "Oluşturma", "dd.MM.yyyy", 7);
        View.BestFitColumns();
    }
}

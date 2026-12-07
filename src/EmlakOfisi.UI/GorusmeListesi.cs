using EmlakOfisi.Business;
using EmlakOfisi.Business.Modeller;
using EmlakOfisi.Domain.Exceptions;

namespace EmlakOfisi.UI;

/// <summary>
/// Müşteri formundaki "Görüşmeler" sekmesinin listesi (KayitListesi'nden türer).
/// Ayrıca "Uygun İlanları Bul" penceresinden seçilen ilan için görüşme planlamayı sağlar.
/// </summary>
public class GorusmeListesi : KayitListesi<GorusmeListeOgesi>
{
    private readonly int _musteriId;

    public GorusmeListesi(int musteriId)
    {
        _musteriId = musteriId;
        SadeGorunum();
    }

    public override string KayitAdi => "görüşme";
    protected override string DisaAktarimAdi => "Gorusmeler";

    protected override Task<List<GorusmeListeOgesi>> VerileriGetirAsync()
        => Servisler.Musteri.GorusmeleriGetirAsync(_musteriId);

    protected override int IdAl(GorusmeListeOgesi oge) => oge.Id;

    protected override async Task<int?> FormAcAsync(GorusmeListeOgesi? secili)
    {
        if (secili is null)
            return FormuGoster(new GorusmeForm(_musteriId));

        var gorusme = await Servisler.Gorusme.GetirAsync(secili.Id)
                      ?? throw new KayitBulunamadiException(KayitAdi, secili.Id);
        return FormuGoster(new GorusmeForm(_musteriId, gorusme));
    }

    /// <summary>Verilen ilan önceden seçili olarak yeni görüşme formunu açar.</summary>
    public async Task IlanIcinYeniAsync(int emlakId)
    {
        try
        {
            if (FormuGoster(new GorusmeForm(_musteriId, onSeciliIlanId: emlakId)) is { } id)
                await DegisiklikSonrasiYukleAsync(id);
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(FindForm(), "Görüşme formu açılamadı", ex);
        }
    }

    protected override string SilmeOnayMetni(GorusmeListeOgesi oge)
        => $"{oge.Tarih:dd.MM.yyyy} tarihli \"{oge.Ilan}\" görüşmesi silinecek.\nEmin misiniz?";

    protected override Task KaydiSilAsync(GorusmeListeOgesi oge) => Servisler.Gorusme.SilAsync(oge.Id);

    protected override void SutunlariDuzenle()
    {
        Sutun("Tarih", "Tarih", "dd.MM.yyyy HH:mm", 0);
        Sutun("Ilan", "İlan", sira: 1);
        Sutun("Sonuc", "Sonuç", sira: 2);
        Sutun("VerilenTeklif", "Teklif (₺)", "N0", 3);
        Sutun("Notlar", "Notlar", sira: 4);
        View.BestFitColumns();
    }
}

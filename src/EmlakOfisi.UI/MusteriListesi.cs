using EmlakOfisi.Business;
using EmlakOfisi.Business.Modeller;
using EmlakOfisi.Domain.Exceptions;

namespace EmlakOfisi.UI;

/// <summary>Müşteriler sayfasındaki liste.</summary>
public class MusteriListesi : KayitListesi<MusteriListeOgesi>
{
    public override string KayitAdi => "müşteri";
    protected override string DisaAktarimAdi => "Musteriler";

    protected override Task<List<MusteriListeOgesi>> VerileriGetirAsync()
        => Servisler.Musteri.ListeOgeleriniGetirAsync();

    protected override int IdAl(MusteriListeOgesi oge) => oge.Id;

    protected override async Task<int?> FormAcAsync(MusteriListeOgesi? secili)
    {
        if (secili is null)
            return FormuGoster(new MusteriForm());

        var musteri = await Servisler.Musteri.GetirAsync(secili.Id)
                      ?? throw new KayitBulunamadiException(KayitAdi, secili.Id);

        // Talep ve görüşmeler formda anında kaydedilir: müşteri formu İptal ile kapansa
        // bile sayıları değiştiyse liste yenilenmelidir.
        var form = new MusteriForm(musteri);
        var kaydedilen = FormuGoster(form);
        return kaydedilen ?? (form.AltKayitlarDegisti ? secili.Id : null);
    }

    protected override string SilmeOnayMetni(MusteriListeOgesi oge)
        => $"\"{oge.AdSoyad}\" adlı müşteri, {oge.TalepSayisi} talebi ve {oge.GorusmeSayisi} görüşme kaydıyla birlikte silinecek.\nEmin misiniz?";

    protected override Task KaydiSilAsync(MusteriListeOgesi oge) => Servisler.Musteri.SilAsync(oge.Id);

    protected override void SutunlariDuzenle()
    {
        Sutun("AdSoyad", "Ad Soyad", sira: 0);
        Sutun("Telefon", "Telefon", sira: 1);
        Sutun("Eposta", "E-posta", sira: 2);
        Sutun("ButceMin", "Bütçe Alt (₺)", "N0", 3);
        Sutun("ButceMax", "Bütçe Üst (₺)", "N0", 4);
        Sutun("TalepSayisi", "Talep", sira: 5);
        Sutun("GorusmeSayisi", "Görüşme", sira: 6);
        Sutun("KayitTarihi", "Kayıt Tarihi", "dd.MM.yyyy", 7);
        View.BestFitColumns();
    }
}

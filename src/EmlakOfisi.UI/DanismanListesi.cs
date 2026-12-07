using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using EmlakOfisi.Business;
using EmlakOfisi.Business.Modeller;
using EmlakOfisi.Domain.Exceptions;

namespace EmlakOfisi.UI;

/// <summary>Danışmanlar sayfasındaki liste.</summary>
public class DanismanListesi : KayitListesi<DanismanListeOgesi>
{
    public override string KayitAdi => "danışman";
    protected override string DisaAktarimAdi => "Danismanlar";

    protected override Task<List<DanismanListeOgesi>> VerileriGetirAsync()
        => Servisler.Danisman.ListeOgeleriniGetirAsync();

    protected override int IdAl(DanismanListeOgesi oge) => oge.Id;

    protected override async Task<int?> FormAcAsync(DanismanListeOgesi? secili)
    {
        if (secili is null)
            return FormuGoster(new DanismanForm());

        var danisman = await Servisler.Danisman.GetirAsync(secili.Id)
                       ?? throw new KayitBulunamadiException(KayitAdi, secili.Id);
        return FormuGoster(new DanismanForm(danisman));
    }

    protected override string SilmeOnayMetni(DanismanListeOgesi oge)
        => $"\"{oge.AdSoyad}\" adlı danışman silinecek.\nEmin misiniz?";

    /// <summary>
    /// İlanı olan danışmanı silmeye çalışınca servis IsKuraliException fırlatır;
    /// atadaki SilAsync bunu yakalayıp kuralın mesajını uyarı olarak gösterir.
    /// </summary>
    protected override Task KaydiSilAsync(DanismanListeOgesi oge) => Servisler.Danisman.SilAsync(oge.Id);

    protected override void SutunlariDuzenle()
    {
        Sutun("AdSoyad", "Ad Soyad", sira: 0);
        Sutun("Telefon", "Telefon", sira: 1);
        Sutun("Eposta", "E-posta", sira: 2);
        Sutun("KomisyonOrani", "Komisyon (%)", "0.##", 3);
        Sutun("IlanSayisi", "İlan Sayısı", sira: 4);
        Sutun("IseBaslamaTarihi", "İşe Başlama", "dd.MM.yyyy", 5);
        Sutun("Durum", "Durum", sira: 6);
        View.BestFitColumns();

        // Pasif danışmanlar gri yazılır.
        if (View.Columns["Durum"] is { } durum)
        {
            var kural = new FormatConditionRuleValue { Condition = FormatCondition.Equal, Value1 = "Pasif" };
            kural.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;
            kural.Appearance.Options.UseForeColor = true;
            View.FormatRules.Add(new GridFormatRule { Name = "Pasif", Column = durum, Rule = kural, ApplyToRow = true });
        }
    }
}

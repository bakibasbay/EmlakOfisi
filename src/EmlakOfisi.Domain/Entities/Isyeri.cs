namespace EmlakOfisi.Domain.Entities;

/// <summary>Dükkân, ofis veya depo niteliğindeki ticari taşınmaz.</summary>
public class Isyeri : Emlak
{
    public string KullanimAlani { get; set; } = "Dükkan";
    public bool VitrinVarMi { get; set; }
    public int KatSayisi { get; set; } = 1;

    /// <summary>İşletme devri varsa istenen devir bedeli.</summary>
    public decimal DevirBedeli { get; set; }

    public bool KdvDahilMi { get; set; }

    public override string EmlakTuru => "İşyeri";

    /// <summary>
    /// İşyerinde alıcının gerçek maliyeti fiyat ile devir bedelinin toplamıdır,
    /// metrekare fiyatı bu toplam üzerinden hesaplanır.
    /// </summary>
    public override decimal MetrekareFiyati()
        => (Fiyat + DevirBedeli) / (decimal)Metrekare;

    public override string OzetBilgi()
        => $"{KullanimAlani}, {Metrekare:N0} m²"
           + (VitrinVarMi ? ", vitrinli" : string.Empty)
           + (DevirBedeli > 0 ? $", devir {DevirBedeli:N0} TL" : string.Empty);
}

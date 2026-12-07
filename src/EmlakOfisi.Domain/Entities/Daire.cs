using EmlakOfisi.Domain.Enums;
using EmlakOfisi.Domain.Exceptions;

namespace EmlakOfisi.Domain.Entities;

/// <summary>Apartman dairesi.</summary>
public class Daire : Emlak
{
    private int _kat;

    public int OdaSayisi { get; set; } = 1;
    public int SalonSayisi { get; set; } = 1;

    public int Kat
    {
        get => _kat;
        set
        {
            if (value < -3 || value > 80)
                throw new GecersizVeriException(nameof(Kat), "Kat bilgisi geçersiz.");
            _kat = value;
        }
    }

    public int BinaKatSayisi { get; set; }
    public decimal Aidat { get; set; }
    public IsitmaTipi Isitma { get; set; } = IsitmaTipi.Kombi;
    public bool AsansorVarMi { get; set; }
    public bool BalkonVarMi { get; set; }
    public int BinaYasi { get; set; }

    public override string EmlakTuru => "Daire";

    /// <summary>Dairede metrekare fiyatı doğrudan net alana bölünür.</summary>
    public override decimal MetrekareFiyati()
        => Fiyat / (decimal)Metrekare;

    public override string OzetBilgi()
        => $"{OdaSayisi}+{SalonSayisi}, {Metrekare:N0} m², {Kat}. kat";
}

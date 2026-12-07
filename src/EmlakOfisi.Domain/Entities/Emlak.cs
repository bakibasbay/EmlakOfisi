using EmlakOfisi.Domain.Enums;
using EmlakOfisi.Domain.Exceptions;
using EmlakOfisi.Domain.Interfaces;

namespace EmlakOfisi.Domain.Entities;

/// <summary>
/// Portföydeki her türlü taşınmazın ortak atası.
/// Alt sınıflar: Daire, MustakilEv, Arsa, Isyeri.
/// EF Core tarafında TPH (Table-Per-Hierarchy) ile tek tabloya,
/// "EmlakTipi" discriminator kolonuyla eşlenir.
/// </summary>
public abstract class Emlak : IRaporlanabilir
{
    private string _baslik = string.Empty;
    private decimal _fiyat;
    private double _metrekare;

    public int Id { get; set; }

    public string Baslik
    {
        get => _baslik;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizVeriException(nameof(Baslik), "İlan başlığı boş olamaz.");
            if (value.Trim().Length < 5)
                throw new GecersizVeriException(nameof(Baslik),
                    "İlan başlığı en az 5 karakter olmalıdır.");
            _baslik = value.Trim();
        }
    }

    public decimal Fiyat
    {
        get => _fiyat;
        set
        {
            if (value <= 0)
                throw new GecersizVeriException(nameof(Fiyat), "Fiyat sıfırdan büyük olmalıdır.");
            _fiyat = value;
        }
    }

    public double Metrekare
    {
        get => _metrekare;
        set
        {
            if (value <= 0)
                throw new GecersizVeriException(nameof(Metrekare),
                    "Metrekare sıfırdan büyük olmalıdır.");
            _metrekare = value;
        }
    }

    public string Il { get; set; } = string.Empty;
    public string Ilce { get; set; } = string.Empty;
    public string? Mahalle { get; set; }
    public string? Aciklama { get; set; }

    public EmlakDurumu Durum { get; set; } = EmlakDurumu.Satilik;
    public DateTime YayinTarihi { get; set; } = DateTime.Now;

    /// <summary>Sorumlu danışman (N emlak → 1 danışman).</summary>
    public int DanismanId { get; set; }
    public Danisman? Danisman { get; set; }

    public ICollection<Gorusme> Gorusmeler { get; set; } = new List<Gorusme>();

    /// <summary>Kullanıcıya gösterilen tür etiketi. Her alt sınıf kendi değerini verir.</summary>
    public abstract string EmlakTuru { get; }

    /// <summary>
    /// Metrekare başına fiyat. Her emlak türü bunu farklı hesaplar:
    /// arsa payı, devir bedeli gibi etkenler türe göre değişir.
    /// Çok biçimliliğin projedeki en net örneği.
    /// </summary>
    public abstract decimal MetrekareFiyati();

    /// <summary>Listelerde gösterilen kısa tanım.</summary>
    public abstract string OzetBilgi();

    public virtual string RaporSatiri()
        => $"{EmlakTuru} | {OzetBilgi()} | {Ilce}/{Il} | {Fiyat:N0} TL | {MetrekareFiyati():N0} TL/m²";

    public bool SatistaMi()
        => Durum is EmlakDurumu.Satilik or EmlakDurumu.Kiralik;
}

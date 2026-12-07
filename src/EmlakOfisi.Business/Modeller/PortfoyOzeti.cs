namespace EmlakOfisi.Business.Modeller;

/// <summary>Özet (dashboard) sayfasındaki sayaç kutuları, grafikler ve son ilanlar için bilgiler.</summary>
public sealed class PortfoyOzeti
{
    public int ToplamIlan { get; init; }
    public int SatilikSayisi { get; init; }
    public int KiralikSayisi { get; init; }
    public int MusteriSayisi { get; init; }

    /// <summary>Satılık veya kiralık olarak yayında olan ilanlar.</summary>
    public int YayindakiIlan { get; init; }

    /// <summary>Satılmış veya kiralanmış (kapanmış) ilanlar.</summary>
    public int KapananIlan { get; init; }

    public decimal SatilikPortfoyDegeri { get; init; }

    /// <summary>Satılık ilanların m² fiyatı ortalaması (her tür kendi hesabıyla).</summary>
    public decimal OrtalamaMetrekareFiyati { get; init; }

    /// <summary>Kiralık ilanların ortalama aylık kirası.</summary>
    public decimal OrtalamaKira { get; init; }

    /// <summary>Müşterilerin hâlâ açık (aktif) talepleri.</summary>
    public int AktifTalepSayisi { get; init; }

    /// <summary>Tür adı -> ilan sayısı (pasta grafiği).</summary>
    public Dictionary<string, int> TureGoreDagilim { get; init; } = new();

    /// <summary>Danışman adı -> sorumlu olduğu ilan sayısı (sütun grafiği).</summary>
    public Dictionary<string, int> DanismanaGoreDagilim { get; init; } = new();

    /// <summary>En son eklenen ilanlar, yeniden eskiye.</summary>
    public List<EmlakListeOgesi> SonIlanlar { get; init; } = new();
}

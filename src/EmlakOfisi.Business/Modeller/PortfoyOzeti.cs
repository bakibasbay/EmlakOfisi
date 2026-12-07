namespace EmlakOfisi.Business.Modeller;

/// <summary>Dashboard'daki sayaç kutuları ve grafik için özet bilgiler.</summary>
public sealed class PortfoyOzeti
{
    public int ToplamIlan { get; init; }
    public int SatilikSayisi { get; init; }
    public int KiralikSayisi { get; init; }
    public int MusteriSayisi { get; init; }
    public decimal SatilikPortfoyDegeri { get; init; }
    public decimal OrtalamaMetrekareFiyati { get; init; }
    public Dictionary<string, int> TureGoreDagilim { get; init; } = new();
}

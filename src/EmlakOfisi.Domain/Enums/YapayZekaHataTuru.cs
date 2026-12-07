namespace EmlakOfisi.Domain.Enums;

/// <summary>Yapay zeka çağrısının neden başarısız olduğunu sınıflandırır.</summary>
public enum YapayZekaHataTuru
{
    AnahtarEksik = 1,
    AyarHatali = 2,
    YetkiReddedildi = 3,
    KotaAsildi = 4,
    IstekReddedildi = 5,
    SunucuHatasi = 6,
    AgHatasi = 7,
    ZamanAsimi = 8,
    GecersizYanit = 9
}

namespace EmlakOfisi.UI;

/// <summary>
/// Ana formun Ribbon düğmelerinin konuştuğu ortak sözleşme.
/// İlan, danışman ve müşteri listeleri bu arayüzü uygular; ana form
/// hangi listenin açık olduğunu bilmeden aynı komutları gönderir.
/// </summary>
public interface IKayitListesi
{
    /// <summary>Küçük harfle kayıt adı: "ilan", "danışman", "müşteri".</summary>
    string KayitAdi { get; }

    int KayitSayisi { get; }

    event EventHandler? KayitSayisiDegisti;

    Task YukleAsync(int? odaklanacakId = null);
    Task YeniAsync();
    Task DuzenleAsync();
    Task SilAsync();
    void ExceleAktar();
}

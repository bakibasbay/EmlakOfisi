using EmlakOfisi.Domain.Entities;

namespace EmlakOfisi.Business;

/// <summary>
/// Uygulamanın yapay zekadan beklediği iki iş. UI ve diğer servisler yalnızca
/// bu arayüzü bilir; hangi sağlayıcının (Google Gemini, OpenAI vb.) kullanıldığı
/// uygulama sınıfının ayrıntısıdır. Testlerde sahte bir uygulama verilebilir.
/// Hata durumlarında Türkçe mesajlı YapayZekaException fırlatılır.
/// </summary>
public interface IYapayZekaServisi
{
    /// <summary>appsettings.json'da kullanılabilir bir API anahtarı var mı (çağrı yapmadan).</summary>
    bool AnahtarTanimliMi { get; }

    /// <summary>
    /// "3+1, 4 milyon altı, Elazığ merkezde daire" gibi bir cümleyi
    /// arama ölçütlerine (Talep nesnesine) çevirir.
    /// </summary>
    Task<Talep> TalebeDonusturAsync(string cumle, CancellationToken iptal = default);

    /// <summary>İlanın bilgilerinden kısa, Türkçe bir ilan açıklaması yazar.</summary>
    Task<string> IlanAciklamasiYazAsync(Emlak emlak, CancellationToken iptal = default);
}

namespace EmlakOfisi.Domain.Interfaces;

/// <summary>
/// Raporlarda ve dışa aktarmada tek satır metin olarak gösterilebilen nesneler.
/// Farklı sınıf hiyerarşileri (Emlak, Kisi) bu arayüzü ortak olarak uygular.
/// </summary>
public interface IRaporlanabilir
{
    /// <summary>Rapor ve listelerde gösterilecek tek satırlık özet.</summary>
    string RaporSatiri();
}

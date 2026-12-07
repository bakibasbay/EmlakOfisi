namespace EmlakOfisi.Domain.Interfaces;

/// <summary>
/// Generic veri erişim sözleşmesi. Her varlık için ayrı repository
/// yazmak yerine tek bir generic yapı kullanılır.
/// </summary>
/// <typeparam name="T">Veritabanında saklanan varlık tipi.</typeparam>
public interface IRepository<T> where T : class
{
    Task<List<T>> TumunuGetirAsync();
    Task<T?> IdIleGetirAsync(int id);
    Task EkleAsync(T varlik);
    Task GuncelleAsync(T varlik);
    Task SilAsync(int id);
    Task<int> SayAsync();
}

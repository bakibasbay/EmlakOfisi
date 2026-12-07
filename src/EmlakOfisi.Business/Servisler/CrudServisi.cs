using EmlakOfisi.Domain.Interfaces;

namespace EmlakOfisi.Business;

/// <summary>
/// Tüm servislerin ortak atası. Ekle/listele/güncelle/sil işlemlerini
/// repository üzerinden yapar. Alt sınıflar Dogrula() metodunu ezerek
/// kendi iş kurallarını ekler (Template Method yaklaşımı).
/// </summary>
public class CrudServisi<T> where T : class
{
    protected readonly IRepository<T> Repository;

    public CrudServisi(IRepository<T> repository)
    {
        Repository = repository;
    }

    public virtual Task<List<T>> ListeleAsync() => Repository.TumunuGetirAsync();

    public virtual Task<T?> GetirAsync(int id) => Repository.IdIleGetirAsync(id);

    public virtual async Task EkleAsync(T varlik)
    {
        Dogrula(varlik);
        await Repository.EkleAsync(varlik);
    }

    public virtual async Task GuncelleAsync(T varlik)
    {
        Dogrula(varlik);
        await Repository.GuncelleAsync(varlik);
    }

    public virtual Task SilAsync(int id) => Repository.SilAsync(id);

    public Task<int> SayAsync() => Repository.SayAsync();

    /// <summary>Kaydetmeden önce çalışan iş kuralı kontrolü. Varsayılanı boştur.</summary>
    protected virtual void Dogrula(T varlik) { }
}

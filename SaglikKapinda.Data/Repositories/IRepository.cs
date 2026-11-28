using System.Linq.Expressions;

namespace SaglikKapinda.Data.Repositories;

/// <summary>Generic repository arayüzü (interface + generic yapı).</summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<List<T>> GetAllAsync();
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
    Task<int> SaveAsync();
}

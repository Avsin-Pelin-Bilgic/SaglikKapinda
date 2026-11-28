using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace SaglikKapinda.Data.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly SaglikKapindaDbContext Context;
    protected readonly DbSet<T> Set;

    public Repository(SaglikKapindaDbContext context)
    {
        Context = context;
        Set = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id) => await Set.FindAsync(id);
    public async Task<List<T>> GetAllAsync() => await Set.ToListAsync();
    public async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate) => await Set.Where(predicate).ToListAsync();
    public async Task AddAsync(T entity) => await Set.AddAsync(entity);
    public void Update(T entity) => Set.Update(entity);
    public void Remove(T entity) => Set.Remove(entity);
    public async Task<int> SaveAsync() => await Context.SaveChangesAsync();
}

using MovieApi.Core.Common;
using MovieApi.Services.Contracts.Persistence;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace MovieApi.Data;

public class GenericRepository<T, TId>(AppDbContext context) : IGenericRepository<T, TId>
    where T : BaseEntity<TId>
    where TId : struct
{
    protected readonly AppDbContext Context = context;
    private readonly DbSet<T> _dbSet = context.Set<T>();

    public Task<bool> AnyAsync(TId id) => _dbSet.AnyAsync(entity => entity.Id.Equals(id));
    public IQueryable<T> GetAll() => _dbSet.AsNoTracking();
    public IQueryable<T> Where(Expression<Func<T, bool>> predicate) => _dbSet.Where(predicate).AsNoTracking();
    public ValueTask<T?> GetByIdAsync(TId id) => _dbSet.FindAsync(id);

    public async ValueTask AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Update(T entity) => _dbSet.Update(entity);
    public void Delete(T entity) => _dbSet.Remove(entity);
}


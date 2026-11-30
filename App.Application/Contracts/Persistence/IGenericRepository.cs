using App.Domain.Common;
using System.Linq.Expressions;

namespace App.Application.Contracts.Persistence;

public interface IGenericRepository<T, TId> where T : BaseEntity<TId> where TId : struct
{
    Task<bool> AnyAsync(TId id);
    IQueryable<T> GetAll();
    IQueryable<T> Where(Expression<Func<T, bool>> predicate);
    ValueTask<T?> GetByIdAsync(TId id);
    ValueTask AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
}


using MovieApi.Core.DomainContracts;
namespace MovieApi.Data;

public class UnitOfWork(AppDbContext context) : IUnitWork
{
    public Task<int> SaveChangesAsync() => context.SaveChangesAsync();
}


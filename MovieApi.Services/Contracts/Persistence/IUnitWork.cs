namespace MovieApi.Services.Contracts.Persistence;

public interface IUnitWork
{
    Task<int> SaveChangesAsync();
}


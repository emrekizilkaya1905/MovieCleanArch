namespace MovieApi.Core.DomainContracts;

public interface IUnitWork
{
    Task<int> SaveChangesAsync();
}


using MovieApi.Core.Entities;
namespace MovieApi.Core.DomainContracts;
public interface IActorRepository : IGenericRepository<Actor, int>
{
    Task<List<Actor>> GetAllListAsync();
}
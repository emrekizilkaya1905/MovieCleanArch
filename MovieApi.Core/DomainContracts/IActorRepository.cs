using MovieApi.Core.Common;
using MovieApi.Core.Entities;
namespace MovieApi.Core.DomainContracts;
public interface IActorRepository : IGenericRepository<Actor, int>
{
    Task<PagedResult<Actor>> GetAllListAsync(PagingQuery query);
}
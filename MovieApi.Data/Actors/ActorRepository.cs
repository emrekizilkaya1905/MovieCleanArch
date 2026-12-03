using MovieApi.Core.Common;
using MovieApi.Data.Extensions;
using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Entities;
namespace MovieApi.Data.Actors;
public class ActorRepository(AppDbContext context) : GenericRepository<Actor, int>(context), IActorRepository
{
    public Task<PagedResult<Actor>> GetAllListAsync(PagingQuery query) => GetAll().OrderBy(actor => actor.Id).ToPagedResultAsync(query);
}
using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Entities;
namespace MovieApi.Data.Actors;
public class ActorRepository(AppDbContext context) : GenericRepository<Actor, int>(context), IActorRepository
{
    public Task<List<Actor>> GetAllListAsync() => GetAll().OrderBy(actor => actor.Id).ToListAsync();
}
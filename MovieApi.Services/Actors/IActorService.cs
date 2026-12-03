using MovieApi.Services.Actors.AddToMovie;
using MovieApi.Services.Actors.Create;
using MovieApi.Services.Actors.Update;

namespace MovieApi.Services.Actors;

public interface IActorService
{
    Task<ServiceResult<List<ActorDto>>> GetAllListAsync();
    Task<ServiceResult<ActorDto>> GetByIdAsync(int id);
    Task<ServiceResult<ActorDto>> CreateAsync(ActorCreateDto request);
    Task<ServiceResult> UpdateAsync(int id, ActorUpdateDto request);
    Task<ServiceResult> AddToMovieAsync(int movieId, int actorId, AddActorToMovieDto request);
}



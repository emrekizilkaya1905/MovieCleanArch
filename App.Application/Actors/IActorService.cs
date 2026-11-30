using App.Application.Actors.AddToMovie;
using App.Application.Actors.Create;
using App.Application.Actors.Update;

namespace App.Application.Actors;

public interface IActorService
{
    Task<ServiceResult<List<ActorDto>>> GetAllListAsync();
    Task<ServiceResult<ActorDto>> GetByIdAsync(int id);
    Task<ServiceResult<ActorDto>> CreateAsync(ActorCreateDto request);
    Task<ServiceResult> UpdateAsync(int id, ActorUpdateDto request);
    Task<ServiceResult> AddToMovieAsync(int movieId, int actorId, AddActorToMovieDto request);
}



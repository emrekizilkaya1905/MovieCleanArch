using MovieApi.Core.Common;
using MovieApi.Core;
using MovieApi.Core.DTOs.Actors;
using MovieApi.Core.DTOs.Actors.AddToMovie;
using MovieApi.Core.DTOs.Actors.Create;
using MovieApi.Core.DTOs.Actors.Update;

namespace MovieApi.Service.Contracts.Actors;

public interface IActorService
{
    Task<ServiceResult<PagedResult<ActorDto>>> GetAllListAsync(PagingQuery query);
    Task<ServiceResult<ActorDto>> GetByIdAsync(int id);
    Task<ServiceResult<ActorDto>> CreateAsync(ActorCreateDto request);
    Task<ServiceResult> UpdateAsync(int id, ActorUpdateDto request);
    Task<ServiceResult> AddToMovieAsync(int movieId, int actorId, AddActorToMovieDto request);
}



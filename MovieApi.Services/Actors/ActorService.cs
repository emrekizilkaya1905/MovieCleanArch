using MovieApi.Core.Common;
using MovieApi.Core;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs.Actors;
using MovieApi.Core.DTOs.Actors.AddToMovie;
using MovieApi.Core.DTOs.Actors.Create;
using MovieApi.Core.DTOs.Actors.Update;
using MovieApi.Core.Entities;
using MovieApi.Service.Contracts.Actors;
using System.Net;
using AutoMapper;

namespace MovieApi.Services.Actors;

public class ActorService(
    IUnitOfWork unitOfWork,
    IMapper mapper) : IActorService
{
    public async Task<ServiceResult<PagedResult<ActorDto>>> GetAllListAsync(PagingQuery query)
    {
        var actors = await unitOfWork.Actors.GetAllListAsync(query);
        return ServiceResult<PagedResult<ActorDto>>.Success(actors.Map(items => mapper.Map<List<ActorDto>>(items)));
    }

    public async Task<ServiceResult<ActorDto>> GetByIdAsync(int id)
    {
        var actor = await unitOfWork.Actors.GetByIdAsync(id);
        return actor is null
            ? ServiceResult<ActorDto>.Fail("Actor not found.", HttpStatusCode.NotFound)
            : ServiceResult<ActorDto>.Success(mapper.Map<ActorDto>(actor));
    }

    public async Task<ServiceResult<ActorDto>> CreateAsync(ActorCreateDto request)
    {
        var actor = mapper.Map<Actor>(request);
        actor.Name = actor.Name.Trim();
        await unitOfWork.Actors.AddAsync(actor);
        await unitOfWork.SaveChangesAsync();

        return ServiceResult<ActorDto>.SuccessAsCreated(mapper.Map<ActorDto>(actor), $"/api/v1/actors/{actor.Id}");
    }

    public async Task<ServiceResult> UpdateAsync(int id, ActorUpdateDto request)
    {
        var actor = await unitOfWork.Actors.GetByIdAsync(id);
        if (actor is null)
        {
            return ServiceResult.Fail("Actor not found.", HttpStatusCode.NotFound);
        }

        mapper.Map(request, actor);
        actor.Name = actor.Name.Trim();
        await unitOfWork.SaveChangesAsync();
        return ServiceResult.Success(HttpStatusCode.NoContent);
    }

    public async Task<ServiceResult> AddToMovieAsync(int movieId, int actorId, AddActorToMovieDto request)
    {
        var movie = await unitOfWork.Movies.GetWithActorsAsync(movieId);
        if (movie is null)
        {
            return ServiceResult.Fail("Movie not found.", HttpStatusCode.NotFound);
        }

        var actor = await unitOfWork.Actors.GetByIdAsync(actorId);
        if (actor is null)
        {
            return ServiceResult.Fail("Actor not found.", HttpStatusCode.NotFound);
        }

        if (movie.MovieActors.Any(link => link.ActorId == actorId))
        {
            return ServiceResult.Fail("Actor is already linked to this movie.", HttpStatusCode.BadRequest);
        }

        var error = MovieApi.Services.Movies.MovieBusinessRules.Validate(movie.Year, movie.Genre.Name,
            movie.Details?.Budget, movie.MovieActors.Count + 1, 0);
        if (error is not null) return ServiceResult.Fail(error);

        movie.MovieActors.Add(new MovieActor
        {
            MovieId = movieId,
            ActorId = actorId,
            Movie = movie,
            Actor = actor,
            Role = request.Role.Trim()
        });
        await unitOfWork.SaveChangesAsync();
        return ServiceResult.Success(HttpStatusCode.NoContent);
    }
}



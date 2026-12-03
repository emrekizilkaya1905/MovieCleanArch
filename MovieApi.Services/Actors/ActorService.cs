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
using Microsoft.EntityFrameworkCore;

namespace MovieApi.Services.Actors;

public class ActorService(
    IGenericRepository<Actor, int> actorRepository,
    IMovieRepository movieRepository,
    IUnitWork unitOfWork,
    IMapper mapper) : IActorService
{
    public async Task<ServiceResult<List<ActorDto>>> GetAllListAsync()
    {
        var actors = await actorRepository.GetAll().OrderBy(actor => actor.Id).ToListAsync();
        return ServiceResult<List<ActorDto>>.Success(mapper.Map<List<ActorDto>>(actors));
    }

    public async Task<ServiceResult<ActorDto>> GetByIdAsync(int id)
    {
        var actor = await actorRepository.GetByIdAsync(id);
        return actor is null
            ? ServiceResult<ActorDto>.Fail("Actor not found.", HttpStatusCode.NotFound)
            : ServiceResult<ActorDto>.Success(mapper.Map<ActorDto>(actor));
    }

    public async Task<ServiceResult<ActorDto>> CreateAsync(ActorCreateDto request)
    {
        var actor = mapper.Map<Actor>(request);
        actor.Name = actor.Name.Trim();
        await actorRepository.AddAsync(actor);
        await unitOfWork.SaveChangesAsync();

        return ServiceResult<ActorDto>.SuccessAsCreated(mapper.Map<ActorDto>(actor), $"/api/actors/{actor.Id}");
    }

    public async Task<ServiceResult> UpdateAsync(int id, ActorUpdateDto request)
    {
        var actor = await actorRepository.GetByIdAsync(id);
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
        var movie = await movieRepository.GetWithActorsAsync(movieId);
        if (movie is null)
        {
            return ServiceResult.Fail("Movie not found.", HttpStatusCode.NotFound);
        }

        var actor = await actorRepository.GetByIdAsync(actorId);
        if (actor is null)
        {
            return ServiceResult.Fail("Actor not found.", HttpStatusCode.NotFound);
        }

        if (movie.MovieActors.Any(link => link.ActorId == actorId))
        {
            return ServiceResult.Fail("Actor is already linked to this movie.", HttpStatusCode.BadRequest);
        }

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



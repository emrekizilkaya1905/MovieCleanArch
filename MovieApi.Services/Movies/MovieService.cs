using MovieApi.Core;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs.Movies;
using MovieApi.Core.DTOs.Movies.Create;
using MovieApi.Core.DTOs.Movies.Update;
using MovieApi.Core.DTOs.Reviews;
using MovieApi.Core.Entities;
using MovieApi.Service.Contracts.Movies;
using System.Net;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace MovieApi.Services.Movies;

public class MovieService(
    IMovieRepository movieRepository,
    IUnitWork unitOfWork,
    IMapper mapper) : IMovieService
{
    public async Task<ServiceResult<List<MovieDto>>> GetAllListAsync(
        string? genre = null, int? year = null, string? actor = null)
    {
        var query = movieRepository.GetAll();

        if (!string.IsNullOrWhiteSpace(genre))
        {
            var genreFilter = genre.Trim();
            query = query.Where(movie => movie.Genre == genreFilter);
        }

        if (year.HasValue)
        {
            query = query.Where(movie => movie.Year == year.Value);
        }

        if (!string.IsNullOrWhiteSpace(actor))
        {
            var actorFilter = actor.Trim();
            query = query.Where(movie => movie.Actors.Any(person => person.Name.Contains(actorFilter)));
        }

        var movies = await query.OrderBy(movie => movie.Id).ToListAsync();
        return ServiceResult<List<MovieDto>>.Success(mapper.Map<List<MovieDto>>(movies));
    }

    public async Task<ServiceResult<MovieDto>> GetByIdAsync(int id)
    {
        var movie = await movieRepository.GetByIdAsync(id);
        if (movie is null)
        {
            return ServiceResult<MovieDto>.Fail("Movie not found.", HttpStatusCode.NotFound);
        }

        return ServiceResult<MovieDto>.Success(mapper.Map<MovieDto>(movie));
    }

    public async Task<ServiceResult<MovieDetailDto>> GetDetailsAsync(int id)
    {
        var movie = await movieRepository.Where(movie => movie.Id == id)
            .Select(movie => new MovieDetailDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Genre = movie.Genre,
                Duration = movie.Duration,
                Synopsis = movie.Details == null ? null : movie.Details.Synopsis,
                Language = movie.Details == null ? null : movie.Details.Language,
                Budget = movie.Details == null ? (decimal?)null : movie.Details.Budget,
                Actors = movie.MovieActors.OrderBy(link => link.ActorId).Select(link => new MovieActorDto
                {
                    Id = link.ActorId,
                    Name = link.Actor.Name,
                    BirthYear = link.Actor.BirthYear,
                    Role = link.Role
                }).ToList(),
                Reviews = movie.Reviews.OrderBy(review => review.Id).Select(review => new ReviewDto
                {
                    Id = review.Id,
                    MovieId = review.MovieId,
                    ReviewerName = review.ReviewerName,
                    Comment = review.Comment,
                    Rating = review.Rating
                }).ToList()
            }).FirstOrDefaultAsync();

        return movie is null
            ? ServiceResult<MovieDetailDto>.Fail("Movie not found.", HttpStatusCode.NotFound)
            : ServiceResult<MovieDetailDto>.Success(movie);
    }

    public async Task<ServiceResult<MovieDto>> CreateAsync(MovieCreateDto request)
    {
        var movie = mapper.Map<Movie>(request);
        movie.Title = movie.Title.Trim();
        movie.Genre = movie.Genre.Trim();

        await movieRepository.AddAsync(movie);
        await unitOfWork.SaveChangesAsync();

        return ServiceResult<MovieDto>.SuccessAsCreated(mapper.Map<MovieDto>(movie), $"/api/movies/{movie.Id}");
    }

    public async Task<ServiceResult> UpdateAsync(int id, MovieUpdateDto request)
    {
        var movie = await movieRepository.GetByIdAsync(id);
        if (movie is null)
        {
            return ServiceResult.Fail("Movie not found.", HttpStatusCode.NotFound);
        }

        mapper.Map(request, movie);
        movie.Title = movie.Title.Trim();
        movie.Genre = movie.Genre.Trim();
        await unitOfWork.SaveChangesAsync();

        return ServiceResult.Success(HttpStatusCode.NoContent);
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var movie = await movieRepository.GetByIdAsync(id);
        if (movie is null)
        {
            return ServiceResult.Fail("Movie not found.", HttpStatusCode.NotFound);
        }

        movieRepository.Delete(movie);
        await unitOfWork.SaveChangesAsync();
        return ServiceResult.Success(HttpStatusCode.NoContent);
    }

}




using MovieApi.Core.Common;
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

namespace MovieApi.Services.Movies;

public class MovieService(
    IUnitOfWork unitOfWork,
    IMapper mapper) : IMovieService
{
    public async Task<ServiceResult<PagedResult<MovieDto>>> GetAllListAsync(MovieQuery query)
    {
        var movies = await unitOfWork.Movies.GetFilteredListAsync(query);
        return ServiceResult<PagedResult<MovieDto>>.Success(movies.Map(items => mapper.Map<List<MovieDto>>(items)));
    }

    public async Task<ServiceResult<MovieDto>> GetByIdAsync(int id)
    {
        var movie = await unitOfWork.Movies.GetByIdAsync(id);
        if (movie is null)
        {
            return ServiceResult<MovieDto>.Fail("Movie not found.", HttpStatusCode.NotFound);
        }

        return ServiceResult<MovieDto>.Success(mapper.Map<MovieDto>(movie));
    }

    public async Task<ServiceResult<MovieDetailDto>> GetDetailsAsync(int id)
    {
        var movie = await unitOfWork.Movies.GetDetailsAsync(id);

        return movie is null
            ? ServiceResult<MovieDetailDto>.Fail("Movie not found.", HttpStatusCode.NotFound)
            : ServiceResult<MovieDetailDto>.Success(movie);
    }

    public async Task<ServiceResult<MovieDto>> CreateAsync(MovieCreateDto request)
    {
        var genre = await unitOfWork.Genres.GetByIdAsync(request.GenreId);
        if (genre is null)
            return ServiceResult<MovieDto>.Fail($"Genre with ID {request.GenreId} does not exist. Select an existing genre.");
        var movie = mapper.Map<Movie>(request);
        movie.Genre = genre;
        movie.Title = movie.Title.Trim();
        

        await unitOfWork.Movies.AddAsync(movie);
        await unitOfWork.SaveChangesAsync();

        return ServiceResult<MovieDto>.SuccessAsCreated(mapper.Map<MovieDto>(movie), $"/api/movies/{movie.Id}");
    }

    public async Task<ServiceResult> UpdateAsync(int id, MovieUpdateDto request)
    {
        var movie = await unitOfWork.Movies.GetByIdAsync(id);
        if (movie is null)
        {
            return ServiceResult.Fail("Movie not found.", HttpStatusCode.NotFound);
        }

        var genre = await unitOfWork.Genres.GetByIdAsync(request.GenreId);
        if (genre is null)
            return ServiceResult.Fail($"Genre with ID {request.GenreId} does not exist. Select an existing genre.");
        mapper.Map(request, movie);
        movie.Genre = genre;
        movie.Title = movie.Title.Trim();
        
        await unitOfWork.SaveChangesAsync();

        return ServiceResult.Success(HttpStatusCode.NoContent);
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var movie = await unitOfWork.Movies.GetByIdAsync(id);
        if (movie is null)
        {
            return ServiceResult.Fail("Movie not found.", HttpStatusCode.NotFound);
        }

        unitOfWork.Movies.Delete(movie);
        await unitOfWork.SaveChangesAsync();
        return ServiceResult.Success(HttpStatusCode.NoContent);
    }

}




using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using MovieApi.Core.DTOs.Movies.Patch;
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
using MovieApi.Core.DTOs.Movies.V2;

namespace MovieApi.Services.Movies;

public class MovieService(
    IUnitOfWork unitOfWork,
    IMapper mapper, FluentValidation.IValidator<MoviePatchDto> patchValidator) : IMovieService
{
    public async Task<ServiceResult<PagedResult<MovieDto>>> GetAllListAsync(MovieQuery query)
    {
        var movies = await unitOfWork.Movies.GetFilteredListAsync(query);
        return ServiceResult<PagedResult<MovieDto>>.Success(movies.Map(items => mapper.Map<List<MovieDto>>(items)));
    }

    public async Task<ServiceResult<MovieV2Dto>> GetByIdV2Async(int id)
    {
        var movie = await unitOfWork.Movies.GetByIdAsync(id);
        return movie is null
            ? ServiceResult<MovieV2Dto>.Fail("Movie not found.", HttpStatusCode.NotFound)
            : ServiceResult<MovieV2Dto>.Success(mapper.Map<MovieV2Dto>(movie));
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
        if (await unitOfWork.Movies.TitleExistsAsync(request.Title))
            return ServiceResult<MovieDto>.Fail("A movie with this title already exists.");
        var error = MovieBusinessRules.Validate(request.Year, genre.Name, request.Budget, 0, 0);
        if (error is not null) return ServiceResult<MovieDto>.Fail(error);
        var movie = mapper.Map<Movie>(request);
        if (request.Budget.HasValue) movie.Details = new MovieDetail { Budget = request.Budget.Value };
        movie.Genre = genre;
        movie.Title = movie.Title.Trim();
        

        await unitOfWork.Movies.AddAsync(movie);
        await unitOfWork.SaveChangesAsync();

        return ServiceResult<MovieDto>.SuccessAsCreated(mapper.Map<MovieDto>(movie), $"/api/v1/movies/{movie.Id}");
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
        if (await unitOfWork.Movies.TitleExistsAsync(request.Title, id))
            return ServiceResult.Fail("A movie with this title already exists.");
        var error = MovieBusinessRules.Validate(request.Year, genre.Name,
            request.Budget ?? movie.Details?.Budget,
            await unitOfWork.Movies.ActorCountAsync(id), await unitOfWork.Reviews.CountByMovieAsync(id));
        if (error is not null) return ServiceResult.Fail(error);
        // Validate the proposed state before changing any tracked entity.
        mapper.Map(request, movie);
        if (request.Budget.HasValue)
        {
            movie.Details ??= new MovieDetail();
            movie.Details.Budget = request.Budget.Value;
        }
        movie.Genre = genre;
        movie.Title = movie.Title.Trim();
        
        await unitOfWork.SaveChangesAsync();

        return ServiceResult.Success(HttpStatusCode.NoContent);
    }

    public async Task<ServiceResult> PatchAsync(int id, JsonPatchDocument<MoviePatchDto> patch)
    {
        var policyError = Patch.MoviePatchPolicy.Validate(patch);
        if (policyError is not null) return ServiceResult.Fail(policyError);
        var movie = await unitOfWork.Movies.GetByIdAsync(id);
        if (movie is null) return ServiceResult.Fail("Movie not found.", HttpStatusCode.NotFound);

        // Work only on a detached DTO; a partially applied patch never changes tracked entities.
        var candidate = new MoviePatchDto
        {
            Title = movie.Title, Year = movie.Year, GenreId = movie.GenreId, Duration = movie.Duration,
            Details = new MovieDetailsPatchDto
            {
                Synopsis = movie.Details?.Synopsis ?? string.Empty,
                Language = movie.Details?.Language ?? string.Empty,
                Budget = movie.Details?.Budget ?? 0
            }
        };
        var patchErrors = new List<string>();
        patch.ApplyTo(candidate, error => patchErrors.Add(error.ErrorMessage));
        if (patchErrors.Count > 0) return ServiceResult.Fail(patchErrors);
        var validation = await patchValidator.ValidateAsync(candidate);
        if (!validation.IsValid)
            return ServiceResult.Fail(validation.Errors.Select(error => error.ErrorMessage).ToList());

        var genre = await unitOfWork.Genres.GetByIdAsync(candidate.GenreId);
        if (genre is null) return ServiceResult.Fail($"Genre with ID {candidate.GenreId} does not exist. Select an existing genre.");
        if (await unitOfWork.Movies.TitleExistsAsync(candidate.Title, id))
            return ServiceResult.Fail("A movie with this title already exists.");
        var businessError = MovieBusinessRules.Validate(candidate.Year, genre.Name, candidate.Details.Budget,
            await unitOfWork.Movies.ActorCountAsync(id), await unitOfWork.Reviews.CountByMovieAsync(id));
        if (businessError is not null) return ServiceResult.Fail(businessError);

        movie.Title = candidate.Title.Trim();
        movie.Year = candidate.Year;
        movie.GenreId = candidate.GenreId;
        movie.Genre = genre;
        movie.Duration = candidate.Duration;
        // Missing details are created only when the patch actually modifies a detail field.
        var changesDetails = patch.Operations.Any(operation =>
            (operation.op != "test" && operation.path.StartsWith("/details/", StringComparison.Ordinal)) ||
            (operation.op == "move" && operation.from.StartsWith("/details/", StringComparison.Ordinal)));
        if (movie.Details is not null || changesDetails)
        {
            movie.Details ??= new MovieDetail();
            movie.Details.Synopsis = candidate.Details.Synopsis;
            movie.Details.Language = candidate.Details.Language;
            movie.Details.Budget = candidate.Details.Budget;
        }
        // EF Core saves both entities in one transaction.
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




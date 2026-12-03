using MovieApi.Core;
using MovieApi.Core.DTOs.Movies;
using MovieApi.Core.DTOs.Movies.Create;
using MovieApi.Core.DTOs.Movies.Update;
using MovieApi.Core.Entities;

namespace MovieApi.Service.Contracts.Movies;

public interface IMovieService
{
    Task<ServiceResult<List<MovieDto>>> GetAllListAsync(string? genre = null, int? year = null, string? actor = null);
    Task<ServiceResult<MovieDto>> GetByIdAsync(int id);
    Task<ServiceResult<MovieDetailDto>> GetDetailsAsync(int id);
    Task<ServiceResult<MovieDto>> CreateAsync(MovieCreateDto request);
    Task<ServiceResult> UpdateAsync(int id, MovieUpdateDto request);
    Task<ServiceResult> DeleteAsync(int id);
}



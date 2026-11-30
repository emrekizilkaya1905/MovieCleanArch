using App.Application.Movies.Create;
using App.Application.Movies.Update;

namespace App.Application.Movies;

public interface IMovieService
{
    Task<ServiceResult<List<MovieDto>>> GetAllListAsync(string? genre = null, int? year = null, string? actor = null);
    Task<ServiceResult<MovieDto>> GetByIdAsync(int id);
    Task<ServiceResult<MovieDetailDto>> GetDetailsAsync(int id);
    Task<ServiceResult<MovieDto>> CreateAsync(MovieCreateDto request);
    Task<ServiceResult> UpdateAsync(int id, MovieUpdateDto request);
    Task<ServiceResult> DeleteAsync(int id);
}



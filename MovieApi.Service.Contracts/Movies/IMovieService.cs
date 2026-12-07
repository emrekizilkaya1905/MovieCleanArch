using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using MovieApi.Core.DTOs.Movies.Patch;
using MovieApi.Core.Common;
using MovieApi.Core;
using MovieApi.Core.DTOs.Movies;
using MovieApi.Core.DTOs.Movies.Create;
using MovieApi.Core.DTOs.Movies.Update;
using MovieApi.Core.Entities;
using MovieApi.Core.DTOs.Movies.V2;

namespace MovieApi.Service.Contracts.Movies;

public interface IMovieService
{
    Task<ServiceResult<PagedResult<MovieDto>>> GetAllListAsync(MovieQuery query);
    Task<ServiceResult<MovieV2Dto>> GetByIdV2Async(int id);
    Task<ServiceResult<MovieDto>> GetByIdAsync(int id);
    Task<ServiceResult<MovieDetailDto>> GetDetailsAsync(int id);
    Task<ServiceResult<MovieDto>> CreateAsync(MovieCreateDto request);
    Task<ServiceResult> UpdateAsync(int id, MovieUpdateDto request);
    Task<ServiceResult> PatchAsync(int id, JsonPatchDocument<MoviePatchDto> patch);
    Task<ServiceResult> DeleteAsync(int id);
}



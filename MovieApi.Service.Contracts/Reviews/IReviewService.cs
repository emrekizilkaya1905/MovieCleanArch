using MovieApi.Core;
using MovieApi.Core.DTOs.Reviews;
using MovieApi.Core.DTOs.Reviews.Create;

namespace MovieApi.Service.Contracts.Reviews;

public interface IReviewService
{
    Task<ServiceResult<List<ReviewDto>>> GetByMovieAsync(int movieId);
    Task<ServiceResult<ReviewDto>> CreateAsync(int movieId, ReviewCreateDto request);
    Task<ServiceResult> DeleteAsync(int id);
}


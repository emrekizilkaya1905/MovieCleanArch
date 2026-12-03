using MovieApi.Core.Common;
using MovieApi.Core;
using MovieApi.Core.DTOs.Reviews;
using MovieApi.Core.DTOs.Reviews.Create;

namespace MovieApi.Service.Contracts.Reviews;

public interface IReviewService
{
    Task<ServiceResult<PagedResult<ReviewDto>>> GetByMovieAsync(int movieId, PagingQuery query);
    Task<ServiceResult<ReviewDto>> CreateAsync(int movieId, ReviewCreateDto request);
    Task<ServiceResult> DeleteAsync(int id);
}


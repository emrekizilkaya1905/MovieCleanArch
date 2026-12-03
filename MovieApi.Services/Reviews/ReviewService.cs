using MovieApi.Core.Common;
using MovieApi.Core;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs.Reviews;
using MovieApi.Core.DTOs.Reviews.Create;
using MovieApi.Core.Entities;
using MovieApi.Service.Contracts.Reviews;
using System.Net;
using AutoMapper;

namespace MovieApi.Services.Reviews;

public class ReviewService(
    IUnitOfWork unitOfWork,
    IMapper mapper) : IReviewService
{
    public async Task<ServiceResult<PagedResult<ReviewDto>>> GetByMovieAsync(int movieId, PagingQuery query)
    {
        if (!await unitOfWork.Movies.AnyAsync(movieId))
        {
            return ServiceResult<PagedResult<ReviewDto>>.Fail("Movie not found.", HttpStatusCode.NotFound);
        }

        var reviews = await unitOfWork.Reviews.GetByMovieAsync(movieId, query);
        return ServiceResult<PagedResult<ReviewDto>>.Success(reviews.Map(items => mapper.Map<List<ReviewDto>>(items)));
    }

    public async Task<ServiceResult<ReviewDto>> CreateAsync(int movieId, ReviewCreateDto request)
    {
        var movie = await unitOfWork.Movies.GetByIdAsync(movieId);
        if (movie is null)
        {
            return ServiceResult<ReviewDto>.Fail("Movie not found.", HttpStatusCode.NotFound);
        }

        var count = await unitOfWork.Reviews.CountByMovieAsync(movieId);
        var limit = MovieApi.Services.Movies.MovieBusinessRules.ReviewLimit(movie.Year, DateTime.UtcNow.Year);
        if (count >= limit)
            return ServiceResult<ReviewDto>.Fail($"This movie can have at most {limit} reviews.");
        var review = mapper.Map<Review>(request);
        review.MovieId = movieId;
        review.ReviewerName = review.ReviewerName.Trim();
        review.Comment = review.Comment.Trim();
        await unitOfWork.Reviews.AddAsync(review);
        await unitOfWork.SaveChangesAsync();

        return ServiceResult<ReviewDto>.Success(mapper.Map<ReviewDto>(review), HttpStatusCode.Created);
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var review = await unitOfWork.Reviews.GetByIdAsync(id);
        if (review is null)
        {
            return ServiceResult.Fail("Review not found.", HttpStatusCode.NotFound);
        }

        unitOfWork.Reviews.Delete(review);
        await unitOfWork.SaveChangesAsync();
        return ServiceResult.Success(HttpStatusCode.NoContent);
    }
}


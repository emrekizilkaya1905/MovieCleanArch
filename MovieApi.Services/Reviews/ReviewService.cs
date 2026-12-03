using MovieApi.Core;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs.Reviews;
using MovieApi.Core.DTOs.Reviews.Create;
using MovieApi.Core.Entities;
using MovieApi.Service.Contracts.Reviews;
using System.Net;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace MovieApi.Services.Reviews;

public class ReviewService(
    IGenericRepository<Review, int> reviewRepository,
    IMovieRepository movieRepository,
    IUnitWork unitOfWork,
    IMapper mapper) : IReviewService
{
    public async Task<ServiceResult<List<ReviewDto>>> GetByMovieAsync(int movieId)
    {
        if (!await movieRepository.AnyAsync(movieId))
        {
            return ServiceResult<List<ReviewDto>>.Fail("Movie not found.", HttpStatusCode.NotFound);
        }

        var reviews = await reviewRepository.Where(review => review.MovieId == movieId)
            .OrderBy(review => review.Id).ToListAsync();
        return ServiceResult<List<ReviewDto>>.Success(mapper.Map<List<ReviewDto>>(reviews));
    }

    public async Task<ServiceResult<ReviewDto>> CreateAsync(int movieId, ReviewCreateDto request)
    {
        if (!await movieRepository.AnyAsync(movieId))
        {
            return ServiceResult<ReviewDto>.Fail("Movie not found.", HttpStatusCode.NotFound);
        }

        var review = mapper.Map<Review>(request);
        review.MovieId = movieId;
        review.ReviewerName = review.ReviewerName.Trim();
        review.Comment = review.Comment.Trim();
        await reviewRepository.AddAsync(review);
        await unitOfWork.SaveChangesAsync();

        return ServiceResult<ReviewDto>.Success(mapper.Map<ReviewDto>(review), HttpStatusCode.Created);
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var review = await reviewRepository.GetByIdAsync(id);
        if (review is null)
        {
            return ServiceResult.Fail("Review not found.", HttpStatusCode.NotFound);
        }

        reviewRepository.Delete(review);
        await unitOfWork.SaveChangesAsync();
        return ServiceResult.Success(HttpStatusCode.NoContent);
    }
}


using MovieApi.Service.Contracts;
using MovieApi.Service.Contracts.Actors;
using MovieApi.Service.Contracts.Movies;
using MovieApi.Service.Contracts.Reviews;

namespace MovieApi.Services;

public class ServiceManager(
    IMovieService movieService,
    IActorService actorService,
    IReviewService reviewService) : IServiceManager
{
    public IMovieService MovieService { get; } = movieService;
    public IActorService ActorService { get; } = actorService;
    public IReviewService ReviewService { get; } = reviewService;
}
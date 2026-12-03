using MovieApi.Service.Contracts.Actors;
using MovieApi.Service.Contracts.Movies;
using MovieApi.Service.Contracts.Reviews;

namespace MovieApi.Service.Contracts;

public interface IServiceManager
{
    IMovieService MovieService { get; }
    IActorService ActorService { get; }
    IReviewService ReviewService { get; }
}
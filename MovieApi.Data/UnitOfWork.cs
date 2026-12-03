using MovieApi.Core.DomainContracts;
namespace MovieApi.Data;
public class UnitOfWork(
    AppDbContext context,
    IMovieRepository movies,
    IActorRepository actors,
    IReviewRepository reviews) : IUnitOfWork
{
    public IMovieRepository Movies { get; } = movies;
    public IActorRepository Actors { get; } = actors;
    public IReviewRepository Reviews { get; } = reviews;
    public Task<int> SaveChangesAsync() => context.SaveChangesAsync();
}
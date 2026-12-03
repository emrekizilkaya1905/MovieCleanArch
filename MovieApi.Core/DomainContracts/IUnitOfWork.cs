namespace MovieApi.Core.DomainContracts;
public interface IUnitOfWork
{
    IGenreRepository Genres { get; }
    IMovieRepository Movies { get; }
    IActorRepository Actors { get; }
    IReviewRepository Reviews { get; }
    Task<int> SaveChangesAsync();
}
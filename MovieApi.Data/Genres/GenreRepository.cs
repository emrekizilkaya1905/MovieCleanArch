using MovieApi.Core.Entities;
using MovieApi.Core.DomainContracts;
namespace MovieApi.Data.Genres;
public class GenreRepository(AppDbContext context) : GenericRepository<Genre, int>(context), IGenreRepository { }
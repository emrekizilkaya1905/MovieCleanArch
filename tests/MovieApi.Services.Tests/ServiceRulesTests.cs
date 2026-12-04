using System.Net;
using AutoMapper;
using Moq;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs.Actors.AddToMovie;
using MovieApi.Core.DTOs.Movies.Create;
using MovieApi.Core.DTOs.Reviews.Create;
using MovieApi.Core.Entities;
using MovieApi.Services.Actors;
using MovieApi.Services.Movies;
using MovieApi.Services.Movies.Patch;
using MovieApi.Services.Reviews;

namespace MovieApi.Services.Tests;

public class ServiceRulesTests
{
    private readonly Mock<IUnitOfWork> work = new();
    private readonly Mock<IMovieRepository> movies = new();
    private readonly Mock<IGenreRepository> genres = new();
    private readonly Mock<IActorRepository> actors = new();
    private readonly Mock<IReviewRepository> reviews = new();
    private readonly Mock<IMapper> mapper = new(MockBehavior.Strict);
    private readonly Genre genre = new() { Id = 1, Name = "Drama" };

    public ServiceRulesTests()
    {
        work.SetupGet(x => x.Movies).Returns(movies.Object);
        work.SetupGet(x => x.Genres).Returns(genres.Object);
        work.SetupGet(x => x.Actors).Returns(actors.Object);
        work.SetupGet(x => x.Reviews).Returns(reviews.Object);
        genres.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(genre);
    }
    private MovieService Service() => new(work.Object, mapper.Object, new MoviePatchDtoValidator());
    private Movie Movie() => new() { Id = 7, Title = "Original", Year = DateTime.UtcNow.Year, Duration = 90, GenreId = 1, Genre = genre };
    private MovieCreateDto Request(decimal? budget = null) => new() { Title = "New movie", Year = 2020, Duration = 90, GenreId = 1, Budget = budget };
    private void NoSave() => work.Verify(x => x.SaveChangesAsync(), Times.Never);

    [Fact]
    public async Task MissingGenre_RejectsCreateWithoutAddingOrSaving()
    {
        var request = Request(); request.GenreId = 999;
        var result = await Service().CreateAsync(request);
        Assert.Equal(HttpStatusCode.BadRequest, result.Status);
        movies.Verify(x => x.AddAsync(It.IsAny<Movie>()), Times.Never);
        NoSave();
    }

    [Fact]
    public async Task ReviewLimit_RejectsExtraReviewWithoutSaving()
    {
        var movie = Movie();
        movies.Setup(x => x.GetByIdAsync(7)).ReturnsAsync(movie);
        reviews.Setup(x => x.CountByMovieAsync(7)).ReturnsAsync(10);
        var result = await new ReviewService(work.Object, mapper.Object).CreateAsync(7, new ReviewCreateDto());
        Assert.True(result.IsFail);
        reviews.Verify(x => x.AddAsync(It.IsAny<Review>()), Times.Never);
        NoSave();
    }

    [Fact]
    public async Task DuplicateActor_DoesNotChangeLinksOrSave()
    {
        var movie = Movie(); movie.MovieActors.Add(new MovieActor { MovieId = 7, ActorId = 3, Role = "Original role" });
        movies.Setup(x => x.GetWithActorsAsync(7)).ReturnsAsync(movie);
        actors.Setup(x => x.GetByIdAsync(3)).ReturnsAsync(new Actor { Id = 3 });
        var result = await new ActorService(work.Object, mapper.Object).AddToMovieAsync(7, 3, new AddActorToMovieDto { Role = "Changed" });
        Assert.True(result.IsFail);
        Assert.Equal("Original role", Assert.Single(movie.MovieActors).Role);
        NoSave();
    }

}

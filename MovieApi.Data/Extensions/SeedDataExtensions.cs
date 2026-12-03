using MovieApi.Core.Entities;
using MovieApi.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace MovieApi.Data.Extensions;

public static class SeedDataExtensions
{
    public static void SeedData(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        using var transaction = context.Database.BeginTransaction();

        Genre FindOrAddGenre(string name)
        {
            var genre = context.Genres.Local.FirstOrDefault(g => g.Name == name)
                ?? context.Genres.FirstOrDefault(g => g.Name == name);
            if (genre is not null) return genre;
            genre = new Genre { Name = name };
            context.Genres.Add(genre);
            return genre;
        }
        foreach (var name in new[] { "Crime", "Sci-Fi", "Drama", "Documentary" })
            FindOrAddGenre(name);

        Actor FindOrAddActor(string name, int birthYear)
        {
            var actor = context.Actors.FirstOrDefault(a => a.Name == name && a.BirthYear == birthYear);
            if (actor is not null) return actor;

            actor = new Actor { Name = name, BirthYear = birthYear };
            context.Actors.Add(actor);
            return actor;
        }

        var alPacino = FindOrAddActor("Al Pacino", 1940);
        var marlonBrando = FindOrAddActor("Marlon Brando", 1924);
        var robertDeNiro = FindOrAddActor("Robert De Niro", 1943);
        var keanuReeves = FindOrAddActor("Keanu Reeves", 1964);
        var carrieAnneMoss = FindOrAddActor("Carrie-Anne Moss", 1967);
        var laurenceFishburne = FindOrAddActor("Laurence Fishburne", 1961);
        var tomHanks = FindOrAddActor("Tom Hanks", 1956);
        var robinWright = FindOrAddActor("Robin Wright", 1966);
        var michaelClarkeDuncan = FindOrAddActor("Michael Clarke Duncan", 1957);

        Movie FindOrAddMovie(string title, int year, string genre, int duration,
            string synopsis, decimal budget, params (Actor Actor, string Role)[] actors)
        {
            var movie = context.Movies.Include(m => m.Details).Include(m => m.MovieActors)
                .Include(m => m.Reviews).AsSplitQuery()
                .FirstOrDefault(m => m.Title == title && m.Year == year);

            if (movie is null)
            {
                movie = new Movie { Title = title, Year = year, Genre = FindOrAddGenre(genre), Duration = duration };
                context.Movies.Add(movie);
            }

            movie.Details ??= new MovieDetail
            {
                Synopsis = synopsis,
                Language = "English",
                Budget = budget
            };

            foreach (var (actor, role) in actors)
            {
                var link = movie.MovieActors.FirstOrDefault(existing =>
                    ReferenceEquals(existing.Actor, actor) ||
                    (actor.Id != 0 && existing.ActorId == actor.Id));

                if (link is null)
                {
                    movie.MovieActors.Add(new MovieActor
                    {
                        Movie = movie,
                        Actor = actor,
                        Role = role
                    });
                }
                else if (string.IsNullOrWhiteSpace(link.Role) ||
                         string.Equals(link.Role.Trim(), "Unknown", StringComparison.OrdinalIgnoreCase))
                {
                    link.Role = role;
                }
            }

            return movie;
        }

        var godfather = FindOrAddMovie("The Godfather", 1972, "Crime", 175,
            "A crime family's youngest son becomes involved in its dangerous business.",
            6000000m, (alPacino, "Michael Corleone"), (marlonBrando, "Vito Corleone"));
        var godfatherPartTwo = FindOrAddMovie("The Godfather Part II", 1974, "Crime", 202,
            "A crime family's history unfolds alongside its new leader's rise to power.",
            13000000m, (alPacino, "Michael Corleone"), (robertDeNiro, "Vito Corleone"));
        var matrix = FindOrAddMovie("The Matrix", 1999, "Sci-Fi", 136,
            "A programmer discovers that his world is a simulated reality.",
            63000000m, (keanuReeves, "Neo"), (carrieAnneMoss, "Trinity"), (laurenceFishburne, "Morpheus"));
        var matrixReloaded = FindOrAddMovie("The Matrix Reloaded", 2003, "Sci-Fi", 138,
            "Neo and his allies fight to protect humanity's last city.",
            150000000m, (keanuReeves, "Neo"), (carrieAnneMoss, "Trinity"), (laurenceFishburne, "Morpheus"));
        var forrestGump = FindOrAddMovie("Forrest Gump", 1994, "Drama", 142,
            "A kind-hearted man experiences extraordinary moments throughout his life.",
            55000000m, (tomHanks, "Forrest Gump"), (robinWright, "Jenny Curran"));
        FindOrAddMovie("The Green Mile", 1999, "Drama", 189,
            "A prison officer encounters an inmate with an extraordinary gift.",
            60000000m, (tomHanks, "Paul Edgecomb"), (michaelClarkeDuncan, "John Coffey"));

        static void AddReviewIfMissing(Movie movie, string reviewerName, string comment, int rating)
        {
            if (movie.Reviews.Any(r => r.ReviewerName == reviewerName)) return;
            movie.Reviews.Add(new Review
            {
                ReviewerName = reviewerName,
                Comment = comment,
                Rating = rating
            });
        }

        AddReviewIfMissing(godfather, "Alice", "Outstanding performances and a powerful story.", 5);
        AddReviewIfMissing(godfather, "James", "A slow start, but a memorable ending.", 4);
        AddReviewIfMissing(godfatherPartTwo, "Emma", "A compelling continuation of the family story.", 5);
        AddReviewIfMissing(matrix, "Oliver", "Creative action scenes and an intriguing world.", 5);
        AddReviewIfMissing(matrix, "Sophie", "Interesting ideas, but some scenes felt confusing.", 3);
        AddReviewIfMissing(matrixReloaded, "Daniel", "Great action, but the story felt uneven.", 2);
        AddReviewIfMissing(matrixReloaded, "Grace", "The story did not hold my attention.", 1);
        AddReviewIfMissing(forrestGump, "Henry", "A moving story with a memorable lead character.", 4);

        context.SaveChanges();
        transaction.Commit();
    }
}



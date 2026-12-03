using MovieApi.Core.Common;

namespace MovieApi.Core.Entities;

public class Movie : BaseEntity<int>
{
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public int GenreId { get; set; }
    public Genre Genre { get; set; } = default!;
    public int Duration { get; set; }
    public MovieDetail? Details { get; set; }
    public List<Review> Reviews { get; set; } = [];
    public List<Actor> Actors { get; set; } = [];
    public List<MovieActor> MovieActors { get; set; } = [];
}




using MovieApi.Core.Common;

namespace MovieApi.Core.Entities;

public class Movie : BaseEntity<int>
{
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Genre { get; set; } = string.Empty;
    public int Duration { get; set; }
    public MovieDetail? Details { get; set; }
    public List<Review> Reviews { get; set; } = [];
    public List<Actor> Actors { get; set; } = [];
    public List<MovieActor> MovieActors { get; set; } = [];
}




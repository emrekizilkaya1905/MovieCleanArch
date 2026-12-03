using MovieApi.Core.Common;

namespace MovieApi.Core.Entities;

public class Actor : BaseEntity<int>
{
    public string Name { get; set; } = string.Empty;
    public int BirthYear { get; set; }
    public List<Movie> Movies { get; set; } = [];
    public List<MovieActor> MovieActors { get; set; } = [];
}



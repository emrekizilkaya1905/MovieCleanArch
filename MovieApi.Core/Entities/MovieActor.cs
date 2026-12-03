namespace MovieApi.Core.Entities;

public class MovieActor
{
    public int MovieId { get; set; }
    public int ActorId { get; set; }
    public string Role { get; set; } = string.Empty;
    public Movie Movie { get; set; } = default!;
    public Actor Actor { get; set; } = default!;
}


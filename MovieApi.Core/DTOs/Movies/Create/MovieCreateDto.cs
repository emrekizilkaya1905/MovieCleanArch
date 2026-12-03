namespace MovieApi.Core.DTOs.Movies.Create;

public class MovieCreateDto
{
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Genre { get; set; } = string.Empty;
    public int Duration { get; set; }
}


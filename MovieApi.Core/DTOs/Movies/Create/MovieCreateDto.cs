namespace MovieApi.Core.DTOs.Movies.Create;

public class MovieCreateDto
{
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public int GenreId { get; set; }
    public decimal? Budget { get; set; }
    public int Duration { get; set; }
}


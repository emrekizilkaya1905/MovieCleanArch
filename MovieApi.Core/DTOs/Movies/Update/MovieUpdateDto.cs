namespace MovieApi.Core.DTOs.Movies.Update;

public class MovieUpdateDto
{
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public int GenreId { get; set; }
    public decimal? Budget { get; set; }
    public int Duration { get; set; }
}


namespace MovieApi.Core.DTOs.Movies.Update;

public class MovieUpdateDto
{
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Genre { get; set; } = string.Empty;
    public int Duration { get; set; }
}


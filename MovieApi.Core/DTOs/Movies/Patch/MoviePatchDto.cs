namespace MovieApi.Core.DTOs.Movies.Patch;

public class MoviePatchDto
{
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public int GenreId { get; set; }
    public int Duration { get; set; }
    public MovieDetailsPatchDto Details { get; set; } = new();
}

public class MovieDetailsPatchDto
{
    public string Synopsis { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public decimal Budget { get; set; }
}
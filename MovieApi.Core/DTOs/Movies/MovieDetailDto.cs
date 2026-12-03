using MovieApi.Core.DTOs.Reviews;

namespace MovieApi.Core.DTOs.Movies;

public class MovieDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public int GenreId { get; set; }
    public string Genre { get; set; } = string.Empty;
    public int Duration { get; set; }
    public string? Synopsis { get; set; }
    public string? Language { get; set; }
    public decimal? Budget { get; set; }
    public List<MovieActorDto> Actors { get; set; } = [];
    public List<ReviewDto> Reviews { get; set; } = [];
}



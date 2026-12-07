namespace MovieApi.Core.DTOs.Movies.V2;
public class MovieV2Dto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Duration { get; set; }
    public GenreV2Dto Genre { get; set; } = default!;
}
using MovieApi.Core.Common;
namespace MovieApi.Core.DTOs.Movies;
public class MovieQuery : PagingQuery
{
    public string? Genre { get; set; }
    public int? Year { get; set; }
    public string? Actor { get; set; }
}
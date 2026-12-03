using MovieApi.Core.Common;

namespace MovieApi.Core.Entities;

public class MovieDetail : BaseEntity<int>
{
    public int MovieId { get; set; }
    public string Synopsis { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public Movie Movie { get; set; } = default!;
}


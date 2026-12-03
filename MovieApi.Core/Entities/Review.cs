using MovieApi.Core.Common;

namespace MovieApi.Core.Entities;

public class Review : BaseEntity<int>
{
    public int MovieId { get; set; }
    public string ReviewerName { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public int Rating { get; set; }
    public Movie Movie { get; set; } = default!;
}


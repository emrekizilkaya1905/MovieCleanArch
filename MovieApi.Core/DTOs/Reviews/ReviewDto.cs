namespace MovieApi.Core.DTOs.Reviews;

public class ReviewDto
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public string ReviewerName { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public int Rating { get; set; }
}


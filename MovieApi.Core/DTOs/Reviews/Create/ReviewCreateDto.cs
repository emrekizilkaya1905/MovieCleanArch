namespace MovieApi.Core.DTOs.Reviews.Create;

public class ReviewCreateDto
{
    public string ReviewerName { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public int Rating { get; set; }
}


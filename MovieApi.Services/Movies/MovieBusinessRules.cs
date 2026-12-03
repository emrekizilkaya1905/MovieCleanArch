namespace MovieApi.Services.Movies;

public static class MovieBusinessRules
{
    // Year has no month/day: exactly 20 years old still permits 10 reviews.
    public static int ReviewLimit(int year, int currentYear) => currentYear - year > 20 ? 5 : 10;
    public static bool IsDocumentary(string genre) =>
        string.Equals(genre.Trim(), "Documentary", StringComparison.OrdinalIgnoreCase);

    public static string? Validate(int year, string genre, decimal? budget, int actorCount, int reviewCount)
    {
        if (budget < 0) return "Budget cannot be negative.";
        if (IsDocumentary(genre) && budget > 1_000_000m)
            return "A documentary budget cannot exceed 1,000,000.";
        if (IsDocumentary(genre) && actorCount > 10)
            return "A documentary cannot have more than 10 actors.";
        var limit = ReviewLimit(year, DateTime.UtcNow.Year);
        if (reviewCount > limit) return $"This movie can have at most {limit} reviews.";
        return null;
    }
}
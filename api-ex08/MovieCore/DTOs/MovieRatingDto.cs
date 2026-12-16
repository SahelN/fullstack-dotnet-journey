namespace MovieCore.DTOs;

/// <summary>
/// A movie with its average rating and number of reviews.
/// </summary>
public record MovieRatingDto
{
    /// <summary>The id of the movie.</summary>
    public int Id { get; init; }
    /// <summary>The title of the movie.</summary>
    public string Title { get; init; } = string.Empty;
    /// <summary>Average review rating, from 1 to 5.</summary>
    public double AverageRating { get; init; }
    /// <summary>Number of reviews.</summary>
    public int ReviewCount { get; init; }
}

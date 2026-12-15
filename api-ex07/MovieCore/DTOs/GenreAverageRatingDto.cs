namespace MovieCore.DTOs;

/// <summary>
/// A genre and the average rating of its reviewed movies.
/// </summary>
public record GenreAverageRatingDto
{
    /// <summary>Name of the genre.</summary>
    public string Genre { get; init; } = string.Empty;
    /// <summary>Average review rating, from 1 to 5.</summary>
    public double AverageRating { get; init; }
}

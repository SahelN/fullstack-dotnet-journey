namespace MovieCore.DTOs;

/// <summary>
/// A review of a movie.
/// </summary>
public record ReviewDto
{
    /// <summary>The id of the review.</summary>
    public int Id { get; init; }
    /// <summary>Name of the person who wrote the review.</summary>
    public string ReviewerName { get; init; } = string.Empty;
    /// <summary>The review text.</summary>
    public string Comment { get; init; } = string.Empty;
    /// <summary>Rating from 1 to 5.</summary>
    public int Rating { get; init; }
}
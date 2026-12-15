namespace MovieCore.DTOs;

/// <summary>
/// A genre and how many movies it has.
/// </summary>
public record GenreMovieCountDto
{
    /// <summary>Name of the genre.</summary>
    public string Genre { get; init; } = string.Empty;
    /// <summary>Number of movies in the genre.</summary>
    public int MovieCount { get; init; }
}
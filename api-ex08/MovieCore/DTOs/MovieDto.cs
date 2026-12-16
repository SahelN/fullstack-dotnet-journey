namespace MovieCore.DTOs;

/// <summary>
/// A movie as it is returned in lists and single lookups.
/// </summary>
public record MovieDto
{
    /// <summary>The id of the movie.</summary>
    public int Id { get; init; }
    /// <summary>The title of the movie.</summary>
    public string Title { get; init; } = string.Empty;
    /// <summary>Release year, if known.</summary>
    public int? Year { get; init; }
    /// <summary>Length in minutes.</summary>
    public int Duration { get; init; }
    /// <summary>Name of the genre, e.g. Drama.</summary>
    public string? Genre { get; init; }
}
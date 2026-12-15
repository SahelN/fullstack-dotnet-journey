namespace MovieCore.DTOs;

/// <summary>
/// A movie with its details, reviews and actors.
/// </summary>
public record MovieDetailDto
{
    // Movie data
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

    // MovieDetails
    /// <summary>Short description of the plot.</summary>
    public string? Synopsis { get; init; }
    /// <summary>Original language of the movie.</summary>
    public string? Language { get; init; }
    /// <summary>Production budget.</summary>
    public decimal? Budget { get; init; }

    // Related lists
    /// <summary>All reviews of the movie.</summary>
    public List<ReviewDto> Reviews { get; init; } = [];
    /// <summary>The actors in the movie and their roles.</summary>
    public List<MovieActorDto> Actors { get; init; } = [];
}
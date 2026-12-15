namespace MovieCore.DTOs;

/// <summary>
/// A genre and its highest rated movies.
/// </summary>
public record GenreMoviesDto
{
    /// <summary>Name of the genre.</summary>
    public string Genre { get; init; } = string.Empty;
    /// <summary>Up to five movies, highest average rating first.</summary>
    public List<MovieRatingDto> Movies { get; init; } = [];
}

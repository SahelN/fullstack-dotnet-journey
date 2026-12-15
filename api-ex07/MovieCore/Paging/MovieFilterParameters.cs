namespace MovieCore.Paging;

/// <summary>
/// Optional filters for the movie list in v1.
/// </summary>
public class MovieFilterParameters
{
    /// <summary>Only movies in this genre, e.g. Drama.</summary>
    public string? Genre { get; set; }
    /// <summary>Only movies released this year.</summary>
    public int? Year { get; set; }
    /// <summary>Only movies with this actor, full name, e.g. Tim Roth.</summary>
    public string? Actor { get; set; }
}
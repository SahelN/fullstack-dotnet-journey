namespace MovieCore.Paging;

/// <summary>
/// Optional filters and paging for the movie list in v2.
/// </summary>
public class MovieQueryParameters : PagingParameters
{
    /// <summary>Only movies in this genre, e.g. Drama.</summary>
    public string? Genre { get; set; }
    /// <summary>Only movies released this year.</summary>
    public int? Year { get; set; }
    /// <summary>Only movies with this actor, full name, e.g. Tim Roth.</summary>
    public string? Actor { get; set; }
}
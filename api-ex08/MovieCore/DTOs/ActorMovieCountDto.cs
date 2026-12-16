namespace MovieCore.DTOs;

/// <summary>
/// An actor and the number of movies the actor appears in.
/// </summary>
public record ActorMovieCountDto
{
    /// <summary>The id of the actor.</summary>
    public int Id { get; init; }
    /// <summary>Full name of the actor.</summary>
    public string Name { get; init; } = string.Empty;
    /// <summary>Number of movies the actor appears in.</summary>
    public int MovieCount { get; init; }
}
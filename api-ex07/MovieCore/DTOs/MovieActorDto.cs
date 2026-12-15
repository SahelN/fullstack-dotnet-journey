namespace MovieCore.DTOs;

/// <summary>
/// An actor in a movie, with the role the actor plays.
/// </summary>
public record MovieActorDto
{
    /// <summary>The id of the actor.</summary>
    public int ActorId { get; init; }
    /// <summary>Full name of the actor.</summary>
    public string Name { get; init; } = string.Empty;
    /// <summary>The role the actor plays in the movie. Empty if no role was given.</summary>
    public string Role { get; init; } = string.Empty;
}
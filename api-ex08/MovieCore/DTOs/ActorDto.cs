namespace MovieCore.DTOs;

/// <summary>
/// An actor.
/// </summary>
public record ActorDto
{
    /// <summary>The id of the actor.</summary>
    public int Id { get; init; }
    /// <summary>Full name of the actor.</summary>
    public string Name { get; init; } = string.Empty;
    /// <summary>Year of birth, if known.</summary>
    public int? BirthYear { get; init; }
}
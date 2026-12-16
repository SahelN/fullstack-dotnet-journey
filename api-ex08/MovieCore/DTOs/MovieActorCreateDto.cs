using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs;

/// <summary>
/// Data for adding an existing actor to a movie with a role.
/// </summary>
public record MovieActorCreateDto
{
    /// <summary>The id of an existing actor.</summary>
    [Required]
    public int? ActorId { get; init; }

    /// <summary>The role the actor plays, 1–100 characters.</summary>
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Role { get; init; } = string.Empty;
}
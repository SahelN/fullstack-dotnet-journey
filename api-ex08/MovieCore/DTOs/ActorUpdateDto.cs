using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs;

/// <summary>
/// Data for replacing all fields of an actor (PUT).
/// </summary>
public record ActorUpdateDto
{
    /// <summary>Full name of the actor, 1–100 characters.</summary>
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; init; } = string.Empty;

    /// <summary>Year of birth, between 1850 and 2026. Optional.</summary>
    [Range(1850, 2026)]
    public int? BirthYear { get; init; }
}
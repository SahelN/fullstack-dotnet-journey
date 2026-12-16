using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs;

/// <summary>
/// Data for adding a review to a movie.
/// </summary>
public record ReviewCreateDto
{
    /// <summary>Name of the person who writes the review, 1–200 characters.</summary>
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string ReviewerName { get; init; } = string.Empty;

    /// <summary>The review text, 1–500 characters.</summary>
    [Required]
    [StringLength(500, MinimumLength = 1)]
    public string Comment { get; init; } = string.Empty;

    /// <summary>Rating from 1 to 5.</summary>
    [Range(1,5)]
    public int Rating { get; init; }
}


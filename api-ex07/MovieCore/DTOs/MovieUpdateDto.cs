using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs;

/// <summary>
/// Data for replacing all fields of a movie (PUT).
/// </summary>
public record MovieUpdateDto
{
    /// <summary>The title of the movie, 1–200 characters. Must be unique.</summary>
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Title { get; init; } = string.Empty;

    /// <summary>Release year, between 1888 and 2100. Optional.</summary>
    [Range(1888, 2100)]
    public int? Year { get; init; }

    /// <summary>Length in minutes, between 1 and 600.</summary>
    [Range(1, 600)]
    public int Duration { get; init; }

    /// <summary>The id of an existing genre.</summary>
    [Required]
    public int? GenreId { get; init; }
}
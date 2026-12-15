using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs;

/// <summary>
/// The fields of a movie and its details that can be changed with JSON Patch.
/// </summary>
public class MoviePatchDto
{
    // Movie
    /// <summary>The title of the movie, 1–200 characters. Must be unique.</summary>
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Release year, between 1888 and 2100. Optional.</summary>
    [Range(1888, 2100)]
    public int? Year { get; set; }

    /// <summary>Length in minutes, between 1 and 600.</summary>
    [Range(1, 600)]
    public int Duration { get; set; }

    /// <summary>The id of an existing genre.</summary>
    [Required]
    public int? GenreId { get; set; }

    // MovieDetails
    /// <summary>Short description of the plot.</summary>
    public string? Synopsis { get; set; }
    /// <summary>Original language of the movie.</summary>
    public string? Language { get; set; }

    /// <summary>Production budget. Cannot be negative. At most 1 000 000 for documentaries.</summary>
    [Range(0, double.MaxValue, ErrorMessage = "Budget cannot be negative.")]
    public decimal? Budget { get; set; }
}
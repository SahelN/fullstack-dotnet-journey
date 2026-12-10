using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs;

public class MoviePatchDto
{
    // Movie
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [Range(1888, 2100)]
    public int? Year { get; set; }

    [Range(1, 600)]
    public int Duration { get; set; }

    [Required]
    public int? GenreId { get; set; }

    // MovieDetails
    public string? Synopsis { get; set; }
    public string? Language { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Budget cannot be negative.")]
    public decimal? Budget { get; set; }
}
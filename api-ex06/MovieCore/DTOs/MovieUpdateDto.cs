using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs;

public record MovieUpdateDto
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Title { get; init; } = string.Empty;

    [Range(1888, 2100)]
    public int? Year { get; init; }

    [Range(1, 600)]
    public int Duration { get; init; }

    [Required]
    public int? GenreId { get; init; }
}
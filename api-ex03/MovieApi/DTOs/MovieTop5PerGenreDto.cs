namespace MovieApi.DTOs;

public record MovieTop5PerGenreDto
{
    public string Genre { get; init; } = string.Empty;
    public List<MovieRatingDto> Movies { get; init; } = [];
}

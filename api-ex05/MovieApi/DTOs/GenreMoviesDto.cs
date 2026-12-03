namespace MovieApi.DTOs;

public record GenreMoviesDto
{
    public string Genre { get; init; } = string.Empty;
    public List<MovieRatingDto> Movies { get; init; } = [];
}

namespace MovieCore.DTOs;

public record GenreMovieCountDto
{
    public string Genre { get; init; } = string.Empty;
    public int MovieCount { get; init; }
}
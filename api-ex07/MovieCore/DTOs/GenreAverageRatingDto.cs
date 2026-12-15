namespace MovieCore.DTOs;

public record GenreAverageRatingDto
{
    public string Genre { get; init; } = string.Empty;
    public double AverageRating { get; init; }
}

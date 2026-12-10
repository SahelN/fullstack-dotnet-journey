namespace MovieCore.DTOs;

public record MovieRatingDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public double AverageRating { get; init; }
    public int ReviewCount { get; init; }
}

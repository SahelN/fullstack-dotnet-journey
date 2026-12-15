namespace MovieCore.DTOs;

public record ActorMovieCountDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public int MovieCount { get; init; }
}
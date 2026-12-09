namespace MovieCore.Exceptions;

public class NotFoundException(string title, string message) : AppException(title, message);

public sealed class MovieNotFoundException(int id)
    : NotFoundException("Movie not found", $"Movie with id {id} does not exist.");

public sealed class ActorNotFoundException(int id)
    : NotFoundException("Actor not found", $"Actor with id {id} does not exist.");

public sealed class ReviewNotFoundException(int id)
    : NotFoundException("Review not found", $"Review with id {id} does not exist.");
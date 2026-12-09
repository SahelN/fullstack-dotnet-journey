namespace MovieCore.Exceptions;

public class ConflictException(string title, string message) : AppException(title, message);
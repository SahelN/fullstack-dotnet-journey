namespace MovieCore.Exceptions;

public class BadRequestException(string title, string message) : AppException(title, message);
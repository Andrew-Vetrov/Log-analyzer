namespace Logs.Exceptions;

public class InvalidUsageException(string? message) : ArgumentException(message);
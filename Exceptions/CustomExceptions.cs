namespace BookApi.Exceptions;

public class BookNotFoundException : Exception
{
    public BookNotFoundException(int bookId) 
        : base($"Book with ID {bookId} was not found")
    {
    }
}

public class ValidationException : Exception
{
    public IEnumerable<string> Errors { get; }

    public ValidationException(IEnumerable<string> errors) 
        : base("One or more validation errors occurred")
    {
        Errors = errors;
    }

    public ValidationException(string error) 
        : base("Validation error occurred")
    {
        Errors = new[] { error };
    }
}

public class DuplicateResourceException : Exception
{
    public DuplicateResourceException(string message) 
        : base(message)
    {
    }
}

public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message = "Unauthorized access") 
        : base(message)
    {
    }
}

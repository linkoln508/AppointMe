namespace AppointMe.Api.Exceptions;

// "конфликт" -> 409
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}

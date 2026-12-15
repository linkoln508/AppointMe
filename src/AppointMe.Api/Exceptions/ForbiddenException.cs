namespace AppointMe.Api.Exceptions;

// "запрещено" -> 403
public class ForbiddenException : Exception
{
    public ForbiddenException(string message) : base(message)
    {
    }
}

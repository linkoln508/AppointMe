namespace AppointMe.Application.Exceptions;

// запрещено - 403
public class ForbiddenException : Exception
{
    public ForbiddenException(string message) : base(message)
    {
    }
}

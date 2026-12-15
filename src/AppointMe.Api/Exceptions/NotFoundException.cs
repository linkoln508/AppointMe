namespace AppointMe.Api.Exceptions;

// "не найдено" -> 404
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}

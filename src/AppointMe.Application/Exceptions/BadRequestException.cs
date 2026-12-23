namespace AppointMe.Application.Exceptions;

// неверный запрос - 400
public class BadRequestException : Exception
{
    public BadRequestException(string message) : base(message)
    {
    }
}

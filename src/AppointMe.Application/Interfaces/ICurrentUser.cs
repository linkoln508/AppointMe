namespace AppointMe.Application.Interfaces;

// кто сейчас залогинен - без HttpContext
public interface ICurrentUser
{
    Guid UserId { get; }

    bool IsInRole(string role);
}

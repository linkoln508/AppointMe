using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace AppointMe.Api.Auth;

// ICurrentUser из токена текущего запроса
public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUser(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    private ClaimsPrincipal? User => _accessor.HttpContext?.User;

    public Guid UserId
    {
        get
        {
            var sub = User?.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (sub == null)
            {
                throw new ForbiddenException("User is not signed in.");
            }

            return Guid.Parse(sub);
        }
    }

    public bool IsInRole(string role)
    {
        return User?.IsInRole(role) ?? false;
    }
}

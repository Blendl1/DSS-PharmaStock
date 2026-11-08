using PharmaStock.Application.Common;

namespace PharmaStock.API.Infrastructure;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string UserName => _httpContextAccessor.HttpContext?.User.Identity?.Name ?? "system";
}

namespace API.Application.services.Impl;

using API.Application.Constants;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _contextAccesor;

    public CurrentUserService(IHttpContextAccessor contextAccessor)
    {
        _contextAccesor = contextAccessor;
    }
    public string? UserId => _contextAccesor.HttpContext?.User?.FindFirst("id")?.Value;

    public IEnumerable<string>? Role => _contextAccesor.HttpContext?.User?.FindAll("roles").Select(c => c.Value);

    public bool IsAdmin => Role?.Contains(Roles.Admin) ?? false;
}

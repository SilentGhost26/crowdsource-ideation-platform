public interface ICurrentUserService
{
    string? UserId { get; }
    IEnumerable<string>? Role { get; }
    bool IsAdmin { get; }
}
namespace PharmaStock.Application.Auth;

public interface IAuthService
{
    /// <summary>Returns null when the user name or password is wrong.</summary>
    Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    Task<UserDto?> GetUserAsync(string userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserDto>> GetUsersAsync(CancellationToken cancellationToken = default);

    Task<UserDto> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);

    Task DeleteUserAsync(string userId, string currentUserId, CancellationToken cancellationToken = default);
}

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PharmaStock.Application.Auth;
using PharmaStock.Application.Common.Exceptions;

namespace PharmaStock.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly JwtTokenService _tokens;

    public AuthService(UserManager<ApplicationUser> users, JwtTokenService tokens)
    {
        _users = users;
        _tokens = tokens;
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _users.FindByNameAsync(request.UserName.Trim())
                   ?? await _users.FindByEmailAsync(request.UserName.Trim());
        if (user is null)
            return null;

        if (await _users.IsLockedOutAsync(user))
            throw new BusinessRuleException("This account is temporarily locked after too many failed sign-in attempts. Try again later.");

        if (!await _users.CheckPasswordAsync(user, request.Password))
        {
            await _users.AccessFailedAsync(user);
            return null;
        }

        await _users.ResetAccessFailedCountAsync(user);

        var role = await GetRoleAsync(user);
        var (token, expiresAt) = _tokens.CreateToken(user, role);
        return new AuthResponse(token, expiresAt, ToDto(user, role));
    }

    public async Task<UserDto?> GetUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _users.FindByIdAsync(userId);
        return user is null ? null : ToDto(user, await GetRoleAsync(user));
    }

    public async Task<IReadOnlyList<UserDto>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await _users.Users.OrderBy(u => u.UserName).ToListAsync(cancellationToken);
        var result = new List<UserDto>(users.Count);
        foreach (var user in users)
            result.Add(ToDto(user, await GetRoleAsync(user)));
        return result;
    }

    public async Task<UserDto> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        if (!Roles.All.Contains(request.Role))
            throw new ValidationException(nameof(request.Role), $"Role must be one of: {string.Join(", ", Roles.All)}.");

        if (await _users.FindByNameAsync(request.UserName.Trim()) is not null)
            throw new ValidationException(nameof(request.UserName), "This user name is already taken.");

        var user = new ApplicationUser
        {
            UserName = request.UserName.Trim(),
            Email = request.Email.Trim(),
            FullName = request.FullName.Trim(),
            EmailConfirmed = true
        };

        var created = await _users.CreateAsync(user, request.Password);
        if (!created.Succeeded)
            throw ToValidationException(created);

        await _users.AddToRoleAsync(user, request.Role);
        return ToDto(user, request.Role);
    }

    public async Task DeleteUserAsync(string userId, string currentUserId, CancellationToken cancellationToken = default)
    {
        if (userId == currentUserId)
            throw new BusinessRuleException("You cannot delete your own account.");

        var user = await _users.FindByIdAsync(userId) ?? throw new NotFoundException("User", userId);

        if (await _users.IsInRoleAsync(user, Roles.Admin) && (await _users.GetUsersInRoleAsync(Roles.Admin)).Count <= 1)
            throw new BusinessRuleException("The last administrator cannot be deleted.");

        var result = await _users.DeleteAsync(user);
        if (!result.Succeeded)
            throw ToValidationException(result);
    }

    private async Task<string> GetRoleAsync(ApplicationUser user) =>
        (await _users.GetRolesAsync(user)).FirstOrDefault() ?? Roles.Employee;

    private static UserDto ToDto(ApplicationUser user, string role) =>
        new(user.Id, user.UserName ?? string.Empty, user.Email ?? string.Empty, user.FullName, role);

    private static ValidationException ToValidationException(IdentityResult result) =>
        new(new Dictionary<string, string[]>
        {
            ["Identity"] = result.Errors.Select(e => e.Description).ToArray()
        });
}

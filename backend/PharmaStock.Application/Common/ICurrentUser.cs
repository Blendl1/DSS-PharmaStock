namespace PharmaStock.Application.Common;

public interface ICurrentUser
{
    /// <summary>User name of the signed-in user, or "system" for background jobs.</summary>
    string UserName { get; }
}

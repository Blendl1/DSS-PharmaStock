using Microsoft.AspNetCore.Identity;

namespace PharmaStock.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}

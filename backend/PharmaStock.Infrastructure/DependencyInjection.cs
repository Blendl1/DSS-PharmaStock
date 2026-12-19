using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using PharmaStock.Application.Auth;
using PharmaStock.Application.Common;
using PharmaStock.Application.Inventory.Interfaces;
using PharmaStock.Application.Medicines.Interfaces;
using PharmaStock.Application.Reports.Interfaces;
using PharmaStock.Application.Supplies.Interfaces;
using PharmaStock.Infrastructure.BackgroundJobs;
using PharmaStock.Infrastructure.Identity;
using PharmaStock.Infrastructure.Persistence;
using PharmaStock.Infrastructure.Persistence.Repositories.Inventory;
using PharmaStock.Infrastructure.Persistence.Repositories.Medicines;
using PharmaStock.Infrastructure.Persistence.Repositories.Reports;
using PharmaStock.Infrastructure.Persistence.Repositories.Supplies;

namespace PharmaStock.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Medicine Catalog
        services.AddScoped<IMedicineRepository, MedicineRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();

        // Supply Management
        services.AddScoped<ISupplierRepository, SupplierRepository>();
        services.AddScoped<ISupplyRepository, SupplyRepository>();

        // Inventory and Expiration
        services.AddScoped<IBatchRepository, BatchRepository>();
        services.AddScoped<IInventoryRepository, InventoryRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddHostedService<ExpirationMonitorService>();

        // Reports and Analytics
        services.AddScoped<IReportRepository, ReportRepository>();

        AddIdentityAndJwt(services, configuration);
        return services;
    }

    private static void AddIdentityAndJwt(IServiceCollection services, IConfiguration configuration)
    {
        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 8;
                options.User.RequireUniqueEmail = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>();

        var jwtSection = configuration.GetSection(JwtOptions.SectionName);
        services.Configure<JwtOptions>(jwtSection);
        var jwt = jwtSection.Get<JwtOptions>() ?? new JwtOptions();

        if (string.IsNullOrWhiteSpace(jwt.Key) || jwt.Key.Length < 32)
            throw new InvalidOperationException("Jwt:Key must be configured with at least 32 characters (use user-secrets or an environment variable).");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1),
                    NameClaimType = JwtTokenService.UserNameClaim,
                    RoleClaimType = JwtTokenService.RoleClaim
                };
            });

        services.AddAuthorization();
        services.AddScoped<JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
    }
}

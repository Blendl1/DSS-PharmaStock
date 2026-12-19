using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PharmaStock.Domain.Medicines;

namespace PharmaStock.Infrastructure.Persistence.Seed;

public static class DbSeeder
{
    private static readonly (string Name, string Description)[] DefaultCategories =
    [
        ("Analgesics", "Pain relief and fever reducers"),
        ("Antibiotics", "Medicines against bacterial infections"),
        ("Cardiovascular", "Blood pressure, cholesterol and heart medicines"),
        ("Respiratory", "Asthma, allergy and cough medicines"),
        ("Gastrointestinal", "Stomach and digestive system medicines"),
        ("Antidiabetics", "Blood sugar control"),
        ("Vitamins & Supplements", "Vitamins, minerals and dietary supplements"),
        ("Dermatology", "Creams and ointments for the skin")
    ];

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var configuration = provider.GetRequiredService<IConfiguration>();
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DbSeeder));
        var db = provider.GetRequiredService<AppDbContext>();

        if (configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
        {
            logger.LogInformation("Applying database migrations");
            await db.Database.MigrateAsync();
        }

        var seedDemoData = configuration.GetValue<bool>("Seed:DemoData");

        await IdentitySeeder.SeedAsync(provider, configuration, seedDemoData, logger);
        await SeedCategoriesAsync(db);

        if (seedDemoData)
            await DemoDataSeeder.SeedAsync(db, logger);
    }

    private static async Task SeedCategoriesAsync(AppDbContext db)
    {
        if (await db.Set<Category>().AnyAsync())
            return;

        db.Set<Category>().AddRange(DefaultCategories.Select(c => new Category { Name = c.Name, Description = c.Description }));
        await db.SaveChangesAsync();
    }
}

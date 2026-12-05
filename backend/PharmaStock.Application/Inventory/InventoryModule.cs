using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PharmaStock.Application.Contracts.Inventory;
using PharmaStock.Application.Inventory.Events;
using PharmaStock.Application.Inventory.Interfaces;
using PharmaStock.Application.Inventory.Notifications;
using PharmaStock.Application.Inventory.Services;

namespace PharmaStock.Application.Inventory;

public static class InventoryModule
{
    public static IServiceCollection AddInventoryModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<InventoryOptions>(configuration.GetSection(InventoryOptions.SectionName));

        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<IExpirationService, ExpirationService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<LowStockMonitor>();

        services.AddScoped<IStockIntake, StockIntakeService>();
        services.AddScoped<IInventoryReader, InventoryReader>();

        // Observer pattern: every registered observer is subscribed to the publisher.
        services.AddSingleton<NotificationFactory>();
        services.AddScoped<IInventoryObserver, NotificationObserver>();
        services.AddScoped<IInventoryObserver, InventoryLogObserver>();
        services.AddScoped<IInventoryEventPublisher, InventoryEventPublisher>();

        return services;
    }
}

using Microsoft.Extensions.DependencyInjection;
using PharmaStock.Application.Contracts.Supplies;
using PharmaStock.Application.Supplies.Interfaces;
using PharmaStock.Application.Supplies.Services;

namespace PharmaStock.Application.Supplies;

public static class SupplyModule
{
    public static IServiceCollection AddSupplyModule(this IServiceCollection services)
    {
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<ISupplyService, SupplyService>();
        services.AddScoped<ISupplyReader, SupplyReader>();
        return services;
    }
}

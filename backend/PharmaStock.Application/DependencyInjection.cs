using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PharmaStock.Application.Inventory;
using PharmaStock.Application.Medicines;
using PharmaStock.Application.Reports;
using PharmaStock.Application.Supplies;

namespace PharmaStock.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(TimeProvider.System);

        services.AddMedicineModule();
        services.AddSupplyModule();
        services.AddInventoryModule(configuration);
        services.AddReportsModule();

        return services;
    }
}

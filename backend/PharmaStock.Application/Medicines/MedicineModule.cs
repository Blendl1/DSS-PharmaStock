using Microsoft.Extensions.DependencyInjection;
using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Application.Medicines.Interfaces;
using PharmaStock.Application.Medicines.Services;

namespace PharmaStock.Application.Medicines;

public static class MedicineModule
{
    public static IServiceCollection AddMedicineModule(this IServiceCollection services)
    {
        services.AddScoped<IMedicineService, MedicineService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IMedicineCatalog, MedicineCatalog>();
        return services;
    }
}

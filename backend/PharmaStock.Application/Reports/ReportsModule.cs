using Microsoft.Extensions.DependencyInjection;
using PharmaStock.Application.Reports.Interfaces;
using PharmaStock.Application.Reports.Services;

namespace PharmaStock.Application.Reports;

public static class ReportsModule
{
    public static IServiceCollection AddReportsModule(this IServiceCollection services)
    {
        services.AddScoped<ReportFactory>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IStatisticsService, StatisticsService>();
        return services;
    }
}

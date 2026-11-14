using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Options;
using PharmaStock.Application.Common;
using PharmaStock.Application.Inventory;
using PharmaStock.Infrastructure.Persistence;

namespace PharmaStock.Tests.Support;

public static class TestDb
{
    public static AppDbContext Create() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options);

    public static IUnitOfWork UnitOfWork(AppDbContext db) => new UnitOfWork(db);

    public static IOptions<InventoryOptions> InventoryOptions(int defaultMinimum = 10, int warningDays = 30) =>
        Options.Create(new InventoryOptions { DefaultMinimumStockLevel = defaultMinimum, ExpirationWarningDays = warningDays });
}

using Microsoft.Extensions.Logging.Abstractions;
using PharmaStock.Application.Inventory.Events;
using PharmaStock.Application.Inventory.Notifications;
using PharmaStock.Application.Inventory.Services;
using PharmaStock.Domain.Inventory;
using PharmaStock.Infrastructure.Persistence;
using PharmaStock.Infrastructure.Persistence.Repositories.Inventory;
using PharmaStock.Tests.Fakes;
using PharmaStock.Tests.Support;

namespace PharmaStock.Tests.Inventory;

/// <summary>Builds the inventory services on an in-memory database with a fake catalog.</summary>
public class InventoryTestContext
{
    public AppDbContext Db { get; } = TestDb.Create();
    public FakeMedicineCatalog Catalog { get; } = new FakeMedicineCatalog().Add(1, "Paracetamol").Add(2, "Ibuprofen");
    public RecordingObserver Observer { get; } = new();
    public FixedTimeProvider Time { get; } = new();

    public InventoryEventPublisher Publisher { get; }
    public InventoryService Inventory { get; }
    public ExpirationService Expiration { get; }
    public StockIntakeService Intake { get; }
    public NotificationObserver NotificationObserver { get; }

    public InventoryTestContext(int defaultMinimum = 10)
    {
        var batches = new BatchRepository(Db);
        var inventory = new InventoryRepository(Db);
        var unitOfWork = TestDb.UnitOfWork(Db);
        var options = TestDb.InventoryOptions(defaultMinimum);
        var user = new FakeCurrentUser();

        Publisher = new InventoryEventPublisher([Observer], NullLogger<InventoryEventPublisher>.Instance);
        var monitor = new LowStockMonitor(batches, inventory, Catalog, Publisher, Time, options);

        Inventory = new InventoryService(batches, inventory, Catalog, monitor, unitOfWork, user, Time, options);
        Expiration = new ExpirationService(batches, inventory, Catalog, monitor, Publisher, unitOfWork, user, Time, options);
        Intake = new StockIntakeService(batches, inventory, unitOfWork, user, Time, options);
        NotificationObserver = new NotificationObserver(new NotificationFactory(), new NotificationRepository(Db), unitOfWork, Time);
    }

    public Batch AddBatch(int medicineId, string number, int quantity, int expiresInDays, BatchStatus status = BatchStatus.Active)
    {
        var batch = new Batch
        {
            MedicineId = medicineId,
            BatchNumber = number,
            QuantityReceived = quantity,
            QuantityOnHand = quantity,
            ExpirationDate = FixedTimeProvider.Today.AddDays(expiresInDays),
            UnitCost = 1m,
            Status = status,
            ReceivedDate = DateTime.UtcNow
        };
        Db.Add(batch);
        Db.SaveChanges();
        return batch;
    }
}

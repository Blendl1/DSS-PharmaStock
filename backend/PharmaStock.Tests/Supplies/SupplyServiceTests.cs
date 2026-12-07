using PharmaStock.Application.Common.Exceptions;
using PharmaStock.Application.Supplies.Dtos;
using PharmaStock.Application.Supplies.Services;
using PharmaStock.Domain.Supplies;
using PharmaStock.Infrastructure.Persistence;
using PharmaStock.Infrastructure.Persistence.Repositories.Supplies;
using PharmaStock.Tests.Fakes;
using PharmaStock.Tests.Support;

namespace PharmaStock.Tests.Supplies;

public class SupplyServiceTests
{
    private readonly AppDbContext _db = TestDb.Create();
    private readonly FakeMedicineCatalog _catalog = new FakeMedicineCatalog().Add(1, "Paracetamol").Add(2, "Ibuprofen").Add(3, "Discontinued", isActive: false);
    private readonly FakeStockIntake _stockIntake = new();
    private readonly SupplyService _service;
    private readonly Supplier _supplier;

    public SupplyServiceTests()
    {
        _service = new SupplyService(
            new SupplyRepository(_db),
            new SupplierRepository(_db),
            _catalog,
            _stockIntake,
            TestDb.UnitOfWork(_db),
            new FakeCurrentUser(),
            new FixedTimeProvider());

        _supplier = new Supplier { Name = "MedSupply" };
        _db.Add(_supplier);
        _db.SaveChanges();
    }

    private Task<SupplyDto> CreateOrderAsync() => _service.CreateAsync(new SaveSupplyRequest
    {
        SupplierId = _supplier.Id,
        Items =
        [
            new SupplyItemRequest { MedicineId = 1, Quantity = 100, UnitCost = 1.20m },
            new SupplyItemRequest { MedicineId = 2, Quantity = 50, UnitCost = 2.00m }
        ]
    });

    [Fact]
    public async Task Create_GeneratesReferenceAndTotals()
    {
        var supply = await CreateOrderAsync();

        Assert.Equal("SUP-20260615-001", supply.ReferenceNumber);
        Assert.Equal(SupplyStatus.Ordered, supply.Status);
        Assert.Equal(220m, supply.TotalCost);
        Assert.Equal("Paracetamol 10 mg", supply.Items[0].MedicineName);
    }

    [Fact]
    public async Task Create_WithInactiveMedicine_ThrowsValidationException()
    {
        var request = new SaveSupplyRequest
        {
            SupplierId = _supplier.Id,
            Items = [new SupplyItemRequest { MedicineId = 3, Quantity = 10, UnitCost = 1 }]
        };

        await Assert.ThrowsAsync<ValidationException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task Receive_SendsDeliveredLinesToInventory()
    {
        var supply = await CreateOrderAsync();
        var expires = FixedTimeProvider.Today.AddYears(1);

        var received = await _service.ReceiveAsync(supply.Id, new ReceiveSupplyRequest
        {
            Items =
            [
                new ReceiveSupplyItemRequest { SupplyItemId = supply.Items[0].Id, ReceivedQuantity = 90, BatchNumber = "PCM-1", ExpirationDate = expires },
                new ReceiveSupplyItemRequest { SupplyItemId = supply.Items[1].Id, ReceivedQuantity = 0 }
            ]
        });

        Assert.Equal(SupplyStatus.Received, received.Status);
        Assert.Equal(108m, received.TotalCost);

        var intake = Assert.Single(_stockIntake.Received);
        var line = Assert.Single(intake.Items);
        Assert.Equal(1, line.MedicineId);
        Assert.Equal(90, line.Quantity);
        Assert.Equal("PCM-1", line.BatchNumber);
        Assert.Equal(expires, line.ExpirationDate);
    }

    [Fact]
    public async Task Receive_WithExpiredStock_ThrowsValidationException()
    {
        var supply = await CreateOrderAsync();

        var request = new ReceiveSupplyRequest
        {
            Items =
            [
                new ReceiveSupplyItemRequest { SupplyItemId = supply.Items[0].Id, ReceivedQuantity = 10, BatchNumber = "OLD", ExpirationDate = FixedTimeProvider.Today.AddDays(-1) },
                new ReceiveSupplyItemRequest { SupplyItemId = supply.Items[1].Id, ReceivedQuantity = 0 }
            ]
        };

        await Assert.ThrowsAsync<ValidationException>(() => _service.ReceiveAsync(supply.Id, request));
        Assert.Empty(_stockIntake.Received);
    }

    [Fact]
    public async Task Receive_CancelledSupply_ThrowsBusinessRuleException()
    {
        var supply = await CreateOrderAsync();
        await _service.CancelAsync(supply.Id);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.ReceiveAsync(supply.Id, new ReceiveSupplyRequest()));
    }

    [Fact]
    public async Task Update_ReceivedSupply_ThrowsBusinessRuleException()
    {
        var supply = await CreateOrderAsync();
        await _service.ReceiveAsync(supply.Id, new ReceiveSupplyRequest
        {
            Items =
            [
                new ReceiveSupplyItemRequest { SupplyItemId = supply.Items[0].Id, ReceivedQuantity = 100, BatchNumber = "A", ExpirationDate = FixedTimeProvider.Today.AddYears(1) },
                new ReceiveSupplyItemRequest { SupplyItemId = supply.Items[1].Id, ReceivedQuantity = 50, BatchNumber = "B", ExpirationDate = FixedTimeProvider.Today.AddYears(1) }
            ]
        });

        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.UpdateAsync(supply.Id, new SaveSupplyRequest
        {
            SupplierId = _supplier.Id,
            Items = [new SupplyItemRequest { MedicineId = 1, Quantity = 1, UnitCost = 1 }]
        }));
    }
}

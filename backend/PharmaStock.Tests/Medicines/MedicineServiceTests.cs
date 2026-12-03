using PharmaStock.Application.Common.Exceptions;
using PharmaStock.Application.Medicines.Dtos;
using PharmaStock.Application.Medicines.Services;
using PharmaStock.Domain.Inventory;
using PharmaStock.Domain.Medicines;
using PharmaStock.Infrastructure.Persistence;
using PharmaStock.Infrastructure.Persistence.Repositories.Medicines;
using PharmaStock.Tests.Support;

namespace PharmaStock.Tests.Medicines;

public class MedicineServiceTests
{
    private readonly AppDbContext _db = TestDb.Create();
    private readonly MedicineService _service;
    private readonly CategoryService _categories;
    private readonly Category _analgesics;

    public MedicineServiceTests()
    {
        var unitOfWork = TestDb.UnitOfWork(_db);
        var categoryRepository = new CategoryRepository(_db);
        _service = new MedicineService(new MedicineRepository(_db), categoryRepository, unitOfWork);
        _categories = new CategoryService(categoryRepository, unitOfWork);

        _analgesics = new Category { Name = "Analgesics" };
        _db.Add(_analgesics);
        _db.SaveChanges();
    }

    private SaveMedicineRequest Request(string name, string? barcode = null) => new()
    {
        Name = name,
        ActiveIngredient = name,
        Manufacturer = "Test Labs",
        Strength = "500 mg",
        DosageForm = DosageForm.Tablet,
        UnitPrice = 2.5m,
        Barcode = barcode,
        CategoryId = _analgesics.Id
    };

    [Fact]
    public async Task Create_ReturnsMedicineWithCategoryName()
    {
        var medicine = await _service.CreateAsync(Request("Paracetamol", "111"));

        Assert.True(medicine.Id > 0);
        Assert.Equal("Analgesics", medicine.CategoryName);
        Assert.True(medicine.IsActive);
    }

    [Fact]
    public async Task Create_WithDuplicateBarcode_ThrowsValidationException()
    {
        await _service.CreateAsync(Request("Paracetamol", "111"));

        var error = await Assert.ThrowsAsync<ValidationException>(() => _service.CreateAsync(Request("Ibuprofen", "111")));
        Assert.Contains("Barcode", error.Errors.Keys);
    }

    [Fact]
    public async Task Create_WithUnknownCategory_ThrowsValidationException()
    {
        var request = Request("Paracetamol");
        request.CategoryId = 999;

        await Assert.ThrowsAsync<ValidationException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task Delete_MedicineWithBatches_DeactivatesInsteadOfDeleting()
    {
        var medicine = await _service.CreateAsync(Request("Paracetamol"));
        _db.Add(new Batch { MedicineId = medicine.Id, BatchNumber = "B1", ExpirationDate = new DateOnly(2030, 1, 1), QuantityOnHand = 5, QuantityReceived = 5 });
        await _db.SaveChangesAsync();

        var result = await _service.DeleteAsync(medicine.Id);

        Assert.False(result.Deleted);
        Assert.True(result.Deactivated);
        Assert.False((await _service.GetByIdAsync(medicine.Id)).IsActive);
    }

    [Fact]
    public async Task Delete_MedicineWithoutHistory_RemovesIt()
    {
        var medicine = await _service.CreateAsync(Request("Paracetamol"));

        var result = await _service.DeleteAsync(medicine.Id);

        Assert.True(result.Deleted);
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(medicine.Id));
    }

    [Fact]
    public async Task Search_FiltersByActiveFlagAndPages()
    {
        for (var i = 1; i <= 3; i++)
            await _service.CreateAsync(Request($"Medicine {i}"));
        var inactive = Request("Old medicine");
        inactive.IsActive = false;
        await _service.CreateAsync(inactive);

        var page = await _service.SearchAsync(new MedicineQuery { IsActive = true, PageSize = 2 });

        Assert.Equal(3, page.TotalCount);
        Assert.Equal(2, page.Items.Count);
        Assert.Equal(2, page.TotalPages);
    }

    [Fact]
    public async Task DeleteCategory_ThatStillHasMedicines_Throws()
    {
        await _service.CreateAsync(Request("Paracetamol"));

        await Assert.ThrowsAsync<BusinessRuleException>(() => _categories.DeleteAsync(_analgesics.Id));
    }
}

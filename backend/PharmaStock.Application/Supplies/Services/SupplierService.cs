using PharmaStock.Application.Common;
using PharmaStock.Application.Common.Exceptions;
using PharmaStock.Application.Supplies.Dtos;
using PharmaStock.Application.Supplies.Interfaces;
using PharmaStock.Domain.Supplies;

namespace PharmaStock.Application.Supplies.Services;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _suppliers;
    private readonly ISupplyRepository _supplies;
    private readonly IUnitOfWork _unitOfWork;

    public SupplierService(ISupplierRepository suppliers, ISupplyRepository supplies, IUnitOfWork unitOfWork)
    {
        _suppliers = suppliers;
        _supplies = supplies;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<SupplierDto>> GetAllAsync(string? search, bool includeInactive, CancellationToken cancellationToken = default)
    {
        var suppliers = await _suppliers.GetAllAsync(search, includeInactive, cancellationToken);
        return suppliers.Select(s => s.ToDto()).ToList();
    }

    public async Task<SupplierDto> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        (await GetExistingAsync(id, cancellationToken)).ToDto();

    public async Task<SupplierDto> CreateAsync(SaveSupplierRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureUniqueNameAsync(request.Name, null, cancellationToken);

        var supplier = new Supplier();
        Apply(request, supplier);

        await _suppliers.AddAsync(supplier, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return supplier.ToDto();
    }

    public async Task<SupplierDto> UpdateAsync(int id, SaveSupplierRequest request, CancellationToken cancellationToken = default)
    {
        var supplier = await GetExistingAsync(id, cancellationToken);
        await EnsureUniqueNameAsync(request.Name, id, cancellationToken);

        Apply(request, supplier);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return supplier.ToDto();
    }

    public async Task<DeleteResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var supplier = await GetExistingAsync(id, cancellationToken);

        if (await _supplies.AnyForSupplierAsync(id, cancellationToken))
        {
            supplier.IsActive = false;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return DeleteResult.DeactivatedInstead(supplier.Name);
        }

        _suppliers.Remove(supplier);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return DeleteResult.Removed(supplier.Name);
    }

    private async Task<Supplier> GetExistingAsync(int id, CancellationToken cancellationToken) =>
        await _suppliers.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Supplier", id);

    private async Task EnsureUniqueNameAsync(string name, int? excludeId, CancellationToken cancellationToken)
    {
        if (await _suppliers.NameExistsAsync(name.Trim(), excludeId, cancellationToken))
            throw new ValidationException(nameof(SaveSupplierRequest.Name), $"A supplier named '{name.Trim()}' already exists.");
    }

    private static void Apply(SaveSupplierRequest request, Supplier supplier)
    {
        supplier.Name = request.Name.Trim();
        supplier.ContactPerson = Clean(request.ContactPerson);
        supplier.Email = Clean(request.Email);
        supplier.Phone = Clean(request.Phone);
        supplier.Address = Clean(request.Address);
        supplier.IsActive = request.IsActive;
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

using PharmaStock.Application.Common;
using PharmaStock.Application.Supplies.Dtos;

namespace PharmaStock.Application.Supplies.Interfaces;

public interface ISupplierService
{
    Task<IReadOnlyList<SupplierDto>> GetAllAsync(string? search, bool includeInactive, CancellationToken cancellationToken = default);

    Task<SupplierDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<SupplierDto> CreateAsync(SaveSupplierRequest request, CancellationToken cancellationToken = default);

    Task<SupplierDto> UpdateAsync(int id, SaveSupplierRequest request, CancellationToken cancellationToken = default);

    Task<DeleteResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

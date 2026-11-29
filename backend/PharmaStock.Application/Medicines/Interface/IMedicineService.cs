using PharmaStock.Application.Common;
using PharmaStock.Application.Medicines.Dtos;

namespace PharmaStock.Application.Medicines.Interfaces;

public interface IMedicineService
{
    Task<PagedResult<MedicineDto>> SearchAsync(MedicineQuery query, CancellationToken cancellationToken = default);

    Task<MedicineDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<MedicineDto> CreateAsync(SaveMedicineRequest request, CancellationToken cancellationToken = default);

    Task<MedicineDto> UpdateAsync(int id, SaveMedicineRequest request, CancellationToken cancellationToken = default);

    Task<DeleteResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

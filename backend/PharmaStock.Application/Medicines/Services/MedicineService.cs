using PharmaStock.Application.Common;
using PharmaStock.Application.Common.Exceptions;
using PharmaStock.Application.Medicines.Dtos;
using PharmaStock.Application.Medicines.Interfaces;
using PharmaStock.Domain.Medicines;

namespace PharmaStock.Application.Medicines.Services;

public class MedicineService : IMedicineService
{
    private readonly IMedicineRepository _medicines;
    private readonly ICategoryRepository _categories;
    private readonly IUnitOfWork _unitOfWork;

    public MedicineService(IMedicineRepository medicines, ICategoryRepository categories, IUnitOfWork unitOfWork)
    {
        _medicines = medicines;
        _categories = categories;
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<MedicineDto>> SearchAsync(MedicineQuery query, CancellationToken cancellationToken = default)
    {
        var (items, total) = await _medicines.SearchAsync(query, cancellationToken);
        return new PagedResult<MedicineDto>(items.Select(m => m.ToDto()).ToList(), total, query.Page, query.PageSize);
    }

    public async Task<MedicineDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var medicine = await GetExistingAsync(id, cancellationToken);
        return medicine.ToDto();
    }

    public async Task<MedicineDto> CreateAsync(SaveMedicineRequest request, CancellationToken cancellationToken = default)
    {
        await ValidateAsync(request, null, cancellationToken);

        var medicine = new Medicine();
        request.Apply(medicine);

        await _medicines.AddAsync(medicine, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return (await GetExistingAsync(medicine.Id, cancellationToken)).ToDto();
    }

    public async Task<MedicineDto> UpdateAsync(int id, SaveMedicineRequest request, CancellationToken cancellationToken = default)
    {
        var medicine = await GetExistingAsync(id, cancellationToken);
        await ValidateAsync(request, id, cancellationToken);

        request.Apply(medicine);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return (await GetExistingAsync(id, cancellationToken)).ToDto();
    }

    public async Task<DeleteResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var medicine = await GetExistingAsync(id, cancellationToken);

        if (await _medicines.HasDependentRecordsAsync(id, cancellationToken))
        {
            medicine.IsActive = false;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return DeleteResult.DeactivatedInstead(medicine.Name);
        }

        _medicines.Remove(medicine);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return DeleteResult.Removed(medicine.Name);
    }

    private async Task<Medicine> GetExistingAsync(int id, CancellationToken cancellationToken) =>
        await _medicines.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Medicine", id);

    private async Task ValidateAsync(SaveMedicineRequest request, int? existingId, CancellationToken cancellationToken)
    {
        if (await _categories.GetByIdAsync(request.CategoryId, cancellationToken) is null)
            throw new ValidationException(nameof(request.CategoryId), "The selected category does not exist.");

        if (!string.IsNullOrWhiteSpace(request.Barcode)
            && await _medicines.BarcodeExistsAsync(request.Barcode.Trim(), existingId, cancellationToken))
        {
            throw new ValidationException(nameof(request.Barcode), $"Barcode '{request.Barcode}' is already used by another medicine.");
        }
    }
}

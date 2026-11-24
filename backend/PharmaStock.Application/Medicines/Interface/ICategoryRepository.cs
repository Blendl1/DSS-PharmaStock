using PharmaStock.Application.Medicines.Dtos;
using PharmaStock.Domain.Medicines;

namespace PharmaStock.Application.Medicines.Interfaces;

public interface ICategoryRepository
{
    Task<IReadOnlyList<CategoryDto>> GetAllWithCountsAsync(CancellationToken cancellationToken = default);

    Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> NameExistsAsync(string name, int? excludeCategoryId, CancellationToken cancellationToken = default);

    Task<int> CountMedicinesAsync(int categoryId, CancellationToken cancellationToken = default);

    Task AddAsync(Category category, CancellationToken cancellationToken = default);

    void Remove(Category category);
}

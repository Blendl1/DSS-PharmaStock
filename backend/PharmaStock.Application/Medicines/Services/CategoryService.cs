using PharmaStock.Application.Common;
using PharmaStock.Application.Common.Exceptions;
using PharmaStock.Application.Medicines.Dtos;
using PharmaStock.Application.Medicines.Interfaces;
using PharmaStock.Domain.Medicines;

namespace PharmaStock.Application.Medicines.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categories;
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(ICategoryRepository categories, IUnitOfWork unitOfWork)
    {
        _categories = categories;
        _unitOfWork = unitOfWork;
    }

    public Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _categories.GetAllWithCountsAsync(cancellationToken);

    public async Task<CategoryDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await GetExistingAsync(id, cancellationToken);
        var count = await _categories.CountMedicinesAsync(id, cancellationToken);
        return new CategoryDto(category.Id, category.Name, category.Description, count);
    }

    public async Task<CategoryDto> CreateAsync(SaveCategoryRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureUniqueNameAsync(request.Name, null, cancellationToken);

        var category = new Category
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim()
        };

        await _categories.AddAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CategoryDto(category.Id, category.Name, category.Description, 0);
    }

    public async Task<CategoryDto> UpdateAsync(int id, SaveCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var category = await GetExistingAsync(id, cancellationToken);
        await EnsureUniqueNameAsync(request.Name, id, cancellationToken);

        category.Name = request.Name.Trim();
        category.Description = request.Description?.Trim();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await GetExistingAsync(id, cancellationToken);

        var medicineCount = await _categories.CountMedicinesAsync(id, cancellationToken);
        if (medicineCount > 0)
            throw new BusinessRuleException($"Category '{category.Name}' still contains {medicineCount} medicine(s). Move them to another category first.");

        _categories.Remove(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Category> GetExistingAsync(int id, CancellationToken cancellationToken) =>
        await _categories.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Category", id);

    private async Task EnsureUniqueNameAsync(string name, int? excludeId, CancellationToken cancellationToken)
    {
        if (await _categories.NameExistsAsync(name.Trim(), excludeId, cancellationToken))
            throw new ValidationException(nameof(SaveCategoryRequest.Name), $"A category named '{name.Trim()}' already exists.");
    }
}

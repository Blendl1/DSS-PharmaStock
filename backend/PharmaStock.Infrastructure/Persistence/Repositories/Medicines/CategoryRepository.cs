using Microsoft.EntityFrameworkCore;
using PharmaStock.Application.Medicines.Dtos;
using PharmaStock.Application.Medicines.Interfaces;
using PharmaStock.Domain.Medicines;

namespace PharmaStock.Infrastructure.Persistence.Repositories.Medicines;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _db;

    public CategoryRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetAllWithCountsAsync(CancellationToken cancellationToken = default) =>
        await _db.Set<Category>()
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Description, c.Medicines.Count))
            .ToListAsync(cancellationToken);

    public Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _db.Set<Category>().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<bool> NameExistsAsync(string name, int? excludeCategoryId, CancellationToken cancellationToken = default) =>
        _db.Set<Category>().AnyAsync(c => c.Name == name && c.Id != excludeCategoryId, cancellationToken);

    public Task<int> CountMedicinesAsync(int categoryId, CancellationToken cancellationToken = default) =>
        _db.Set<Medicine>().CountAsync(m => m.CategoryId == categoryId, cancellationToken);

    public async Task AddAsync(Category category, CancellationToken cancellationToken = default) =>
        await _db.Set<Category>().AddAsync(category, cancellationToken);

    public void Remove(Category category) => _db.Set<Category>().Remove(category);
}

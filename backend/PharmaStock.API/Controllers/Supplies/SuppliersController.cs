using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaStock.Application.Auth;
using PharmaStock.Application.Common;
using PharmaStock.Application.Supplies.Dtos;
using PharmaStock.Application.Supplies.Interfaces;

namespace PharmaStock.API.Controllers.Supplies;

[ApiController]
[Route("api/suppliers")]
[Authorize]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _suppliers;

    public SuppliersController(ISupplierService suppliers)
    {
        _suppliers = suppliers;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SupplierDto>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] bool includeInactive,
        CancellationToken cancellationToken) =>
        Ok(await _suppliers.GetAllAsync(search, includeInactive, cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SupplierDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await _suppliers.GetByIdAsync(id, cancellationToken));

    [HttpPost]
    [Authorize(Roles = Roles.Managers)]
    public async Task<ActionResult<SupplierDto>> Create(SaveSupplierRequest request, CancellationToken cancellationToken)
    {
        var supplier = await _suppliers.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = supplier.Id }, supplier);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Managers)]
    public async Task<ActionResult<SupplierDto>> Update(int id, SaveSupplierRequest request, CancellationToken cancellationToken) =>
        Ok(await _suppliers.UpdateAsync(id, request, cancellationToken));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<DeleteResult>> Delete(int id, CancellationToken cancellationToken) =>
        Ok(await _suppliers.DeleteAsync(id, cancellationToken));
}

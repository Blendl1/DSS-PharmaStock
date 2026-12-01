using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaStock.Application.Auth;
using PharmaStock.Application.Common;
using PharmaStock.Application.Medicines.Dtos;
using PharmaStock.Application.Medicines.Interfaces;

namespace PharmaStock.API.Controllers.Medicines;

[ApiController]
[Route("api/medicines")]
[Authorize]
public class MedicinesController : ControllerBase
{
    private readonly IMedicineService _medicines;

    public MedicinesController(IMedicineService medicines)
    {
        _medicines = medicines;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<MedicineDto>>> Search([FromQuery] MedicineQuery query, CancellationToken cancellationToken) =>
        Ok(await _medicines.SearchAsync(query, cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MedicineDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await _medicines.GetByIdAsync(id, cancellationToken));

    [HttpPost]
    [Authorize(Roles = Roles.Managers)]
    public async Task<ActionResult<MedicineDto>> Create(SaveMedicineRequest request, CancellationToken cancellationToken)
    {
        var medicine = await _medicines.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = medicine.Id }, medicine);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Managers)]
    public async Task<ActionResult<MedicineDto>> Update(int id, SaveMedicineRequest request, CancellationToken cancellationToken) =>
        Ok(await _medicines.UpdateAsync(id, request, cancellationToken));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<DeleteResult>> Delete(int id, CancellationToken cancellationToken) =>
        Ok(await _medicines.DeleteAsync(id, cancellationToken));
}

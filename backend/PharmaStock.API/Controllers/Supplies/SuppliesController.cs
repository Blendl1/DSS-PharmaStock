using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaStock.Application.Auth;
using PharmaStock.Application.Common;
using PharmaStock.Application.Supplies.Dtos;
using PharmaStock.Application.Supplies.Interfaces;

namespace PharmaStock.API.Controllers.Supplies;

[ApiController]
[Route("api/supplies")]
[Authorize]
public class SuppliesController : ControllerBase
{
    private readonly ISupplyService _supplies;

    public SuppliesController(ISupplyService supplies)
    {
        _supplies = supplies;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<SupplyListItemDto>>> Search([FromQuery] SupplyQuery query, CancellationToken cancellationToken) =>
        Ok(await _supplies.SearchAsync(query, cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SupplyDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await _supplies.GetByIdAsync(id, cancellationToken));

    [HttpPost]
    [Authorize(Roles = Roles.Managers)]
    public async Task<ActionResult<SupplyDto>> Create(SaveSupplyRequest request, CancellationToken cancellationToken)
    {
        var supply = await _supplies.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = supply.Id }, supply);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Managers)]
    public async Task<ActionResult<SupplyDto>> Update(int id, SaveSupplyRequest request, CancellationToken cancellationToken) =>
        Ok(await _supplies.UpdateAsync(id, request, cancellationToken));

    [HttpPost("{id:int}/cancel")]
    [Authorize(Roles = Roles.Managers)]
    public async Task<ActionResult<SupplyDto>> Cancel(int id, CancellationToken cancellationToken) =>
        Ok(await _supplies.CancelAsync(id, cancellationToken));

    [HttpPost("{id:int}/receive")]
    [Authorize(Roles = Roles.Managers)]
    public async Task<ActionResult<SupplyDto>> Receive(int id, ReceiveSupplyRequest request, CancellationToken cancellationToken) =>
        Ok(await _supplies.ReceiveAsync(id, request, cancellationToken));
}

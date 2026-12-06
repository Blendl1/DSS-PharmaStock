using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaStock.Application.Auth;
using PharmaStock.Application.Inventory.Dtos;
using PharmaStock.Application.Inventory.Interfaces;

namespace PharmaStock.API.Controllers.Inventory;

[ApiController]
[Route("api/batches")]
[Authorize]
public class BatchesController : ControllerBase
{
    private readonly IInventoryService _inventory;
    private readonly IExpirationService _expiration;

    public BatchesController(IInventoryService inventory, IExpirationService expiration)
    {
        _inventory = inventory;
        _expiration = expiration;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BatchDto>>> Search([FromQuery] BatchQuery query, CancellationToken cancellationToken) =>
        Ok(await _inventory.GetBatchesAsync(query, cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BatchDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await _inventory.GetBatchAsync(id, cancellationToken));

    [HttpPost]
    [Authorize(Roles = Roles.Managers)]
    public async Task<ActionResult<BatchDto>> Create(CreateBatchRequest request, CancellationToken cancellationToken)
    {
        var batch = await _inventory.AddBatchAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = batch.Id }, batch);
    }

    [HttpPost("{id:int}/adjust")]
    [Authorize(Roles = Roles.Managers)]
    public async Task<ActionResult<BatchDto>> Adjust(int id, AdjustBatchRequest request, CancellationToken cancellationToken) =>
        Ok(await _inventory.AdjustBatchAsync(id, request, cancellationToken));

    [HttpPost("{id:int}/remove-expired")]
    [Authorize(Roles = Roles.Managers)]
    public async Task<ActionResult<BatchDto>> RemoveExpired(int id, RemoveBatchRequest request, CancellationToken cancellationToken) =>
        Ok(await _expiration.RemoveExpiredBatchAsync(id, request.Reason, cancellationToken));
}

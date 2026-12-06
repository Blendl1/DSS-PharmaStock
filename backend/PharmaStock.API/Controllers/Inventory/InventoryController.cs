using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaStock.Application.Auth;
using PharmaStock.Application.Common;
using PharmaStock.Application.Inventory.Dtos;
using PharmaStock.Application.Inventory.Interfaces;

namespace PharmaStock.API.Controllers.Inventory;

[ApiController]
[Route("api/inventory")]
[Authorize]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventory;

    public InventoryController(IInventoryService inventory)
    {
        _inventory = inventory;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StockOverviewItemDto>>> GetOverview([FromQuery] InventoryQuery query, CancellationToken cancellationToken) =>
        Ok(await _inventory.GetOverviewAsync(query, cancellationToken));

    [HttpGet("{medicineId:int}")]
    public async Task<ActionResult<MedicineStockDto>> GetMedicineStock(int medicineId, CancellationToken cancellationToken) =>
        Ok(await _inventory.GetMedicineStockAsync(medicineId, cancellationToken));

    [HttpPut("{medicineId:int}/settings")]
    [Authorize(Roles = Roles.Managers)]
    public async Task<ActionResult<MedicineStockDto>> UpdateSettings(int medicineId, SetMinimumStockRequest request, CancellationToken cancellationToken) =>
        Ok(await _inventory.SetMinimumStockAsync(medicineId, request, cancellationToken));

    /// <summary>Takes stock out for a sale or prescription. Every signed-in role may dispense.</summary>
    [HttpPost("dispense")]
    public async Task<ActionResult<DispenseResultDto>> Dispense(DispenseRequest request, CancellationToken cancellationToken) =>
        Ok(await _inventory.DispenseAsync(request, cancellationToken));

    [HttpGet("movements")]
    public async Task<ActionResult<PagedResult<StockMovementDto>>> GetMovements([FromQuery] MovementQuery query, CancellationToken cancellationToken) =>
        Ok(await _inventory.GetMovementsAsync(query, cancellationToken));
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaStock.Application.Auth;
using PharmaStock.Application.Inventory.Dtos;
using PharmaStock.Application.Inventory.Interfaces;

namespace PharmaStock.API.Controllers.Inventory;

[ApiController]
[Route("api/expiration")]
[Authorize]
public class ExpirationController : ControllerBase
{
    private readonly IExpirationService _expiration;

    public ExpirationController(IExpirationService expiration)
    {
        _expiration = expiration;
    }

    [HttpGet("expiring")]
    public async Task<ActionResult<IReadOnlyList<BatchDto>>> GetExpiring([FromQuery] int? days, CancellationToken cancellationToken) =>
        Ok(await _expiration.GetExpiringAsync(days, cancellationToken));

    [HttpGet("expired")]
    public async Task<ActionResult<IReadOnlyList<BatchDto>>> GetExpired(CancellationToken cancellationToken) =>
        Ok(await _expiration.GetExpiredAsync(cancellationToken));

    [HttpPost("check")]
    [Authorize(Roles = Roles.Managers)]
    public async Task<ActionResult<ExpirationCheckResultDto>> RunCheck(CancellationToken cancellationToken) =>
        Ok(await _expiration.RunCheckAsync(cancellationToken));

    [HttpPost("remove-all")]
    [Authorize(Roles = Roles.Managers)]
    public async Task<ActionResult<object>> RemoveAllExpired(CancellationToken cancellationToken) =>
        Ok(new { removedBatches = await _expiration.RemoveAllExpiredAsync(cancellationToken) });
}

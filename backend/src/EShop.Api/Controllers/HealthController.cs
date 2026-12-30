using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EShop.Application.Common;
using EShop.Application.Ports;
using EShop.Domain.Common;

namespace EShop.Api.Controllers;

[ApiController]
[Route("api/v1/health")]
[AllowAnonymous]
public sealed class HealthController : ControllerBase
{
    private readonly IDatabaseHealthChecker _databaseHealthChecker;
    private readonly TimeProvider _timeProvider;

    public HealthController(IDatabaseHealthChecker databaseHealthChecker, TimeProvider timeProvider)
    {
        _databaseHealthChecker = databaseHealthChecker;
        _timeProvider = timeProvider;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<object>>> CheckAsync(CancellationToken cancellationToken)
    {
        bool isReachable = await _databaseHealthChecker.CanConnectAsync(cancellationToken);

        if (!isReachable)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, ApiResponse<object>.Fail(ErrorCodes.InternalError, "資料庫連線異常"));
        }

        return Ok(ApiResponse<object>.Ok(new { status = "Healthy", database = "Connected", timestamp = _timeProvider.GetUtcNow() }));
    }
}

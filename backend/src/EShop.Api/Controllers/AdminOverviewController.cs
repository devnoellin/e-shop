using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EShop.Application.Common;
using EShop.Application.Features.AdminOverview;

namespace EShop.Api.Controllers;

[ApiController]
[Route("api/v1/admin")]
[Authorize(Roles = "Admin")]
public sealed class AdminOverviewController : ControllerBase
{
    private readonly AdminOverviewService _adminOverviewService;

    public AdminOverviewController(AdminOverviewService adminOverviewService)
    {
        _adminOverviewService = adminOverviewService;
    }

    [HttpGet("overview")]
    public async Task<ActionResult<ApiResponse<AdminOverviewDto>>> GetOverview(CancellationToken cancellationToken)
    {
        AdminOverviewDto overview = await _adminOverviewService.GetOverviewAsync(cancellationToken);

        return Ok(ApiResponse<AdminOverviewDto>.Ok(overview, HttpContext.TraceIdentifier));
    }
}

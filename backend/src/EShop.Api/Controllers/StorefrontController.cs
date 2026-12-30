using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using EShop.Api.Extensions;
using EShop.Application.Common;
using EShop.Application.Features.Storefront;

namespace EShop.Api.Controllers;

[ApiController]
[Route("api/v1/storefront")]
public sealed class StorefrontController : ControllerBase
{
    private readonly StorefrontQueryService _storefrontService;

    public StorefrontController(StorefrontQueryService storefrontService) => _storefrontService = storefrontService;

    [HttpGet("home")]
    [AllowAnonymous]
    [OutputCache(PolicyName = "PublicStorefront")]
    public async Task<ActionResult<ApiResponse<StorefrontHomeDto>>> GetHome(CancellationToken cancellationToken)
    {
        StorefrontHomeDto result = await _storefrontService.GetHomeAsync(User.TryGetUserId(), cancellationToken);

        return Ok(ApiResponse<StorefrontHomeDto>.Ok(result, HttpContext.TraceIdentifier));
    }
}

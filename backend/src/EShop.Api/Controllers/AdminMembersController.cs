using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EShop.Application.Common;
using EShop.Application.Features.AdminMembers;

namespace EShop.Api.Controllers;

[ApiController]
[Route("api/v1/admin")]
[Authorize(Roles = "Admin")]
public sealed class AdminMembersController : ControllerBase
{
    private readonly AdminMembersService _adminMembersService;

    public AdminMembersController(AdminMembersService adminMembersService)
    {
        _adminMembersService = adminMembersService;
    }

    [HttpGet("members")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<AdminMemberDto>>>> GetMembers(CancellationToken cancellationToken)
    {
        IReadOnlyList<AdminMemberDto> members = await _adminMembersService.GetMembersAsync(cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<AdminMemberDto>>.Ok(members, HttpContext.TraceIdentifier));
    }

    [HttpPut("members/{id:guid}")]
    public async Task<ActionResult<ApiResponse<AdminMemberDto>>> UpdateMember(
        Guid id,
        [FromBody] UpdateMemberRequest request,
        CancellationToken cancellationToken)
    {
        AdminMemberDto updated = await _adminMembersService.UpdateMemberAsync(id, request, cancellationToken);

        return Ok(ApiResponse<AdminMemberDto>.Ok(updated, HttpContext.TraceIdentifier));
    }
}

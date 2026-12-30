using System.ComponentModel.DataAnnotations;

namespace EShop.Application.Features.AdminMembers;

public sealed record AdminMemberDto(
    Guid Id,
    string Email,
    string DisplayName,
    string Phone,
    string Role,
    bool IsActive,
    DateTimeOffset CreatedAt);

public sealed record UpdateMemberRequest(
    [Required, StringLength(32)] string Role,
    bool IsActive);

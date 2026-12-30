using EShop.Application.Ports;
using EShop.Domain.Accounts;
using EShop.Domain.Common;

namespace EShop.Application.Features.AdminMembers;

public sealed class AdminMembersService
{
    private readonly IAdminMemberRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public AdminMembersService(
        IAdminMemberRepository repository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<AdminMemberDto>> GetMembersAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<UserAccount> members = await _repository.GetAllMembersAsync(cancellationToken);

        return members.Select(MapMember).ToList();
    }

    public async Task<AdminMemberDto> UpdateMemberAsync(
        Guid id,
        UpdateMemberRequest request,
        CancellationToken cancellationToken = default)
    {
        UserAccount member = await _repository.FindMemberAsync(id, cancellationToken)
            ?? throw new DomainException(ErrorCodes.NotFound, "找不到指定會員", 404);

        if (!Enum.TryParse<UserRole>(request.Role, true, out UserRole parsedRole))
        {
            throw new DomainException(ErrorCodes.ValidationError, "無效的角色權限", 400);
        }

        DateTimeOffset now = _timeProvider.GetUtcNow();

        member.SetRole(parsedRole, now);
        member.SetActiveStatus(request.IsActive, now);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapMember(member);
    }

    private static AdminMemberDto MapMember(UserAccount member) =>
        new(member.Id, member.Email, member.DisplayName, member.Phone, member.Role.ToString(), member.IsActive, member.CreatedAt);
}

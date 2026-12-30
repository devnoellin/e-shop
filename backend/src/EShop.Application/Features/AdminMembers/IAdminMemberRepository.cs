using EShop.Domain.Accounts;

namespace EShop.Application.Features.AdminMembers;

public interface IAdminMemberRepository
{
    Task<IReadOnlyList<UserAccount>> GetAllMembersAsync(CancellationToken cancellationToken = default);
    Task<UserAccount?> FindMemberAsync(Guid id, CancellationToken cancellationToken = default);
}

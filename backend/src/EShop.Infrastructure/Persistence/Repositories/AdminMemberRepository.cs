using Microsoft.EntityFrameworkCore;
using EShop.Application.Features.AdminMembers;
using EShop.Domain.Accounts;

namespace EShop.Infrastructure.Persistence.Repositories;

public sealed class AdminMemberRepository : IAdminMemberRepository
{
    private readonly AppDbContext _dbContext;

    public AdminMemberRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<UserAccount>> GetAllMembersAsync(CancellationToken cancellationToken = default) =>
        await _dbContext.UserAccounts
            .AsNoTracking()
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<UserAccount?> FindMemberAsync(Guid id, CancellationToken cancellationToken = default) =>
        _dbContext.UserAccounts.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
}

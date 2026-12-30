using EShop.Application.Ports;

namespace EShop.Infrastructure.Persistence;

public sealed class DatabaseHealthChecker : IDatabaseHealthChecker
{
    private readonly AppDbContext _dbContext;

    public DatabaseHealthChecker(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<bool> CanConnectAsync(CancellationToken cancellationToken = default) =>
        _dbContext.Database.CanConnectAsync(cancellationToken);
}

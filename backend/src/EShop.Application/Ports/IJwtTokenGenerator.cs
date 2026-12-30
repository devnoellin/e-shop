using EShop.Domain.Accounts;

namespace EShop.Application.Ports;

public interface IJwtTokenGenerator
{
    (string AccessToken, DateTimeOffset ExpiresAt) GenerateAccessToken(UserAccount account);
    string GenerateRefreshToken();
}

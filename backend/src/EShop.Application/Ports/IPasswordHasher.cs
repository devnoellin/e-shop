namespace EShop.Application.Ports;

public interface IPasswordHasher
{
    string HashPassword(string plainPassword);

    bool VerifyPassword(string plainPassword, string passwordHash);
}

using System.Security.Cryptography;
using System.Text;

namespace DAccess.Models;

public static class PasswordHelper
{
    // Generates a random 16 byte salt
    public static string GenerateSalt()
    {
        var saltBytes = new byte[16];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(saltBytes);
        return Convert.ToBase64String(saltBytes);
    }

    // Hashes password + salt using SHA256
    public static string HashPassword(string password, string salt)
    {
        var combined = password + salt;
        var bytes = Encoding.UTF8.GetBytes(combined);
        var hash = SHA256.HashData(bytes);
        return Convert.ToBase64String(hash);
    }

    // Verifies incoming password against stored hash and salt
    public static bool VerifyPassword(string password, string storedHash, string storedSalt)
    {
        var hash = HashPassword(password, storedSalt);
        return hash == storedHash;
    }
}
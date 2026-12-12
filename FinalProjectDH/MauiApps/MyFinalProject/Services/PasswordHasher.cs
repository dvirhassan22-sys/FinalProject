using System.Security.Cryptography;
using System.Text;

namespace MyFinalProject.Services;

/// <summary>הצפנת סיסמאות (SHA-256) – הסיסמה לעולם לא נשמרת כטקסט גלוי.</summary>
public static class PasswordHasher
{
    public static string Hash(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password ?? string.Empty));
        return Convert.ToHexString(bytes);
    }

    public static bool Verify(string password, string hash) => Hash(password) == hash;
}

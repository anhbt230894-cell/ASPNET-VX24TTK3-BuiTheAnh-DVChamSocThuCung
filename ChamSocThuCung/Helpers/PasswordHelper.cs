using System.Security.Cryptography;
using System.Text;

namespace ChamSocThuCung.Helpers;

public static class PasswordHelper
{
    public static string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);
    public static bool Verify(string password, string hash) =>
        Encoding.UTF8.GetByteCount(password) <= 72 && BCrypt.Net.BCrypt.Verify(password, hash);
    public static string Fingerprint(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}

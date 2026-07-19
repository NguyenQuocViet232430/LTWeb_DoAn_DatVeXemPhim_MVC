using System.Security.Cryptography;
using System.Text;

public static class MaHoaHelper
{
    public static string MaHoaSHA256(string chuoi)
    {
        using (SHA256 sha = SHA256.Create())
        {
            var bytes = Encoding.UTF8.GetBytes(chuoi);
            var hashBytes = sha.ComputeHash(bytes);
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
        }
    }
}

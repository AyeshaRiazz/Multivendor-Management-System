using System;
using System.Security.Cryptography;
using System.Text;

namespace MultiVendorSystem.Helpers
{
    /// <summary>
    /// Simple password-hashing utility (SHA-256).
    /// </summary>
    public static class PasswordHelper
    {
        public static string Hash(string plainText)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plainText));

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    sb.Append(bytes[i].ToString("x2"));
                }

                return sb.ToString();
            }
        }

        public static bool Verify(string plainText, string hash)
        {
            return Hash(plainText) == hash;
        }
    }
}
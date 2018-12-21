using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace testXamarin.Services
{
    public static class CryptoService
    {
		public static string HashSHA512(this string value, string salt)
		{
			using (var sha = SHA512.Create())
			{
				return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(string.Concat(value,salt))));
			}
		}
	}
}

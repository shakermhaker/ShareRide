using ShareRide.Application.Abstractions.Authentication;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace ShareRide.Infrastructure.Authentication
{
    internal sealed class VerificationCodeService : IVerificationCodeService
    {
        private readonly byte[] _key;

        public VerificationCodeService(string secretKey)
        {
            _key = Convert.FromBase64String(secretKey);
        }

        public string GenerateCode() =>
            RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

        public string HashCode(string code) =>
            Convert.ToBase64String(ComputeHash(code));

        public bool VerifyCode(string code, string codeHash) =>
            CryptographicOperations.FixedTimeEquals(ComputeHash(code), Convert.FromBase64String(codeHash));

        private byte[] ComputeHash(string code) =>
            HMACSHA256.HashData(_key, Encoding.UTF8.GetBytes(code));
    }
}

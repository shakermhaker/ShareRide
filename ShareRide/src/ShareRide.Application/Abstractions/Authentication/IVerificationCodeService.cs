using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Application.Abstractions.Authentication
{
    public interface IVerificationCodeService
    {
        string GenerateCode();                          // "482913"
        string HashCode(string code);                   // HMAC-SHA256 sonucu
        bool VerifyCode(string code, string codeHash);  // tekrar hash'le + sabit sürede karşılaştır
    }
}

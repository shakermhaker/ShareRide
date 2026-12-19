using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Domain.Errors
{
    public enum ErrorType
    {
        Validation, // 400 – gelen veri hatalı
        Conflict,   // 409 – istek doğru ama mevcut durum buna izin vermiyor
        Forbidden,  // 403 – bu kayıt üzerinde yetkin yok, //bu biraz sıkınıtlı mesaj chatinin olup olmadığını bilir bu hatayı alırsa deneyen biri
        NotFound,    // 404 – kayıt yok
        Unauthorized, // 401 – oturum geçersiz

    }
}

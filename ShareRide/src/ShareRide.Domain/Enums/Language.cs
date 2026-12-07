using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Domain.Enums
{

    //dili enum olarak tanımladım tarayıcının dili neyse o kullanılacak kullanıcı isterse değiştirebilir gidip tablo açmanın anlamı yok 
    //dil değişikliği için api çağrısı yapılacak ve kullanıcıya ait dil bilgisi güncellenecek
    //hem ingilizce hem türkçe arayüz için var 
    public enum Language
    {
        Tr,
        En
    }
}

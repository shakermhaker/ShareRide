# Taksi Paylaşım Uygulaması

## Proje özeti
İki kişi aynı güzergâhta (veya yol üstünde) giderken birlikte taksiye binip ücreti bölüşsün diye onları eşleştiren bir uygulama. Uygulama taşıma yapmaz, taksi çağırmaz, ücret toplamaz. Amaç para kazanmak değil. Bu proje aynı zamanda bir öğrenme projesi.

## Akış
1. Kullanıcı A noktasından B noktasına gideceğini işaretler (Uber'deki gibi) ve hangi taksi uygulamasını kullanacağını seçer (Martı, Uber, Yandex Go vb.).
2. İkinci kullanıcı da aynı adımları yapar.
3. İki kullanıcı da "partner bul"a basar. Aynı uygulamayı seçmiş, benzer/çevre yerlere giden ve birbirinin yolu üzerinde olan kişiler eşleştirilir.
4. Eşleşenler uygulama içinde mesajlaşır (SignalR, sonraki aşamada). Yolculuk bitince ikisi de "yolculuk bitti"yi işaretler, ödemeyi kendi aralarında konuştukları gibi bölüşürler.
5. Güvenlik için ücretin bölüşüldüğine dair dekont yüklemeleri istenir.

## Teknoloji
- Frontend: React
- Backend: .NET, Clean Architecture
- Veritabanı: PostgreSQL (EF Core ile)
- Mesajlaşma: SignalR (şimdilik kapsam dışı, sonra yapılacak)

## Çalışma kuralları (önemli)
- Ben Clean Architecture'ı bilmiyorum, bu projeyle öğreneceğim. Sadece N-tier biliyorum.
- Katmanlar kurulurken her adımı ve her katmanın sebebini anlat.
- Dosya oluşturmadan veya değiştirmeden önce ne yapacağını açıkla ve onayımı bekle.
- Veritabanı konusunda güçlüyüm. Tabloları tek başına tasarlama, benimle tartışarak çıkar.

## Yol haritası
1. Clean Architecture katmanlarını kur (Visual Studio, adım adım, anlatarak).
2. Veritabanı tablolarını birlikte tartışarak tasarla.
3. Eşleştirme mantığı, ardından diğer özellikler.

## Hukuki ve veri notları
- Sadece ruhsatlı taksi uygulamalarını destekle. Özel araç sürücüsü modeli yok.
- Uygulama ücret toplamaz, sadece bölüşümü gösterir.
- Konum, kimlik, mesaj ve dekont kişisel veridir (KVKK). Aydınlatma metni gerekir; dekontlarda kart/hesap bilgisi saklama, mümkünse sadece "ödendi" kanıtını tut.

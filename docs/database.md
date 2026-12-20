# Veritabanı Tasarımı

PostgreSQL + PostGIS, EF Core (Npgsql + NetTopologySuite) ile.

## Genel kurallar

- **Ortak kolonlar (BaseEntity):** Her tabloda `CreatedAt` (timestamptz, UTC), `IsDeleted` (bool) ve `DeletedAt` (timestamptz, null) bulunur. Tablo tanımlarında tekrar yazılmaz. "Yüklenme" ve "gönderilme" zamanı da `CreatedAt`'tir.
- **Soft delete:** Hiçbir kayıt fiziksel olarak silinmez, `IsDeleted` / `DeletedAt` ile işaretlenir. Ortak kolonlar bir base entity'de tutulacak, EF Core'da global query filter ile silinmiş kayıtlar otomatik gizlenecek.
- **KVKK:** Soft delete edilmiş kişisel veriler (konum, mesaj, dekont, kimlik) belirli bir süre sonra kalıcı olarak silinecek veya anonimleştirilecek. Bunun için zamanlanmış bir iş yazılacak (süre henüz belirlenmedi).
- **Konum:** Koordinatlar ayrı lat/lng kolonlarında değil, sadece PostGIS `geography` tiplerinde tutulur. Eşleştirme hesapları (mesafe, rota üzerinde olma) veritabanında PostGIS fonksiyonlarıyla yapılır. Google Maps sadece adres → koordinat ve rota çizgisi üretmek için kullanılır.
- **Zamanlar:** Tüm zaman kolonları `timestamptz`.
- **Primary key:** Tüm tablolarda `Guid` v7 (`Guid.CreateVersion7()`, uygulama tarafında üretilir). Zamana göre sıralı olduğu için B-tree index'i parçalamaz, tahmin edilemediği için endpoint'lerde ID denenerek başkasının kaydına ulaşılamaz. Tek istisna lookup tablosu **RideApps**: `int`.
- **Enum'lar:** C#'ta `enum`, veritabanında `text` + `CHECK` kısıtı (EF Core'da `HasConversion<string>()`). Veritabanını okurken anlamı görünsün diye int kullanılmaz. Durum değerleri kodun davranışını belirlediği için ayrı type/lookup tablosu açılmaz. Değerler veri olduğunda (RideApps gibi) tablo kullanılır.

## Tablolar

### Users
| Kolon | Tip | Kısıt / Not |
|---|---|---|
| Id | PK | |
| FirstName | varchar(100) | Eşleşen kişiye gösterilen tek bilgi |
| LastName | varchar(100) | Sadece kayıtta alınır, kimseye gösterilmez |
| Email | varchar(254) | UNIQUE (silinmemişler arasında) |
| PhoneNumber | varchar(20) | UNIQUE (silinmemişler arasında) |
| IsEmailVerified | bool | İlk kod doğrulandığında true |
| PreferredLanguage | enum (text + CHECK) | `Tr`, `En`. Kayıtta tarayıcı dilinden gelir, kullanıcı değiştirebilir. Sunucunun gönderdiği e-posta/bildirimlerin dili |
| TermsVersion | int, null | Kabul edilen Kullanım Koşulları sürümü |
| TermsAcceptedAt | timestamptz, null | Kabul zamanı (KVKK/sözleşme ispatı) |
| PrivacyNoticeVersion | int, null | Kabul sırasında gösterilen aydınlatma metni sürümü |

Yasal metin sürümleri: Kullanım Koşulları kabul edilir; aydınlatma metni için onay alınmaz, sadece hangi sürümün gösterildiği tutulur. Yürürlükteki sürümler `Domain/Common/LegalDocuments.cs` içinde (frontend `src/legal/documents.ts` ile aynı olmalı). Bilerek basit tutuldu: sadece **son** kabul saklanır, geçmiş tutulmaz. Kullanıcı sayısı artınca veya açık rıza gerekince ayrı `LegalDocuments` + `UserAcceptances` tablolarına geçilecek. Kolonlar null: bu alanlar eklenmeden önce kayıt olan kullanıcılarda değer yok.

E-posta ve telefon unique index'leri `WHERE "IsDeleted" = false` filtrelidir: Hesabını silen kişi aynı bilgilerle tekrar kayıt olabilir.

Giriş şifresizdir: kullanıcı e-postasına gelen kodla giriş yapar (ileride SMS'e geçilecek). Kayıt formu gönderildiğinde kullanıcı `IsEmailVerified = false` olarak oluşturulur.

### VerificationCodes
| Kolon | Tip | Kısıt / Not |
|---|---|---|
| Id | PK | |
| UserId | FK → Users | |
| CodeHash | text | Kodun kendisi değil hash'i saklanır |
| ExpiresAt | timestamptz | |
| AttemptCount | int | Yanlış deneme sayısı, limit aşılınca kod geçersiz |
| UsedAt | timestamptz, null | null = kullanılmamış |

- Kod 6 haneli, 10 dakika geçerli, en fazla 5 yanlış deneme (`VerificationCode.Lifetime`, `MaxAttempts`).
- Hash: HMAC-SHA256, gizli anahtar User Secrets'ta. 6 haneli kodun sadece 1 milyon olasılığı olduğu için anahtarsız hash denenerek kırılabilirdi.

### RefreshTokens
| Kolon | Tip | Kısıt / Not |
|---|---|---|
| Id | PK | |
| UserId | FK → Users | Normal index (unique değil): her oturum/cihaz ayrı satır |
| TokenHash | text | UNIQUE. SHA-256 (token 32 rastgele byte, anahtar gerekmez). Refresh isteğinde bununla aranır |
| ExpiresAt | timestamptz | Oluşturulma + 30 gün |
| RevokedAt | timestamptz, null | null = aktif |
| DeviceInfo | varchar(512), null | Ham User-Agent. Okunabilir hale getirme gösterim anında yapılır |

- Access token (JWT, 15 dk) veritabanında tutulmaz. Refresh token iptal edilebilsin diye tutulur.
- Her refresh'te rotation: o cihazın satırı `RevokedAt` ile iptal edilir, yeni satır eklenir. Diğer cihazlar etkilenmez.
- Çıkış: o cihazın satırı iptal. Tüm cihazlardan çıkış / hesap silme: kullanıcının tüm aktif satırları iptal.
- İki token da HttpOnly + Secure cookie. Refresh cookie'sinin `Path`'i `/api/auth`: sadece auth endpoint'lerine (refresh, logout) gider, diğer isteklerde dolaşmaz.
- IP adresi saklanmaz (KVKK). DeviceInfo aydınlatma metninde belirtilmeli.

### RideApps
| Kolon | Tip | Kısıt / Not |
|---|---|---|
| Id | PK, int | |
| Name | varchar(50) | UNIQUE (Martı, Uber, Yandex Go…) |

Sadece ruhsatlı taksi uygulamaları eklenir.

### Rides
| Kolon | Tip | Kısıt / Not |
|---|---|---|
| Id | PK | |
| UserId | FK → Users | Talebin sahibi |
| PickupLocation | geography(Point) | |
| PickupAddress | text | Google `formatted_address` |
| PickupPlaceId | text | Google `place_id` |
| DropoffLocation | geography(Point) | |
| DropoffAddress | text | |
| DropoffPlaceId | text | |
| Route | geography(LineString) | Google Routes API'den gelen rota |
| DepartureTime | timestamptz | Anlık talepte oluşturulma anı, ileri tarihli talepte seçilen zaman |
| IsScheduled | bool | false = anlık "şimdi partner bul", true = ileri tarihli |
| Status | enum | `Searching`, `Matched`, `Completed`, `Cancelled` |

Konum kolonlarına GiST index konacak. Eski talepler ayrı bir "süresi doldu" durumu yerine eşleştirme sorgusunda `DepartureTime` filtresiyle dışarıda kalır.

### RideRideApps (ara tablo)
| Kolon | Tip | Kısıt / Not |
|---|---|---|
| Id | PK | Ara tablonun da kendi Id'si var |
| RideId | FK → Rides | |
| RideAppId | FK → RideApps | |

- Kullanıcı bir talep için birden fazla taksi uygulaması seçebilir.
- Aynı uygulama aynı talebe iki kez eklenemez:
  ```sql
  CREATE UNIQUE INDEX ... ON "RideRideApps" ("RideId", "RideAppId") WHERE "IsDeleted" = false;
  ```
- C#'ta ayrı bir entity (`RideRideApp`). Sadece Ride (aggregate root) tarafından oluşturulur.

### MatchedRides
| Kolon | Tip | Kısıt / Not |
|---|---|---|
| Id | PK | |
| Ride1Id | FK → Rides | |
| Ride2Id | FK → Rides | |
| Status | enum | `Active`, `Completed`, `Cancelled` |
| CancelledByUserId | FK → Users, null | |
| CompletedAt | timestamptz, null | |
| CancelledAt | timestamptz, null | |

- Şimdilik eşleşme 2 kişilik. İleride 3 kişiye çıkılabilir.
- Bir Ride aynı anda sadece **bir aktif** eşleşmede olabilir:
  ```sql
  CREATE UNIQUE INDEX ... ON "MatchedRides" ("Ride1Id") WHERE "Status" = 'Active';
  CREATE UNIQUE INDEX ... ON "MatchedRides" ("Ride2Id") WHERE "Status" = 'Active';
  ```
  Bir Ride'ın bir eşleşmede Ride1, diğerinde Ride2 olması durumu uygulama tarafında kontrol edilir.
- Kullanıcıların "bitti" bilgisi ayrı kolonda tutulmaz. Receipts'te geçerli dekontu olan kullanıcı yolculuğu bitirmiş sayılır. İki kullanıcının da dekontu olunca `Status = Completed`.

**İptal akışı:** A eşleşmeyi iptal ederse:
- MatchedRides → `Cancelled`, `CancelledByUserId = A`
- A'nın Ride'ı → `Cancelled`
- B'nin Ride'ı → tekrar `Searching` (aynı satır yeniden aramaya girer)

### Receipts
| Kolon | Tip | Kısıt / Not |
|---|---|---|
| Id | PK | |
| MatchedRideId | FK → MatchedRides | |
| UserId | FK → Users | Dekontu yükleyen |
| FilePath | text | Dosya diskte/depolamada, burada sadece yolu |

- Kullanıcı yanlış dosya yüklerse yenisini yükleyebilir. Eskisi soft delete edilir.
- Eşleşme tamamlandıktan sonra da (24 saat içinde) dekont **değiştirilebilir**. Yeni dekont eklenemez, sadece mevcut olan değiştirilir.
- Dekontu ekleme ve eşleşmeyi tamamlama `MatchedRide.AddReceipt(...)` üzerinden yapılır (Receipt, MatchedRide aggregate'inin parçası).
- Her kullanıcının her eşleşmede tek geçerli dekontu olur:
  ```sql
  CREATE UNIQUE INDEX ... ON "Receipts" ("MatchedRideId", "UserId") WHERE "IsDeleted" = false;
  ```
- KVKK: Dekontlarda kart/hesap bilgisi saklanmaz. Mümkünse sadece "ödendi" kanıtı tutulur.

### Chats
| Kolon | Tip | Kısıt / Not |
|---|---|---|
| Id | PK | |
| MatchedRideId | FK → MatchedRides | UNIQUE (1-1) |

Sohbetin açık olup olmadığı ayrı kolonda tutulmaz: `MatchedRides.Status = Active` ise mesaj atılabilir, değilse atılamaz. Mesajlar kullanıcıya değil sohbete gider, böylece 3 kişilik eşleşmede yapı değişmez.

### Messages
| Kolon | Tip | Kısıt / Not |
|---|---|---|
| Id | PK | |
| ChatId | FK → Chats | |
| SenderUserId | FK → Users | |
| Content | text | |

Gönderim kodu SignalR aşamasında yazılacak, tablo şimdiden tasarımda.

## İlişki diyagramı

```mermaid
erDiagram
    Users ||--o{ VerificationCodes : "doğrulama kodları"
    Users ||--o{ RefreshTokens : "oturumlar"
    Users ||--o{ Rides : "oluşturur"
    Rides ||--|{ RideRideApps : ""
    RideApps ||--o{ RideRideApps : ""
    Rides ||--o{ MatchedRides : "Ride1Id"
    Rides ||--o{ MatchedRides : "Ride2Id"
    Users |o--o{ MatchedRides : "CancelledByUserId"
    MatchedRides ||--o{ Receipts : ""
    Users ||--o{ Receipts : "yükler"
    MatchedRides ||--|| Chats : ""
    Chats ||--o{ Messages : ""
    Users ||--o{ Messages : "gönderir"
```

## Eşleştirme (özet, detaylar sonra)

- **Senaryo 1 – aynı yerden aynı yere:** İki talebin başlangıç noktaları birbirine X m, varış noktaları Y m yakın.
- **Senaryo 2 – yol üstü:** B'nin başlangıç ve varış noktası A'nın rotasına X m yakın ve rota üzerinde doğru sırada (`ST_DWithin`, `ST_LineLocatePoint`).
- Her iki senaryoda: en az bir ortak taksi uygulaması, zaman penceresi içinde `DepartureTime`, `Status = Searching`.

## Açık kararlar

- [ ] Eşleştirme mesafeleri (X, Y) ve zaman pencereleri (anlık / ileri tarihli).
- [ ] KVKK saklama süresi ve kalıcı silme/anonimleştirme işi.
- [ ] Doğrulanmamış kullanıcıları temizleme işi.
- [x] VerificationCodes: kod süresi ve deneme limiti (10 dk, 5 deneme).
- [ ] Süresi geçmiş / iptal edilmiş RefreshTokens satırlarını temizleme işi.
- [ ] Yasal metinler (aydınlatma, kullanım koşulları) taslak: yayından önce hukukçu kontrolü, [köşeli parantezli] alanların doldurulması, yurt dışı aktarım (KVKK m. 9).
- [ ] Yasal metin sürümü değişince mevcut kullanıcılardan yeniden kabul alma akışı.

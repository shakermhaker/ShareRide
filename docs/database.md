# Veritabanı Tasarımı

PostgreSQL + PostGIS, EF Core (Npgsql + NetTopologySuite) ile.

## Genel kurallar

- **Soft delete:** Hiçbir kayıt fiziksel olarak silinmez. Her tabloda `IsDeleted` (bool) ve `DeletedAt` (timestamptz, null) bulunur. Ortak kolonlar bir base entity'de tutulacak, EF Core'da global query filter ile silinmiş kayıtlar otomatik gizlenecek.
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
| FirstName | text | Eşleşen kişiye gösterilen tek bilgi |
| LastName | text | Sadece kayıtta alınır, kimseye gösterilmez |
| Email | text | UNIQUE |
| PhoneNumber | text | UNIQUE |
| IsEmailVerified | bool | İlk kod doğrulandığında true |
| CreatedAt | timestamptz | |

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
| CreatedAt | timestamptz | |

### RideApps
| Kolon | Tip | Kısıt / Not |
|---|---|---|
| Id | PK, int | |
| Name | text | UNIQUE (Martı, Uber, Yandex Go…) |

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
| CreatedAt | timestamptz | |

Konum kolonlarına GiST index konacak. Eski talepler ayrı bir "süresi doldu" durumu yerine eşleştirme sorgusunda `DepartureTime` filtresiyle dışarıda kalır.

### RideRideApps (ara tablo)
| Kolon | Tip | Kısıt / Not |
|---|---|---|
| RideId | FK → Rides | PK (RideId, RideAppId) |
| RideAppId | FK → RideApps | |

Kullanıcı bir talep için birden fazla taksi uygulaması seçebilir.

### MatchedRides
| Kolon | Tip | Kısıt / Not |
|---|---|---|
| Id | PK | |
| Ride1Id | FK → Rides | |
| Ride2Id | FK → Rides | |
| Status | enum | `Active`, `Completed`, `Cancelled` |
| CancelledByUserId | FK → Users, null | |
| CreatedAt | timestamptz | |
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
| UploadedAt | timestamptz | |

- Kullanıcı yanlış dosya yüklerse yenisini yükleyebilir. Eskisi soft delete edilir.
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
| CreatedAt | timestamptz | |

Sohbetin açık olup olmadığı ayrı kolonda tutulmaz: `MatchedRides.Status = Active` ise mesaj atılabilir, değilse atılamaz. Mesajlar kullanıcıya değil sohbete gider, böylece 3 kişilik eşleşmede yapı değişmez.

### Messages
| Kolon | Tip | Kısıt / Not |
|---|---|---|
| Id | PK | |
| ChatId | FK → Chats | |
| SenderUserId | FK → Users | |
| Content | text | |
| SentAt | timestamptz | |

Gönderim kodu SignalR aşamasında yazılacak, tablo şimdiden tasarımda.

## İlişki diyagramı

```mermaid
erDiagram
    Users ||--o{ VerificationCodes : "doğrulama kodları"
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
- [ ] VerificationCodes: kod süresi ve deneme limiti.

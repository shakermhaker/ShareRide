# 01 — Mimari Kurulumu ve Veritabanı Tasarımı

**Tarih:** 4 Aralık 2026
**Bu oturumda yapılanlar:** Clean Architecture iskeleti kuruldu, Swagger eklendi, proje GitHub'a gönderildi, veritabanı tabloları birlikte tasarlandı.

---

## 1. N-tier ile Clean Architecture arasındaki fark

N-tier'da bağımlılık yukarıdan aşağı akar:

```
UI  →  Business (BLL)  →  Data Access (DAL)  →  Veritabanı
```

İş mantığı (BLL) veri erişimine (DAL) bağımlıdır. Veritabanı tarafında bir şey değişirse iş mantığı da etkilenir. Uygulamanın merkezinde veritabanı durur.

Clean Architecture bu yönü tersine çevirir. Merkezde **iş kuralları** durur ve bütün bağımlılıklar **içeri doğru** akar:

```
API ──→ Application ──→ Domain
 └──→ Infrastructure ──┘
```

> **Altın kural:** İç katman, dış katmanı asla tanımaz.

## 2. Katmanlar ve sorumlulukları

| Katman | Ne içerir | Neye referans verir | N-tier karşılığı |
|---|---|---|---|
| **Domain** | Entity'ler, enum'lar, iş kuralları. Saf C#. | Hiçbir şeye | (yok, en yakını model sınıfları) |
| **Application** | Kullanım senaryoları ("partner bul", "yolculuğu bitir"), dış dünyadan ihtiyaç duyulan şeylerin **arayüzleri** | Domain | BLL |
| **Infrastructure** | EF Core, PostgreSQL, dosya saklama, e-posta. Application'daki arayüzlerin **gerçek kodu** | Application | DAL |
| **API** | Controller'lar. Gelen isteği karşılar, Application'ı çağırır, JSON döner. İş mantığı içermez | Application + Infrastructure | UI |

Domain EF Core'u, HTTP'yi ya da veritabanını bilmez. Bu sayede iş kuralları dış teknolojilerden bağımsız kalır.

## 3. Dependency Inversion (Bağımlılığın Tersine Çevrilmesi)

Clean Architecture'ın N-tier'dan asıl farkı buradadır.

- **Application** bir arayüz tanımlar: `IRideRequestRepository`. Anlamı şudur: "Bana talepleri kaydedecek bir şey lazım, nasıl kaydedildiği beni ilgilendirmez."
- **Infrastructure** bu arayüzü uygular: `RideRequestRepository : IRideRequestRepository` (EF Core ile).

Sonuç olarak referansın yönü ters döner:
- N-tier'da **BLL → DAL**
- Clean Architecture'da **Infrastructure → Application**

Yani veritabanı katmanı iş mantığına uyar, iş mantığı veritabanına değil.

## 4. Proje referansları ve geçişli (transitive) referans

- Visual Studio'da referans eklemek için: **Dependencies → Add Project Reference**. Bu işlem `.csproj` dosyasına bir `<ProjectReference ... />` satırı ekler.
- Referanslar **geçişlidir**. Infrastructure, Application'a referans verdiği için Domain'i de otomatik olarak görür. Domain'i ayrıca eklemeye gerek yoktur.
- Domain'in `.csproj` dosyasında **hiçbir** referans olmamalıdır. Bir gün oraya bir şey eklemek istersen dur ve düşün: Muhtemelen bağımlılık kuralını çiğniyorsundur.

## 5. API neden Infrastructure'a da referans veriyor? → Composition Root

Application'da sadece arayüzler vardır. Çalışma anında birinin "`IRideRequestRepository` istenirse `RideRequestRepository` ver" demesi gerekir. Bu eşleştirme **Dependency Injection (DI)** kaydıdır ve `Program.cs` içinde yapılır. Bunu yapabilmek için API'nin Infrastructure'daki gerçek sınıfları görmesi gerekir.

> **Kural:** Infrastructure referansı sadece `Program.cs`'te, DI kaydı için kullanılır. Controller'lar yalnızca Application ile konuşur.

Uygulamanın parçalarının birbirine bağlandığı bu yere **Composition Root** denir.

### Her katman kendi kaydını kendisi yapar

Application ve Infrastructure katmanlarının her birinde bir `DependencyInjection.cs` dosyası var. `Program.cs` sadece şu iki satırı çağırır:

```csharp
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
```

`public static IServiceCollection AddApplication(this IServiceCollection services)` imzasındaki `this` ifadesi bunun bir **extension method** olduğunu gösterir. Bu sayede metodu sanki `IServiceCollection`'ın kendi metoduymuş gibi çağırabiliriz.

### "Abstractions" paketleri

- Application → `Microsoft.Extensions.DependencyInjection.Abstractions`
- Infrastructure → `Microsoft.Extensions.Configuration.Abstractions`

Bu paketlerde sadece arayüzler bulunur. Bütün ASP.NET Core'u yüklemeden `IServiceCollection` ve `IConfiguration` kullanabiliriz. **İç katmanları mümkün olduğunca hafif tutmak** istiyoruz.

### Paketi kullanacağın zaman ekle

EF Core ve PostgreSQL paketleri sadece Infrastructure'a eklenecek, ama `DbContext`'i yazacağımız zaman. Bir paketi kullanacağın zaman eklemek, neden orada olduğunu anlamayı kolaylaştırır.

## 6. Swagger ve .NET 10'daki OpenAPI değişikliği

- .NET 8'e kadar Web API şablonu **Swashbuckle** ile geliyordu. Swashbuckle hem API dokümanını **üretiyor** hem de **gösteriyordu**.
- .NET 9'dan itibaren dokümanı Microsoft'un kendi paketi üretiyor:
  - `AddOpenApi()`: dokümanı üretir.
  - `MapOpenApi()`: dokümanı `/openapi/v1.json` adresinde yayınlar.
- Bu yüzden sadece arayüz kısmını ekledik (`Swashbuckle.AspNetCore.SwaggerUI`) ve onu JSON adresine bağladık:
  ```csharp
  app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "ShareRide API v1"));
  ```
- Bu kod `if (app.Environment.IsDevelopment())` bloğu içinde. Canlı ortamda API yapısını herkese göstermek istemeyiz.
- `Properties/launchSettings.json` dosyasındaki `"launchBrowser": true` ve `"launchUrl": "swagger"` ayarları, F5'e basınca Swagger'ın açılmasını sağlar. **http ve https olmak üzere iki ayrı profil** olduğunu unutma.
- Swagger UI gibi HTTP'ye ait araçlar **sadece API projesine** eklenir.

## 7. Git temelleri

| Komut | Ne yapar |
|---|---|
| `dotnet new gitignore` | .NET/Visual Studio için hazır bir `.gitignore` dosyası oluşturur. `bin/`, `obj/`, `.vs/` ve `*.csproj.user` git'e girmez. |
| `git init -b main` | Klasörü bir git deposu yapar (gizli `.git` klasörü oluşur). Ana dalın adı `main` olur. |
| `git add .` | Her şeyi **staging area**'ya alır, yani "bir sonraki commit'e girecekler" listesine. **Silinen dosyalar da** bu listeye eklenir. |
| `git add docs/database.md` | Sadece belirli bir dosyayı ekler. Yanlışlıkla fazla dosya eklemeyi önler. |
| `git status` | Staging area'da ne olduğunu gösterir. **Her commit'ten önce bak.** |
| `git commit -m "..."` | Staging area'daki dosyaların o anki halini kalıcı bir kayıt olarak saklar. |
| `git remote add origin <url>` | GitHub'daki repoyu `origin` takma adıyla tanımlar. Henüz bir şey göndermez. |
| `git push -u origin main` | Dalı GitHub'a gönderir. `-u` parametresi dalları birbirine bağlar, bundan sonra sadece `git push` yazmak yeterli olur. |

GitHub'da repo açarken README, `.gitignore` ve license seçeneklerini **boş bırak**. Yoksa GitHub'da bir ilk commit oluşur ve yerel commit'inle çakışır.

## 8. Google Maps neyi verir, neyi vermez?

- **Places Autocomplete:** Kullanıcı bir adres seçtiğinde `formatted_address` (ekranda göstermek için), `lat`/`lng` (hesaplama için) ve `place_id` (Google'daki kimlik) bilgilerini döner.
- **Routes API:** A noktasından B noktasına giden yolu kodlanmış bir çizgi (polyline) olarak döner.
- Eşleştirme için **koordinat şart**. "Ankamall çevresi" gibi bir metinle mesafe hesaplanamaz.

> **Görev dağılımı:** Google sadece **veri üretir**, ve bunu her talep için bir kez yapar. **Eşleştirmeyi veritabanı hesaplar**, çünkü kullanıcıları ve onların taleplerini sadece bizim veritabanımız bilir.

## 9. PostGIS

- PostgreSQL'in coğrafi eklentisidir. Otomatik gelmez. Windows'ta **Stack Builder** ile kurulur, sonra veritabanında `CREATE EXTENSION postgis;` çalıştırılır.
- `geography(Point)`: tek bir konum. lat ve lng değerlerini içinde tutar, ayrı kolonlara gerek yoktur (`ST_Y` ve `ST_X` ile okunabilir).
- `geography(LineString)`: bir rota çizgisi.
- `ST_DWithin`: "Bu iki şey birbirine X metreden yakın mı?"
- `ST_LineLocatePoint`: "Bu nokta, çizgi üzerinde hangi konuma denk geliyor?" Yol üstü senaryosunda binme noktasının inme noktasından önce gelip gelmediğini bununla kontrol ederiz.
- Konum kolonlarına **GiST index** konur, böylece mekânsal sorgular hızlı çalışır.
- EF Core tarafında Npgsql'in **NetTopologySuite** eklentisi kullanılır.

## 10. Veritabanı tasarımında aldığımız kararlar ve nedenleri

### 10.1 Çoka-çok ilişki → ara tablo
Bir Ride için birden fazla taksi uygulaması seçilebiliyor. Bu yüzden `RideRideApps(RideId, RideAppId)` ara tablosunu oluşturduk. Birincil anahtar bu iki kolonun birleşimi, böylece aynı uygulama aynı talebe iki kez eklenemez.

### 10.2 Composite unique ile ayrı ayrı unique arasındaki fark
- `UNIQUE(Email, Phone)`: Sadece **çift** tekrar edemez. `ali@x.com` farklı telefonlarla tekrar kaydolabilir.
- `UNIQUE(Email)` + `UNIQUE(Phone)`: Her ikisi de **tek başına** benzersiz olur. "Bir telefona bir e-posta" kuralı için doğru olan budur.

### 10.3 Partial unique index
Kural "her zaman benzersiz" değil de "**belirli bir koşulda** benzersiz" ise kullanılır:
```sql
-- Bir Ride aynı anda sadece bir aktif eşleşmede olabilir
CREATE UNIQUE INDEX ... ON "MatchedRides" ("Ride1Id") WHERE "Status" = 'Active';

-- Her kullanıcının her eşleşmede tek geçerli dekontu olur
CREATE UNIQUE INDEX ... ON "Receipts" ("MatchedRideId", "UserId") WHERE "IsDeleted" = false;
```

### 10.4 Türetilebilen veriyi saklamak
Bir değer başka verilerden hesaplanabiliyorsa, ayrıca saklamak **tutarsızlık riski** doğurur. Bu yüzden:
- `IsRideFinished` kolonunu kaldırdık. Bu bilgi `MatchedRides.Status = Completed` ile anlaşılıyor.
- `User1RideFinished` ve `User2RideFinished` kolonlarını kaldırdık. Bu bilgi "kullanıcının geçerli dekontu var mı" sorusuyla Receipts tablosundan anlaşılıyor.
- `IsChatActive` kolonunu kaldırdık. Bu bilgi eşleşmenin durumundan anlaşılıyor.

### 10.5 Tabloyu gelecek için ayırmak
Chat ile MatchedRides arasındaki ilişki birebir, ama Chat'i yine de ayrı bir tablo olarak tuttuk. Mesajlar kullanıcıya değil **sohbete** gönderiliyor. Böylece 3 kişilik eşleşmeye geçildiğinde Messages tablosu değişmeyecek.

### 10.6 Soft delete ve KVKK
- Hiçbir kayıt fiziksel olarak silinmez. Her tabloda `IsDeleted` ve `DeletedAt` kolonları bulunur. Bu kolonlar ortak bir **BaseEntity** sınıfında tutulacak ve EF Core'da **global query filter** ile silinmiş kayıtlar otomatik olarak gizlenecek.
- KVKK'ya göre amacı sona eren kişisel veriler silinmeli ya da anonimleştirilmelidir. Bu yüzden belirli bir süre sonra soft delete edilmiş kayıtları kalıcı olarak temizleyen bir zamanlanmış iş yazılacak.

### 10.7 Primary key: Guid v7
| | int | Guid v4 | **Guid v7** |
|---|---|---|---|
| Index performansı | En iyi | Kötü (rastgele değerler B-tree'yi parçalar) | İyi (zamana göre sıralı) |
| Tahmin edilebilirlik | `rides/42` → `rides/43` denenebilir | Tahmin edilemez | Tahmin edilemez |

Seçimimiz Guid v7 oldu (`Guid.CreateVersion7()`). Tek istisna lookup tablosu olan RideApps, orada `int` kullanıyoruz.

### 10.8 Enum'lar nasıl saklanır?
C#'ta `enum`, veritabanında `text` + `CHECK` kısıtı (`HasConversion<string>()`).
- `int` kullanmadık: `Status = 2` okununca ne anlama geldiği belli olmuyor ve C#'taki enum sırası değişirse eski veriler yanlış anlama gelir.
- PostgreSQL native enum kullanmadık: Değer kaldırmak çok zor.

### 10.9 Enum mu, tablo mu?
> **Değerler veri ise tablo kullan. Değerler kodun davranışını belirliyorsa enum kullan.**

- **RideApps → tablo.** Yeni bir uygulama eklemek için bir satır eklemek yeterli, kod değişmez.
- **Status → enum.** Yeni bir durum eklemek her durumda kod değişikliği gerektirir. Tablo burada gerçek bir esneklik sağlamaz, sadece iki yerde senkron tutulması gereken bir şey ekler.

### 10.10 Şifresiz giriş ve doğrulama kodları
- Kullanıcı her girişte e-postasına gelen kodla giriş yapar. Şifre saklanmaz. İleride SMS'e geçildiğinde sadece gönderim kanalı değişir.
- Kod veritabanında **hash'lenmiş** olarak saklanır. Veritabanı sızarsa kodlar okunamaz.
- Ayrı bir `VerificationCodes` tablosu kullanıyoruz. Bu sayede deneme sayısı (`AttemptCount`), süre (`ExpiresAt`) ve kullanım bilgisi (`UsedAt`) takip edilebilir.

### 10.11 Anlık ve ileri tarihli talepler tek tabloda
İki tür talep de aynı veriyi taşıyor: A'dan B'ye, bir zamanda. Aralarındaki fark sadece eşleştirmedeki zaman penceresi. Bu yüzden tek bir Ride tablosu kullanıyoruz ve `IsScheduled` + `DepartureTime` kolonlarıyla ayırt ediyoruz. "Süresi doldu" gibi ayrı bir duruma gerek yok, çünkü eski talepler sorguda `DepartureTime` filtresiyle dışarıda kalıyor.

## 11. Pratik dersler

- Visual Studio'da yaptığın değişikliği **Ctrl+Shift+S** (Save All) ile kaydetmeden diskte görünmez. Git ve başka araçlar sadece diskteki halini görür.
- "Sorun yok" demek yerine komut çıktısını paylaşmak hataları yakalar. Bu oturumda iki kez kaydedilmemiş düzeltme bu sayede yakalandı.
- Visual Studio'da Blank Solution, seçilen konumun içinde **solution adıyla yeni bir klasör** açar. Bizim yapımız bu yüzden `ShareRide\ShareRide\` şeklinde oldu. Dıştaki klasör repo, içteki klasör .NET backend. React ileride bunun yanına ayrı bir klasör olarak gelecek.

---

## Sonraki adım

Domain entity'leri: önce `BaseEntity` (Guid v7 `Id`, `IsDeleted`, `DeletedAt`), ardından tablolar ve `RideStatus` / `MatchedRideStatus` enum'ları.

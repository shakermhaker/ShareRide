# 03 — Error Codes, Language Preference, and Infrastructure (Persistence)

**Date:** December 7, 2026
**What we did:** Decided how multi-language works, added error codes to Domain, installed PostGIS, wrote the DbContext and all entity configurations, created the first migration, and built the real database.

---

## 1. Multi-language: one app, not two

| Where | How |
|---|---|
| **Frontend (React)** | `react-i18next` with one JSON file per language (`tr.json`, `en.json`). Components use keys: `t("findPartner")`. Dates and numbers are formatted with the browser's `Intl` API. |
| **API** | Returns **error codes**, not text: `{ "code": "MatchedRide.NotActive" }`. The frontend translates the code. The frontend can also *behave* differently based on the code. |
| **Server-sent text** (email, push) | The server must know the user's language even when they're offline → `Users.PreferredLanguage` column. (Sending emails in a single language is acceptable for now.) |

`PreferredLanguage` is an enum (`Tr`, `En`) stored as text + CHECK — same rule as before: *the value drives behavior (which template to use), so it's an enum.*

### ⚠️ The enum default trap
When `PreferredLanguage` wasn't set in the constructor, the code still compiled and ran. An unassigned enum gets its **first value (0)**, so every user would silently become `Tr`. No error, wrong data. Always assign enums explicitly.

## 2. Error codes in Domain

```csharp
public sealed record Error(string Code, string Message);

public sealed class DomainException : Exception
{
    public Error Error { get; }
    public DomainException(Error error) : base(error.Message) { Error = error; }
}

public static class DomainErrors
{
    public static class MatchedRide
    {
        public static readonly Error NotActive = new("MatchedRide.NotActive", "The match is not active.");
    }
}

// Usage in an entity:
throw new DomainException(DomainErrors.MatchedRide.NotActive);
```

- **`record`**: compared by value. Good for a value object that describes an error.
- **`sealed`**: can't be inherited.
- **Code format `Entity.Reason`**: the frontend translation file follows the same structure (`errors.MatchedRide.NotActive`). All codes live in one file, which doubles as "the list of things to translate".
- Domain messages are now English and are only for logs/developers; users never see them.
- `ArgumentNullException.ThrowIfNull` / `ThrowIfNullOrWhiteSpace` stay as they are. They catch **programming errors** (input that Application should have validated), not business rules.

### Result pattern vs. exceptions
| | Result pattern (`IDataResult`, `ErrorDataResult`) | Exception |
|---|---|---|
| How the error travels | Returned as a **value** | **Thrown** |
| Use for | **Expected** failures ("phone already registered", "wrong code") | Things that **shouldn't happen** (a business rule was violated) |

Our plan: **Domain** throws `DomainException`; **Application** returns `Result<T>` carrying an `Error` (code, not text); **API** turns both into the same JSON shape.

## ⭐ 3. Dependency Injection (interview-ready)

Two parts:
1. **Injection:** a class doesn't create its dependencies with `new`; it receives them through its constructor (`ReservationManager(IReservationDal reservationDal, ...)`). It depends on an interface and doesn't know the concrete class.
2. **Registration / container:** a DI container is told up front which concrete class to give for which interface, and it creates and injects them.

| Old project (Autofac) | ShareRide (built-in .NET DI) |
|---|---|
| `AutofacBusinessModule.Load` | Each layer's `DependencyInjection.cs` |
| `RegisterType<EfReservationDal>().As<IReservationDal>()` | `services.AddScoped<IRideRepository, RideRepository>()` |

**Anti-pattern seen in the old project:** `using (var context = new FootballFieldContext())` inside the repository. The DbContext is created with `new` instead of being injected, so the DI configuration (connection string) is bypassed. That's why the connection string had to be hardcoded in `OnConfiguring` and `ServiceTool.ServiceProvider` was needed. In ShareRide, DbContext always comes from the constructor.

**Benefits:** classes are loosely coupled, implementations can be swapped (SMTP → SMS), and classes can be unit tested with fake implementations.

## 4. Where interfaces and implementations live

> **An interface lives where it's used. Its implementation lives where the technology is.**

| What | Interface | Implementation |
|---|---|---|
| Data access (repositories) | Application | Infrastructure |
| Email, hashing, Google Maps | Application | Infrastructure |
| Use cases (business logic) | — (no interface needed) | Application |
| Entities | — | Domain |

Compared to the old project: `DataAccess/Abstract/IReservationDal` moves to **Application**; `DataAccess/Concrete/EfReservationDal` and the DbContext move to **Infrastructure**. Use case classes don't need an interface each (`IReservationService` → `ReservationManager`) — an interface only makes sense when there can be more than one implementation.

## ⭐ 5. Repository and Unit of Work (interview-ready)

### Repository pattern
A class that hides **how** data is stored and lets the rest of the app work with objects as if they were an in-memory collection: `GetById`, `Add`, etc. The business code says "give me this ride"; it doesn't know about SQL, EF Core or PostgreSQL.

- **Why:** separates business logic from data access, centralizes queries, makes testing easy (replace the repository with a fake).
- The old project's `IEntityRepository<T>` + `EfEntityRepositoryBase<T, TContext>` is a **generic repository**: the same CRUD methods for every table, plus specific interfaces (`IReservationDal`) for custom queries.

### Unit of Work pattern
Groups several changes into **one transaction**: either all are saved or none.

- In the old project, every `Add`/`Update` opened its own context and called `SaveChanges()` immediately. Cancelling a match changes **three rows** (MatchedRide + two Rides). With that approach, if the third update fails, the first two are already saved → inconsistent data.
- In EF Core, **DbContext is already a Unit of Work**: one context per request, all changes tracked, one `SaveChanges()` = one transaction.

### Our plan
- **One repository per aggregate root**, not per table: `IUserRepository`, `IRideRepository`, `IMatchedRideRepository`, `IMessageRepository`. No `IReceiptRepository` — receipts are saved through `MatchedRide`.
- An `IUnitOfWork` with `SaveChangesAsync()`, implemented by the DbContext. The use case calls repositories, then saves once.
- Read-only queries (projections to DTOs) don't need to go through aggregates.
- ⭐ Interview note: some teams skip repositories entirely because `DbSet` is already a repository and `DbContext` already a Unit of Work. The trade-off: less code vs. Application depending directly on EF Core.

## 6. Infrastructure setup

### PostGIS
- PostgreSQL 18 was installed; PostGIS was not. Installed **PostGIS 3.7** with **Stack Builder** (Spatial Extensions), unchecking "Create spatial database".
- We don't create the database or the extension by hand: `modelBuilder.HasPostgresExtension("postgis")` makes the migration do it. Anyone can rebuild the same database from git with one command.

### Packages
| Package | Version | Project |
|---|---|---|
| `Npgsql.EntityFrameworkCore.PostgreSQL` | 10.0.4 | Infrastructure (brings EF Core itself) |
| `Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite` | 10.0.4 | Infrastructure |
| `Microsoft.EntityFrameworkCore.Tools` | 10.0.15 | **API** |

Tools is in API because migration commands **start the application** (the startup project) to find the DbContext and connection string. It's a design-time package (`PrivateAssets="all"`), so it doesn't leak into API code or the published app.

### DbContext
```csharp
public class ShareRideDbContext(DbContextOptions<ShareRideDbContext> options) : DbContext(options)
{
    public DbSet<Ride> Rides => Set<Ride>();
    ...
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("postgis");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShareRideDbContext).Assembly);
    }
}
```
- **Primary constructor** (C# 12): the constructor written next to the class name.
- `=> Set<T>()` avoids nullable warnings and prevents reassigning the DbSet.
- `ApplyConfigurationsFromAssembly` finds and applies every `IEntityTypeConfiguration` class (skipping abstract ones).

Registered in `Infrastructure/DependencyInjection.cs` with `UseNpgsql(connectionString, npgsql => npgsql.UseNetTopologySuite())`. A missing connection string fails at startup with a clear message. `Program.cs` didn't change at all — the Composition Root paid off.

### User Secrets
- The connection string (with the password) goes into **User Secrets**, not `appsettings.json`.
- Stored in `%APPDATA%\Microsoft\UserSecrets\<id>\secrets.json`, outside the repo. The `.csproj` only gets a `<UserSecretsId>` (not a secret).
- Only read in the `Development` environment. Production will use environment variables.
- Lesson from the old project: a password written in code ends up in a public repo and in git history forever. Removing the line isn't enough — **change the password.**

## 7. Domain rules vs. database mapping

| Domain (`Ride.Cancel()`) | Configuration (`RideConfiguration`) |
|---|---|
| **What may change**: changes the object's state in memory | **How the object is stored**: column types, conversions, indexes, constraints |
| Knows nothing about the database | Depends on EF Core → lives in Infrastructure |

`Cancel()` doesn't write to the database. EF Core notices the change and generates `UPDATE ... SET "Status" = 'Cancelled'` on `SaveChanges()`. This separation is called **persistence ignorance**.

**Why have the rule in both places?**
1. Some rules can only be checked by the database: "email must be unique" — a `User` object doesn't know other users.
2. **Concurrency:** two simultaneous requests can both pass the in-memory check. The database constraint stops the second. Domain rules manage the normal flow; **database constraints are the last line of defense.**

### Convention vs. explicit configuration
In the old project, relationships came from **conventions** (`FootballFieldId` + `FootballField` → EF guesses the FK). Entities still define the *shape* of the relationship here too; configuration adds what EF can't guess or guesses wrong:
- **Delete behavior:** the default is **cascade**; we use `Restrict` everywhere (no accidental chain deletes; we only soft delete).
- **Two FKs to the same table** (`Ride1Id`, `Ride2Id`): EF can't tell them apart without help.
- **No collection on the other side:** `WithMany()` with empty parentheses.
- **Private collections:** `UsePropertyAccessMode(PropertyAccessMode.Field)` so EF fills `_rideApps`.

Attributes like `[JsonIgnore]` or `[ForeignKey]` on entities couple Domain to libraries. We keep entities clean and return **DTOs** from the API instead of entities.

## 8. Entity configuration techniques

### Base configuration (template method)
```csharp
public abstract class BaseEntityConfiguration<TEntity, TId> : IEntityTypeConfiguration<TEntity>
    where TEntity : BaseEntity<TId>
{
    public void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.HasKey(e => e.Id);
        ConfigureId(builder);
        builder.HasQueryFilter(e => !e.IsDeleted);   // soft delete
        ConfigureEntity(builder);
    }
    protected virtual void ConfigureId(EntityTypeBuilder<TEntity> builder) { }
    protected abstract void ConfigureEntity(EntityTypeBuilder<TEntity> builder);
}
```
- **Global query filter:** every query automatically adds `WHERE "IsDeleted" = false`.
- ⚠️ **`ValueGeneratedNever()` for Guid keys:** without it, EF thinks it generates Guids itself. When it sees a new object with an Id already set (e.g. a Receipt added through `AddReceipt`), it assumes the row already exists and sends `UPDATE` instead of `INSERT` → error.
- ⚠️ **Every entity needs a configuration class, even an empty one** (`ChatConfiguration`). Otherwise it doesn't get the base settings (soft delete filter, `ValueGeneratedNever`).

### CHECK constraints
A `text` column accepts any string. A CHECK constraint restricts it:
```sql
CHECK ("PreferredLanguage" IN ('Tr', 'En'))
```
Text + CHECK = a **database-level enum**: readable values, only valid ones allowed. In EF Core:
```csharp
builder.ToTable(t => t.HasCheckConstraint("CK_User_PreferredLanguage", "\"PreferredLanguage\" IN ('Tr', 'En')"));
```
Our helper `HasEnumCheckConstraint<TEntity, TEnum>(column)` writes the same line, but reads the values from the C# enum (`Enum.GetNames<TEnum>()`), so adding an enum value updates the constraint in the next migration. A plain CHECK is also used for `"Ride1Id" <> "Ride2Id"`.

A CHECK constraint can only look at **the same row**. A rule involving another table (e.g. "no messages to an inactive match's chat") would need a trigger; we rely on the Domain for that.

### Spatial columns and indexes
- `HasColumnType("geography(Point, 4326)")`: without it, Npgsql uses `geometry` (flat plane, **degrees**). `geography` accounts for the Earth's curvature and works in **meters**.
- `HasMethod("gist")`: spatial queries (`ST_DWithin`) need a **GiST** index, not B-tree.

### Partial indexes
```csharp
builder.HasIndex(u => u.Email).IsUnique().HasFilter("\"IsDeleted\" = false");
builder.HasIndex(r => r.DepartureTime).HasFilter("\"Status\" = 'Searching' AND \"IsDeleted\" = false");
```
- Filtered unique index: a deleted account doesn't lock its email forever; the person can register again.
- Filtered normal index: only rows the matching query actually scans → small, fast index.

### One-to-one
```csharp
builder.HasOne(m => m.Chat).WithOne(c => c.MatchedRide).HasForeignKey<Chat>(c => c.MatchedRideId);
```
In one-to-many, the FK is always on the "many" side. In one-to-one it could be on either side, so the generic parameter says where it is. EF adds a unique index on it automatically.

### Optimistic concurrency with `xmin`
```csharp
builder.Property<uint>("Version").IsRowVersion();
```
- **Shadow property:** exists only in the EF model, not in the Domain class.
- Npgsql maps it to PostgreSQL's **`xmin`** system column, which changes on every update. No new column is created.
- EF updates with `WHERE "Id" = @id AND xmin = @valueWhenRead`. If someone else updated the row in between, no row matches → `DbUpdateConcurrencyException`.

### Other details
- Column lengths: names 100, email 254 (the email standard's limit), phone 20, app name 50, address 500, file path 500. `place_id` has **no limit** (Google doesn't guarantee a max length; a limit could reject valid data).
- `HasMaxLength(Message.MaxLength)`: the limit is read from the Domain constant — one source of truth.
- Composite index order: equality column first, then the sort column (`ChatId`, `CreatedAt`).
- With `Nullable` enabled, `string` → `NOT NULL`, `string?` → `NULL`; no `IsRequired()` needed.

## 9. Migrations

| Command (Package Manager Console) | What it does |
|---|---|
| `Add-Migration InitialCreate -OutputDir Persistence/Migrations` | Generates migration files. **Doesn't touch the database.** |
| `Script-Migration` | Shows the full SQL that would run. |
| `Update-Database` | Creates the database if needed, runs the SQL, records the migration in `__EFMigrationsHistory`. |

- **Startup project = API** (to read config/User Secrets); **Default project = Infrastructure** (where the migration files go).
- Files: `..._InitialCreate.cs` (`Up()` / `Down()`), `.Designer.cs`, and `ShareRideDbContextModelSnapshot.cs` (the model's snapshot used to compute the next migration's diff).
- `spatial_ref_sys` is created by PostGIS and holds coordinate system definitions (including SRID 4326).

### Checking the result with system catalogs
`pg_extension`, `pg_tables`, `pg_constraint` (`contype = 'c'` = CHECK), `pg_indexes` (`indexdef` shows the index's SQL). Result: postgis 3.7.0, 9 tables, 4 CHECK constraints, 11 partial/GiST indexes, 1 migration.

## 10. Concurrency in this project

- The old project's Redis lock did two jobs: preventing double booking **and** a 5-minute "hold" (a UX feature).
- ShareRide has no "hold": **the server** does the matching. The race: two searches pick the same candidate ride at the same time.
- Defense: the partial unique index on `Ride1Id`/`Ride2Id` (`DbUpdateException`, PostgreSQL code `23505`) + `xmin` concurrency (`DbUpdateConcurrencyException`). Application catches these and moves on to the next candidate; the user never sees them.
- The check happens inside the write itself, in milliseconds — no extra round trip.
- A single background worker doing matching sequentially would avoid the race entirely (to be decided with the matching algorithm).

## 11. Read-only chat

When a match ends, the chat isn't deleted; it becomes **read-only**:
- **Writing** is blocked by `Chat.SendMessage` (`MatchedRide.NotActive`), the only way to create a message (`Message`'s constructor is `internal`).
- **Reading** has no restriction, so the history stays visible (useful as evidence in a dispute).
- Messages go to a **chat**, not to a receiver; recipients are derived from the match. Fits SignalR groups and future three-person matches. "Read receipts" would need a separate `MessageReads` table later.

## 12. Authentication plan (preview)

- Passwordless login: email code → on success, the server issues a **JWT access token** (short-lived, e.g. 15 min) and a **refresh token** (long-lived, stored **hashed** in a new table, can be revoked).
- The token carries the user id (`sub` claim). The API and SignalR Hub take the user's identity from the token, never from a request parameter.
- SignalR can't send headers over WebSockets from the browser, so the token is passed via `accessTokenFactory` (query string), and the server reads it in `OnMessageReceived` — similar to how the old project read the token from a cookie.

---

## Next step

Seed the licensed taxi apps (RideApps) with a second migration, then start the **Application layer**: `Result<T>`, repository interfaces, `IUnitOfWork`, and the first use case (register + verification code).

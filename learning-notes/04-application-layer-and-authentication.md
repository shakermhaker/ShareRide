# 04 — Application Layer, Errors, and Passwordless Authentication (JWT)

**Date:** December 10–20, 2026
**What we did:** Seeded the taxi apps, gave errors a type (and an HTTP status), built `Result<T>`, repositories and Unit of Work, wrote the first use cases (register, request code, verify code), added a global exception handler, and finished passwordless login with a JWT access token, a rotating refresh token, and logout.

---

## ⭐ 1. Clean Architecture — the big picture (read this first)

### ⭐ 1a. Infrastructure is NOT "the database layer"
In N-tier, the bottom layer was "DataAccess". In Clean Architecture, **Infrastructure** holds *everything technical that depends on the outside world*. The test is:

> Does this code depend on an **external library**, a **config value / secret**, or an **external system**? → Infrastructure.

| Job | Why it's in Infrastructure |
|---|---|
| DbContext, repositories, EF configurations | EF Core + PostgreSQL |
| `ConsoleEmailSender` (later SMTP / SendGrid) | External system (mail server) |
| `TokenService` (JWT) | External library (`Microsoft.IdentityModel.JsonWebTokens`) + secret key |
| `VerificationCodeService` (HMAC) | Secret key from configuration |
| Later: file storage (receipts), Google Maps, push notifications | External systems |

JWT has nothing to do with the database, but it still belongs in Infrastructure, because it needs a library and a secret. Application only knows the interface `ITokenService`.

### ⭐ 1b. A handler is the old "Manager"
| Old project (N-tier) | ShareRide (Clean Architecture) |
|---|---|
| `AuthManager` with 5 dependencies and many methods | One **handler per use case**: `RegisterUserHandler`, `VerifyCodeHandler`, `RefreshHandler`… |
| `IAuthService` + `AuthManager` | **No interface** for handlers |

- A handler lives in **Application** and has **no interface**, because it *is* the application's own flow. There's only one implementation and nothing to swap.
- Interfaces exist **only where Application can't do the work itself** (it needs a database, a mail server, a crypto library…). Application defines the interface; Infrastructure implements it; DI connects them.

Who does what:

| Layer | Role | Example |
|---|---|---|
| **Domain** | Rules and decisions | `VerificationCode.CanBeUsed()`, `RefreshToken.Revoke()`, `MatchedRide.Cancel()` |
| **Application** | Orchestration: the **order** of steps | "find user → check code → mark used → create tokens → save" |
| **Infrastructure** | Technical work | SQL, hashing, JWT signing, sending email |
| **API** | HTTP | Routes, request models, cookies, status codes |

Application is like a manager: the whole flow runs there. When it needs data or a technical job, it calls an **interface**, and thanks to **DI** the call ends up in Infrastructure — without Application knowing Infrastructure exists.

### ⭐ 1c. Why entity configurations live in Infrastructure, not Domain
- `IEntityTypeConfiguration`, `HasMaxLength`, `HasIndex`, `HasFilter` are **EF Core** APIs. Domain must not reference EF Core.
- A configuration describes **how an object is stored**, not **what is allowed**. That's a storage detail.
- The same constraint can appear **twice**, on purpose:
  - Rule in Domain: `Message.MaxLength` (the entity refuses a longer text).
  - Storage mirrors it in Infrastructure: `HasMaxLength(Message.MaxLength)` (the column is `varchar(n)`). One constant, one source of truth.
- Email uniqueness: Application checks `EmailExistsAsync` (gives a clean 409 in the normal flow) **and** the database has a unique index (the last line of defense when two requests arrive at the same time).

### ⭐ 1d. Example: one request through all layers (cancelling a match)
```
HTTP POST /api/matched-rides/{id}/cancel
  │
  ▼  API          Controller reads the user id from the token, builds a command, calls the handler
  ▼  Application  CancelMatchHandler:
  │                 1. matchedRides.GetByIdAsync(id)      ── interface ──► Infrastructure: SELECT
  │                 2. matchedRide.Cancel(userId)         ── Domain changes the object in memory
  │                 3. unitOfWork.SaveChangesAsync()      ── interface ──► Infrastructure: UPDATE
  ▼  API          204 or an error code
```
**How does `Cancel()` "know" which row to change?** It doesn't. It only changes properties on an object in memory. The object came from a query, so EF Core's **Change Tracker** remembers its original values. On `SaveChanges()`, EF compares, sees `Status` changed, and writes `UPDATE ... SET "Status" = 'Cancelled' WHERE "Id" = @id`. That's why repositories need no `Update` method.

---

## 2. Seeding the taxi apps (`HasData`)

```csharp
builder.HasData(
    new { Id = 1, Name = "Martı", CreatedAt = seededAt, IsDeleted = false },
    new { Id = 2, Name = "Uber",  CreatedAt = seededAt, IsDeleted = false },
    ...);
```
- Seeded: 1 Martı, 2 Uber, 3 Yandex Go, 4 BiTaksi, 5 iTaksi.
- **Anonymous objects**, because the entity's constructor/private setters don't allow setting `Id` from outside.
- **Fixed date** (`seededAt`), never `DateTime.UtcNow`: otherwise every `Add-Migration` sees a "changed" value and generates a new pointless migration.
- Seed data is part of the migration (`InsertData`), so every environment gets the same rows.

### Migration troubleshooting
- `Add-Migration` failed with a `RemoteException`; it worked on retry with `-Verbose`. Likely a temporary file lock (OneDrive) — not fully certain.
- `Add-Migration` failed because **Default project** in the Package Manager Console was `ShareRide.Application`. It must be **Infrastructure** (where migrations live); the startup project stays **API**.
- `Update-Database` was then blocked by `PendingModelChangesWarning`: EF refuses to update the database when the model has changes without a migration. A good safety net.

## 3. Errors with a type

```csharp
public enum ErrorType { Validation, Conflict, Forbidden, NotFound, Unauthorized }

public sealed record Error
{
    private Error(string code, string message, ErrorType type) { ... }

    public static Error Validation(string code, string message) => new(code, message, ErrorType.Validation);
    public static Error Conflict(string code, string message)   => new(code, message, ErrorType.Conflict);
    ...
}
```
- **Private constructor + factory methods**: you can't create an error without saying what *kind* it is.
- Domain/Application say **what kind** of failure it is; only the **API** turns it into HTTP:

| ErrorType | HTTP | Meaning |
|---|---|---|
| Validation | 400 | The input is wrong |
| Unauthorized | 401 | The session is invalid / not signed in |
| Forbidden | 403 | Signed in, but not allowed |
| NotFound | 404 | Doesn't exist |
| Conflict | 409 | Input is fine, but the current state doesn't allow it |

```csharp
public static int ToStatusCode(this ErrorType type) => type switch { ... };
public static IActionResult ToActionResult(this Error error) => new ObjectResult(new ErrorResponse(error.Code, error.Message)) { StatusCode = ... };
```
- **Extension methods** let the controller write `result.Error!.ToActionResult()` instead of an `if/else` chain in every action.

### 404 instead of 403 (don't leak information)
If an outsider asks for someone else's match and gets **403**, they learn "this match exists". With a **participant filter in the query** (`WHERE Id = @id AND (user is participant)`), the outsider gets **404**, the same answer as for a non-existent id. `MatchedRide.NotParticipant` (403) stays in Domain only as a safety net.

## 4. `Result` and `Result<T>`

```csharp
public class Result
{
    protected Result(bool isSuccess, Error? error) { ... }
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error? Error { get; }
    public static Result Success() => new(true, null);
    public static Result Failure(Error error) => new(false, error);
}

public sealed class Result<T> : Result
{
    public T Value => IsSuccess ? _value! : throw new InvalidOperationException(...);
    public static implicit operator Result<T>(T value) => ...;
    public static implicit operator Result<T>(Error error) => ...;
}
```
- **Expected failures** (wrong code, email taken) are returned as values. **Rule violations** that shouldn't happen are thrown (`DomainException`).
- **Implicit operators** make handlers short: `return ApplicationErrors.Auth.InvalidCode;` or `return new AuthTokens(...);` — the compiler wraps them in a `Result<T>`.
- Reading `Value` of a failed result throws: a bug can't silently continue with an empty value.

## 5. Repositories, Unit of Work, and DI details

- **One repository per aggregate root**: `IUserRepository`, `IVerificationCodeRepository`, `IRefreshTokenRepository`. Only the methods the use cases actually need (`EmailExistsAsync`, `GetByEmailAsync`, `GetByTokenHashAsync`…), no generic CRUD.
- **`Add` is not async**: it only tells the Change Tracker "insert this later". Nothing goes to the database until `SaveChangesAsync`.
- **Unit of Work**: the handler can call several repositories, then **one** `SaveChangesAsync()` = **one transaction**. Example: refresh = UPDATE old token + INSERT new token, both or neither.
- **DbContext implements `IUnitOfWork`**:
  ```csharp
  services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ShareRideDbContext>());
  ```
  The lambda makes `IUnitOfWork` return **the same** scoped DbContext the repositories use. `AddScoped<IUnitOfWork, ShareRideDbContext>()` would create a **second** DbContext, and `SaveChanges` would save nothing.
- **Lifetimes**: `Scoped` = one per HTTP request (DbContext, repositories, handlers). `Singleton` = one for the whole app (`TokenService`, `VerificationCodeService` — stateless, only hold a key). `Transient` = new every time.
- **`internal sealed`** implementations: only Infrastructure can see `UserRepository`; other layers can only use the interface. `sealed` = can't be inherited.
- **`CancellationToken`**: ASP.NET fills it automatically. If the client disconnects, the database query is cancelled instead of wasting work.

## 6. Commands and handlers (CQRS naming)

```
Application/Features/Auth/
  Register/     RegisterUserCommand.cs   RegisterUserHandler.cs
  RequestCode/  RequestCodeCommand.cs    RequestCodeHandler.cs
  VerifyCode/   VerifyCodeCommand.cs     VerifyCodeHandler.cs
  Refresh/      RefreshCommand.cs        RefreshHandler.cs
  Logout/       LogoutCommand.cs         LogoutHandler.cs
```
- A **command** is a DTO that describes an **intent** ("register this user"). It's a `record`: immutable, compared by value.
- A **handler** executes exactly one command. Small classes, few dependencies, easy to find.
- **API request models are separate from commands** (`RegisterUserRequest` vs `RegisterUserCommand`). The request model belongs to HTTP (`[Required]`, `[MaxLength]`, `[RegularExpression]`, nullable fields to detect "missing"); the command is what the use case needs. The HTTP contract can change without touching Application.
- `[ApiController]` validates request models automatically and returns `400` with `ValidationProblemDetails` before the action even runs.

## 7. Registration and the verification code

### Register flow
1. Normalize: `User.NormalizeEmail` (trim + lower-case), `User.NormalizePhoneNumber` (trim). The same static methods are used by the constructor **and** by the lookups, so `Ali@Mail.com ` and `ali@mail.com` are the same user.
2. `EmailExistsAsync` / `PhoneNumberExistsAsync` → `409 Conflict`.
3. Create the `User`, generate a code, create a `VerificationCode`, `Add` both, **one** `SaveChanges`.
4. Send the email **after** saving.

### Why send the email after `SaveChanges`, with `CancellationToken.None`?
- Before saving: if the save fails, the user gets a code that doesn't exist in the database.
- `CancellationToken.None`: if the client disconnects *after* the save, the row exists but the email would be cancelled. The email should still go out.

### The code itself
- 6 digits from `RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6")` — a **cryptographic** random generator, not `Random`.
- Valid **10 minutes**, max **5 attempts** (`VerificationCode.Lifetime`, `MaxAttempts`, rules in Domain).
- Stored as **HMAC-SHA256** with a secret key from User Secrets, compared with `CryptographicOperations.FixedTimeEquals`.

### Why HMAC and not a plain hash?
A 6-digit code has only **1,000,000** possibilities. If the database leaks, a plain SHA-256 can be reversed by hashing all of them in a fraction of a second. With HMAC, the attacker also needs the **secret key**, which isn't in the database.

**HMAC is not encryption.** Nothing is ever decrypted. At login the server hashes the code the user typed with the same key and **compares** the two hashes. (JWT HS256 works the same way: the server re-computes the signature and compares.)

**`FixedTimeEquals`**: a normal `==` stops at the first different character, so response time leaks how many characters were right (timing attack). This comparison always takes the same time.

### Request code / verify code
- `request-code` returns **204 even for an unknown email**. Otherwise anyone could test which emails are registered (**account enumeration**).
- `verify-code`: unknown user, no code, expired or used-up code, wrong code → all return the **same** `Auth.InvalidCode`. A wrong code increases the attempt counter (saved). A correct code: `MarkAsUsed()`, `VerifyEmail()`, create tokens.

## 8. Global exception handler

```csharp
internal sealed class DomainExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        if (exception is not DomainException domainException) return false;   // not ours → default 500
        context.Response.StatusCode = domainException.Error.Type.ToStatusCode();
        await context.Response.WriteAsJsonAsync(new ErrorResponse(...), ct);
        return true;
    }
}
```
Registered with `AddExceptionHandler<DomainExceptionHandler>()` + `AddProblemDetails()`, and `app.UseExceptionHandler()` first in the pipeline. A `DomainException` thrown anywhere becomes the same JSON shape as a `Result` error. No `try/catch` in controllers.

## 9. JWT: access token + refresh token

### Why two tokens?
| | Access token (JWT) | Refresh token |
|---|---|---|
| Lifetime | **15 minutes** | **30 days** |
| Stored in DB? | **No, never** | **Yes — only its SHA-256 hash** |
| Checked how? | Signature + expiry, **no DB lookup** | Hashed, then looked up in the DB |
| Can be revoked? | No (it just expires) | Yes (`RevokedAt`) |

The old project had one access token valid for 7 days, and logout only deleted the cookie. A stolen token would keep working for 7 days. Now a stolen access token works at most 15 minutes, and a session can be really ended on the server.

### Flow
```
login (verify-code) → access cookie + refresh cookie
request with access cookie → OK
… 15 min later: 401 → frontend calls POST /api/auth/refresh (browser sends refresh cookie)
                    → new access + new refresh cookie → retry the original request
logout → refresh token revoked in DB, both cookies deleted
```

### Access token details
- **HS256** with a secret key (User Secrets, Base64, `Jwt:SecretKey`). Issuer/Audience/lifetime in `appsettings.json` (`JwtOptions`, bound from the `Jwt` section).
- Only the **`sub`** claim (user id). No email, no name — a JWT is only signed, not encrypted; anyone can read its content.
- **No roles/claims table**: all users are equal. A `Role` column can be added later if an admin is needed.
- `JwtBearer` settings: validate issuer, audience, lifetime, signing key; `ClockSkew = 30 s` (the default 5 minutes would extend every token); `MapInboundClaims = false` (keep `sub` as `sub`, instead of the long Microsoft claim URI).
- The token is read from the cookie in `OnMessageReceived` (by default JwtBearer only reads the `Authorization` header).
- `[Authorize] GET /api/auth/me` → `User.FindFirstValue(JwtRegisteredClaimNames.Sub)`.

### Refresh token details
- 32 random bytes → `Base64Url` string. Stored as **SHA-256 hex**.
- **Why a plain hash is enough here** (but not for the 6-digit code): 32 random bytes = 2²⁵⁶ possibilities. Nobody can try them all, so a secret key adds nothing.
- **One row per device/session**, not per user. Signing in on a phone and a laptop = two rows; logging out on one doesn't log out the other.
- `DeviceInfo`: raw `User-Agent`, truncated to 512 chars in the entity (for a future "your sessions" screen). **No IP address** (personal data under KVKK, and we don't need it).
- Table: `Id`, `UserId` (index), `TokenHash` (unique index), `ExpiresAt`, `RevokedAt`, `DeviceInfo`.
- `GetByTokenHashAsync` uses `.Include(r => r.User)`. The soft-delete filter on `User` means a deleted user's token isn't found → 401. "Deleting an account ends its sessions" works without extra code.

### Rotation (refresh)
Every refresh token is **single-use**:
```
10:00 login    → DB: [A active]                 cookie: A
10:15 refresh  → A.Revoke() (UPDATE), B (INSERT) → DB: [A revoked][B active]   cookie: B
10:30 refresh  → B revoked, C inserted            cookie: C
```
- **Stolen token**: if an attacker uses A, the real user's next refresh with A fails → they must sign in again, and something is visibly wrong. If the user refreshed first, the stolen A is already useless.
- **Sliding session**: each new token gets a fresh 30 days. Active users stay signed in; 30 days of inactivity → sign in again.
- **Why a new row instead of updating the same row?** Today both behave the same (an old token is either "revoked" or "not found" → 401). The history allows **reuse detection** later: "a revoked token was used again → it was stolen → revoke all of that device's tokens".
- The table grows → a cleanup job for expired/revoked rows is on the to-do list.

### Logout
- **No `[Authorize]`**: the access token may already be expired; the refresh cookie itself proves the session.
- Always **204**: no token, unknown token, already revoked — the user's goal ("be signed out") is reached in every case. `Revoke()` is **idempotent**, so calling it twice is harmless.
- If refresh fails, the API also deletes the cookies, so the browser doesn't keep retrying a dead token.

## 10. Cookies

| Setting | Why |
|---|---|
| `HttpOnly` | JavaScript can't read the cookie → an XSS script can't steal the token. (So `document.cookie` shows **nothing** — that's correct.) |
| `Secure` | Only sent over HTTPS |
| `SameSite=Strict` | Not sent on requests started from other sites → protects against CSRF |
| Access cookie `Path=/` | Sent with every API request |
| Refresh cookie `Path=/api/auth` | Sent **only** to auth endpoints (`refresh` and `logout`), not with every request. Originally `/api/auth/refresh`, changed so `logout` receives it too. |

To see both cookies: DevTools → Network → `verify-code` → Response Headers → two `set-cookie` lines. The Application tab may hide the refresh cookie because of its Path.

## 11. Package security lesson

- `dotnet list package --vulnerable --include-transitive` found **Microsoft.Bcl.Cryptography 10.0.2** (pulled in by `Microsoft.IdentityModel.Tokens`) with a **High** advisory.
- Fix: a **direct** package reference to a patched version overrides the transitive one.
- I first suggested 10.0.15, which was **still vulnerable**. The advisory says 10.0.0–10.0.15 are affected, fixed in **10.0.16**. Lesson: **read the advisory's "patched version" before choosing a version**, then re-run the scan.
- Rule for this project: `Microsoft.*` packages stay on the **10.x** major (matches .NET 10).

## 12. Known gaps (deliberately deferred)

| Gap | Plan |
|---|---|
| Two simultaneous registrations with the same email → unique index violation → **500** | Translate PostgreSQL `23505` to `409 Conflict` in Infrastructure |
| No rate limiting on `request-code` / `verify-code` | ASP.NET rate limiter before going live |
| Two tabs refreshing at the same time (the second can get 401 and lose the session) | Solved in note 06: single-flight inside a tab + Web Locks across tabs; optionally `xmin` on `RefreshToken` |
| Reuse detection | Revoke a device's tokens when a revoked token is used again |
| Expired/revoked tokens and unverified users pile up | Cleanup background job (also a KVKK requirement) |
| `ConsoleEmailSender` only logs the code | Real email provider later |
| `request-code` is slightly slower for existing emails (timing) | Accept for now |
| Code-creation logic duplicated in Register and RequestCode | Extract if a third use appears |

---

## Next step

Frontend: **React + PWA**. Sign-up and passwordless sign-in screens, an axios interceptor that calls `/api/auth/refresh` on 401 (only one refresh at a time), and a same-site dev setup so the `SameSite=Strict` cookies work between the React dev server and the API.

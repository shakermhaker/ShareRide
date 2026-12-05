# 02 — Domain Layer

**Date:** December 5, 2026
**What we did:** Discussed mobile options (chose PWA), fixed a package version error, and wrote the entire Domain layer: BaseEntity, two enums, and nine entities.

---

## 1. Mobile: website or app?

| Option | What it is | Pros | Cons |
|---|---|---|---|
| Responsive web | Just the website | Simplest | Doesn't feel like an app; no notifications when the site is closed |
| **PWA** ✅ | Same React site + `manifest.json` + service worker | Can be added to the home screen, opens full screen, receives push notifications, no extra code | Not in the app stores, no background location tracking, some limitations on iPhone |
| Capacitor | Wraps the React code inside a native app | Published in the stores, access to native features | Apple $99/year, Google $25; building the iOS app requires a Mac |
| React Native | A separate mobile app | Smoothest native experience | Two separate UI projects for web and mobile |

**Our decision:** Responsive React + PWA first. Capacitor later if needed.

> Whichever option you pick, **the backend doesn't change.** The API only returns JSON and doesn't know who's on the other side.

## 2. NuGet versions: the major version must match .NET

After updating `Microsoft.AspNetCore.OpenApi` to **11.0.0**, the `AddOpenApi()` method was no longer recognized. The reason: version 11.0.0 only contains code for **.NET 11**. Our project uses .NET 10.

> **Rule:** The major version of `Microsoft.AspNetCore.*`, `Microsoft.Extensions.*` and `Microsoft.EntityFrameworkCore.*` packages must match the project's .NET version. For us, that means `10.x.x`.
> NuGet's **Updates** tab doesn't check this; it just suggests the newest version. Be careful when updating.

This rule doesn't apply to non-Microsoft packages. Packages like Swashbuckle and NetTopologySuite have their own versioning.

### Transitive packages and vulnerabilities
- We didn't add `Microsoft.OpenApi` ourselves. The OpenAPI package brought it in as its own dependency. These are called **transitive packages**.
- The old version (2.0.0) had a security vulnerability. Updating the main package to 10.0.15 also raised the dependency to a safe version.
- To list packages with known vulnerabilities:
  ```powershell
  dotnet list package --vulnerable --include-transitive
  ```
- If updating the main package doesn't help, you can add the transitive package **directly** to the project and pick the version you want. A directly referenced version overrides the transitive one.

## 3. BaseEntity

```csharp
public abstract class BaseEntity<TId>
{
    public TId Id { get; protected set; } = default!;
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }
    public void SoftDelete() { ... }
}

public abstract class BaseEntity : BaseEntity<Guid>
{
    protected BaseEntity() { Id = Guid.CreateVersion7(); }
}
```

| Concept | Why |
|---|---|
| **Generic base** (`BaseEntity<TId>`) | RideApp uses `int`, the other tables use `Guid`. One base class supports both. |
| `abstract` | You can't write `new BaseEntity()`. The class exists only to be inherited. |
| `private set` + `SoftDelete()` | This method is the only way to delete. You can't forget to fill `DeletedAt`. |
| `DateTime.UtcNow` | Times are always stored in **UTC**. Converting to Turkish time happens on screen. |
| `Guid.CreateVersion7()` | The Id is generated in the application, before going to the database. |
| `= default!` | Tells the compiler: "This won't stay null; EF Core or the constructor will fill it." |

**We merged `CreatedAt`.** We removed `UploadedAt` in Receipts and `SentAt` in Messages. All three meant the same thing: "When was this row created?"

## 4. Rich domain model vs. anemic model

| Anemic model (common in N-tier) | Rich domain model (what we did) |
|---|---|
| Every property is `{ get; set; }` | Properties are `{ get; private set; }` |
| Rules live in service classes | Rules live in the entity's methods |
| `ride.Status = RideStatus.Completed` can be written anywhere | Only via `ride.Complete()`, and only from the right state |

### Invariant
Rules an object must satisfy **at all times**. For example, "the first name can't be empty" or "at least one taxi app must be selected". These rules are checked in the constructor, so **an invalid object can never be created.**

### Why are there two constructors?
- `public User(...)`: Our own code uses this constructor. The rules are checked here.
- `private User() { }`: When EF Core reads from the database, it first creates an empty object and then fills in the fields. Because it's `private`, our code can't use it, but EF Core can.

### Where does validation happen?
- **Domain:** "What must be true for this object to be valid?" For example, "the first name can't be empty".
- **Application:** "Is the user's request acceptable?" For example, "is the email format valid?", "is this phone number already registered?". The second kind of check requires looking at the database, so it can't be done in Domain.

### Normalization
The `UNIQUE(Email)` constraint is case-sensitive. `Ali@X.com` and `ali@x.com` are treated as different. So we bring the email into a standard form in the constructor with `Trim().ToLowerInvariant()`. Phone numbers (`0555...`, `+90555...`) will be normalized in the Application layer.

## 5. State machine

```
Searching ──MarkAsMatched──→ Matched ──Complete──→ Completed
    ↑                          │
    └────ReturnToSearching─────┘
Searching / Matched ──Cancel──→ Cancelled
```

Each method checks for itself which state can move to which. An invalid transition throws an `InvalidOperationException`. The rule is written in one place, so it behaves the same no matter where it's called from.

## 6. Aggregates and aggregate roots

**Aggregate:** A group of objects that must stay consistent together. From the outside, you only access the **root (aggregate root)**, and the root manages its own parts.

| Aggregate root | Parts | Why |
|---|---|---|
| **Ride** | RideRideApp | "At least one app must be selected" and "the same app can't be added twice" |
| **MatchedRide** | Receipt, Chat | "The match completes when both receipts arrive", "a chat opens when the match is created" |
| **Message** | (on its own) | So sending one message doesn't require loading every message in the chat |

The C# tools that make this possible:
- **`internal` constructor:** `new RideRideApp(...)`, `new Receipt(...)` and `new Chat(...)` can only be called from inside the Domain project. Application or API can't create these objects directly.
- **`IReadOnlyCollection`:** You can't write `ride.RideApps.Add(...)`. Only the root can change the list.
- **`private` method:** `MatchedRide.Complete()` is private. The only way to complete a match is `AddReceipt(...)`, which completes the match itself once both receipts have arrived.

Why isn't Message part of Chat? **Chat creates the message** (`chat.SendMessage(...)`) and checks the rules (is the match active? is the sender a participant?). But the message isn't added to Chat's collection. Application adds the returned message with `db.Messages.Add(...)`.

### Constructor order in C#
**The base class constructor runs first**, then the derived class's. That's why we can write `new Chat(Id)` in `MatchedRide`'s constructor: `BaseEntity` has already generated the Id.

## 7. The three parts of a relationship in EF Core

```csharp
public Guid UserId { get; private set; }   // ① FK: the database column
public User User { get; private set; }     // ② Reference navigation
public ICollection<Ride> Rides { get; }    // ③ Collection navigation (on the other side)
```

- **①**: A relationship can't exist without it. Present in every relationship.
- **②**: Present in every relationship.
- **③**: Only where it's actually needed. Unnecessary collections couple entities together. For example, a `User.Messages` collection would mean loading all of a user's messages.

**The join table is an entity too:** `RideRideApp` has its own `Id` and inherits from BaseEntity. The rule "the same app can't be added twice" is enforced with a partial unique index: `UNIQUE(RideId, RideAppId) WHERE "IsDeleted" = false`.

**Not derivable data:** The `UserId` column in Receipt says **which** of the two users in the match uploaded the receipt. That can't be derived from MatchedRide, so it needs its own column.

## 8. Include vs. projection (the basis of CQRS)

| Operation | Example | How to read |
|---|---|---|
| **Write (command)** | Cancel, add receipt | Load the aggregate **fully** with `Include` → call the method → `SaveChanges` |
| **Read (query)** | List my matches | Use `Select` to copy **only the needed fields** into a DTO |

- `Include` **loads** the related object into memory. You need it when you'll **change** that object's state. EF Core needs the object in memory to track the change and write it to the database.
- Expressions like `m.Ride1.User.FirstName` inside `Where` and `Select` are **translated into SQL JOINs**. You don't need Include to read.
- FK columns (like `Ride1Id`) are normal columns and are always loaded.

> **Projection to read, Include to change.**

Separating reads and writes this way is called **CQRS** (Command Query Responsibility Segregation).

## 9. NetTopologySuite and locations

- **Adding a package to Domain:** The Clean Architecture rule isn't "no packages in Domain", it's **"Domain must not depend on anything that accesses the database, network, or disk"**. NetTopologySuite is a pure geometry library.
- **Where the packages go:**
  - `NetTopologySuite` (2.6.0) → **Domain**. Provides the `Point` and `LineString` types.
  - `Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite` (10.x) → **Infrastructure** (to be added later). Connects these types to PostGIS.
- ⚠️ **Coordinate order:** In NetTopologySuite, **X = longitude (lng), Y = latitude (lat)**. Google Maps gives `(lat, lng)`.
  ```csharp
  new Point(32.8311, 39.9512) { SRID = 4326 }   // (lng, lat)
  ```
  If you swap them, a point in Ankara lands in Iran, and you get no error at all.
- **SRID 4326 (WGS 84):** The coordinate system used by GPS and Google Maps. Ride's constructor rejects locations with a different SRID.
- ⚠️ If methods like `Distance()` are called **in C#, in memory**, the result is in **degrees**. Only the database's `geography` type gives correct results in **meters**. So distance calculations will always happen inside database queries.

## 10. Receipt rule (final version)

- While the match is active, both sides upload a receipt. Once both have a valid receipt, the match **automatically** becomes `Completed`.
- If the wrong file was uploaded, a new one can be uploaded. The old receipt is soft-deleted.
- Within **24 hours** after the match is completed, only the **existing** receipt can be replaced (`ReceiptCorrectionWindow`).
- No receipts can be added to a cancelled match.

## 11. SignalR plan

The approach you already knew, **one Group per chat** (`Clients.Group(chatId)`), is the standard and correct one. On top of that, we'll add:
1. **Authorization when joining a group:** The server checks with `IsParticipant`. The user identity comes from the **token**, not from a parameter sent by the client.
2. **Save first, then broadcast:** `chat.SendMessage` → write to the database → send to the group.
3. **The Hub works like a controller:** No business logic; it only calls Application.
4. **User-specific notifications:** Notifications like "match found" are sent with `Clients.User(userId)`, which reaches all of the user's devices.
5. **When the app is closed:** The SignalR connection is gone. In that case the message goes out as a **PWA push notification**.
6. With more than one server, a **Redis backplane** is needed (not needed for now).

## 12. Git: atomic commits

- A commit should describe **a single change**. If a package update and Domain code are in separate commits, reverting one doesn't affect the other.
- For separate commits: `git add <file paths>` → commit → `git add` for the other files → commit.
- A single `git push` sends **all commits** that exist locally but not on GitHub.

---

## Next step

**Infrastructure layer:** install PostgreSQL and PostGIS, add EF Core and Npgsql packages (**10.x**), write the `DbContext`, entity configurations (partial unique indexes, `CHECK` constraints, global query filter for soft delete, `geography` columns), and the first migration.

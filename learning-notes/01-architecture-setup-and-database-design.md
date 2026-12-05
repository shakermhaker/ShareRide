# 01 — Architecture Setup and Database Design

**Date:** December 4, 2026
**What we did:** Set up the Clean Architecture skeleton, added Swagger, pushed the project to GitHub, and designed the database tables together.

---

## 1. N-tier vs. Clean Architecture

In N-tier, dependencies flow from top to bottom:

```
UI  →  Business (BLL)  →  Data Access (DAL)  →  Database
```

Business logic (BLL) depends on data access (DAL). If something changes on the database side, the business logic is affected too. The database sits at the center of the application.

Clean Architecture reverses this. **Business rules** sit at the center, and all dependencies point **inward**:

```
API ──→ Application ──→ Domain
 └──→ Infrastructure ──┘
```

> **Golden rule:** An inner layer never knows about an outer layer.

## 2. Layers and their responsibilities

| Layer | Contains | References | N-tier equivalent |
|---|---|---|---|
| **Domain** | Entities, enums, business rules. Plain C#. | Nothing | (none; closest is model classes) |
| **Application** | Use cases ("find a partner", "finish the ride") and **interfaces** for whatever it needs from the outside world | Domain | BLL |
| **Infrastructure** | EF Core, PostgreSQL, file storage, email. The **actual implementations** of Application's interfaces | Application | DAL |
| **API** | Controllers. Receives requests, calls Application, returns JSON. No business logic | Application + Infrastructure | UI |

Domain knows nothing about EF Core, HTTP, or the database. This keeps business rules independent of external technologies.

## 3. Dependency Inversion

This is the real difference between Clean Architecture and N-tier.

- **Application** defines an interface: `IRideRequestRepository`. It means: "I need something that saves requests; I don't care how."
- **Infrastructure** implements it: `RideRequestRepository : IRideRequestRepository` (using EF Core).

As a result, the reference direction flips:
- In N-tier: **BLL → DAL**
- In Clean Architecture: **Infrastructure → Application**

The database layer adapts to the business logic, not the other way around.

## 4. Project references and transitive references

- To add a reference in Visual Studio: **Dependencies → Add Project Reference**. This adds a `<ProjectReference ... />` line to the `.csproj` file.
- References are **transitive**. Because Infrastructure references Application, it automatically sees Domain too. There's no need to add Domain separately.
- Domain's `.csproj` should have **no** references at all. If you ever want to add one, stop and think: you're probably breaking the dependency rule.

## 5. Why does the API also reference Infrastructure? → Composition Root

Application only contains interfaces. At runtime, something has to say: "When `IRideRequestRepository` is requested, provide `RideRequestRepository`." That mapping is a **Dependency Injection (DI)** registration, and it happens in `Program.cs`. To do it, the API needs to see the concrete classes in Infrastructure.

> **Rule:** The Infrastructure reference is used only in `Program.cs` for DI registration. Controllers only talk to Application.

The place where the application's pieces are wired together is called the **Composition Root**.

### Each layer registers its own services

Application and Infrastructure each have a `DependencyInjection.cs` file. `Program.cs` only calls these two lines:

```csharp
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
```

The `this` in `public static IServiceCollection AddApplication(this IServiceCollection services)` makes it an **extension method**. That lets us call it as if it were a method of `IServiceCollection` itself.

### "Abstractions" packages

- Application → `Microsoft.Extensions.DependencyInjection.Abstractions`
- Infrastructure → `Microsoft.Extensions.Configuration.Abstractions`

These packages contain only interfaces. We can use `IServiceCollection` and `IConfiguration` without pulling in all of ASP.NET Core. We want to **keep the inner layers as light as possible**.

### Add a package when you use it

EF Core and PostgreSQL packages will be added only to Infrastructure, when we write the `DbContext`. Adding a package at the moment you use it makes it easier to understand why it's there.

## 6. Swagger and the OpenAPI change in .NET 10

- Up to .NET 8, the Web API template came with **Swashbuckle**. Swashbuckle both **generated** and **displayed** the API document.
- Since .NET 9, Microsoft's own package generates the document:
  - `AddOpenApi()`: generates the document.
  - `MapOpenApi()`: publishes it at `/openapi/v1.json`.
- So we added only the UI part (`Swashbuckle.AspNetCore.SwaggerUI`) and pointed it at the JSON:
  ```csharp
  app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "ShareRide API v1"));
  ```
- This code is inside `if (app.Environment.IsDevelopment())`. We don't want to expose the API structure in production.
- `"launchBrowser": true` and `"launchUrl": "swagger"` in `Properties/launchSettings.json` make Swagger open on F5. **Remember there are two profiles: http and https.**
- HTTP-specific tools like Swagger UI are added **only to the API project**.

## 7. Git basics

| Command | What it does |
|---|---|
| `dotnet new gitignore` | Creates a ready-made `.gitignore` for .NET/Visual Studio. Keeps `bin/`, `obj/`, `.vs/` and `*.csproj.user` out of git. |
| `git init -b main` | Turns the folder into a git repository (creates the hidden `.git` folder). The main branch is named `main`. |
| `git add .` | Puts everything into the **staging area**, the "goes into the next commit" list. **Deleted files** are included too. |
| `git add docs/database.md` | Adds only a specific file. Prevents accidentally adding too much. |
| `git status` | Shows what's in the staging area. **Check it before every commit.** |
| `git commit -m "..."` | Saves the current state of the staged files as a permanent record. |
| `git remote add origin <url>` | Registers the GitHub repo under the alias `origin`. Doesn't send anything yet. |
| `git push -u origin main` | Sends the branch to GitHub. `-u` links the branches, so from then on `git push` is enough. |

When creating a repo on GitHub, **leave README, `.gitignore`, and license unchecked**. Otherwise GitHub creates an initial commit that conflicts with your local one.

## 8. What Google Maps gives you, and what it doesn't

- **Places Autocomplete:** When the user picks an address, it returns `formatted_address` (for display), `lat`/`lng` (for calculations), and `place_id` (Google's identifier).
- **Routes API:** Returns the route from A to B as an encoded line (polyline).
- **Coordinates are required** for matching. You can't compute distance from text like "around Ankamall".

> **Division of work:** Google only **produces data**, once per request. **The database computes the matching**, because only our database knows our users and their requests.

## 9. PostGIS

- PostgreSQL's geographic extension. It doesn't come by default. On Windows it's installed with **Stack Builder**, then you run `CREATE EXTENSION postgis;` in the database.
- `geography(Point)`: a single location. It holds lat and lng internally; separate columns aren't needed (read them with `ST_Y` and `ST_X`).
- `geography(LineString)`: a route line.
- `ST_DWithin`: "Are these two things within X meters of each other?"
- `ST_LineLocatePoint`: "Where on the line does this point fall?" In the on-the-way scenario, we use it to check that the pickup point comes before the drop-off point.
- Location columns get a **GiST index** so spatial queries run fast.
- On the EF Core side, Npgsql's **NetTopologySuite** plugin is used.

## 10. Database design decisions and the reasons behind them

### 10.1 Many-to-many → join table
A Ride can have more than one taxi app selected. So we created the `RideRideApps(RideId, RideAppId)` join table. *(Updated in note 02: the join table now has its own `Id`, and uniqueness is enforced with a partial unique index.)*

### 10.2 Composite unique vs. separate unique
- `UNIQUE(Email, Phone)`: only the **pair** can't repeat. `ali@x.com` could register again with a different phone.
- `UNIQUE(Email)` + `UNIQUE(Phone)`: **each one** is unique on its own. This is the right choice for "one email per phone number".

### 10.3 Partial unique index
Used when the rule isn't "always unique" but "unique **under a condition**":
```sql
-- A Ride can be in only one active match at a time
CREATE UNIQUE INDEX ... ON "MatchedRides" ("Ride1Id") WHERE "Status" = 'Active';

-- Each user has exactly one valid receipt per match
CREATE UNIQUE INDEX ... ON "Receipts" ("MatchedRideId", "UserId") WHERE "IsDeleted" = false;
```

### 10.4 Storing derivable data
If a value can be computed from other data, storing it separately creates a **risk of inconsistency**. So:
- We removed `IsRideFinished`. It's already expressed by `MatchedRides.Status = Completed`.
- We removed `User1RideFinished` and `User2RideFinished`. They're expressed by "does the user have a valid receipt" in Receipts.
- We removed `IsChatActive`. It's expressed by the match status.

### 10.5 Keeping a table separate for the future
Chat has a one-to-one relationship with MatchedRides, but we kept it as a separate table. Messages are sent to the **chat**, not to a user. That way, the Messages table won't change if we move to three-person matches.

### 10.6 Soft delete and KVKK
- No record is physically deleted. Every table has `IsDeleted` and `DeletedAt`. These columns live in a shared **BaseEntity**, and an EF Core **global query filter** will hide deleted records automatically.
- Under KVKK (Turkey's data protection law), personal data whose purpose has ended must be deleted or anonymized. So a scheduled job will permanently remove soft-deleted records after a certain period.

### 10.7 Primary key: Guid v7
| | int | Guid v4 | **Guid v7** |
|---|---|---|---|
| Index performance | Best | Poor (random values fragment the B-tree) | Good (time-ordered) |
| Predictability | `rides/42` → try `rides/43` | Unpredictable | Unpredictable |

We chose Guid v7 (`Guid.CreateVersion7()`). The only exception is the lookup table RideApps, which uses `int`.

### 10.8 How enums are stored
`enum` in C#, `text` + a `CHECK` constraint in the database (`HasConversion<string>()`).
- Not `int`: reading `Status = 2` tells you nothing, and reordering the C# enum would change the meaning of old data.
- Not a PostgreSQL native enum: removing a value is very hard.

### 10.9 Enum or table?
> **If the values are data, use a table. If the values drive code behavior, use an enum.**

- **RideApps → table.** Adding a new app is just a new row; the code doesn't change.
- **Status → enum.** Adding a new status always requires a code change. A table gives no real flexibility here; it just adds something to keep in sync in two places.

### 10.10 Passwordless login and verification codes
- The user logs in with a code sent to their email each time. No password is stored. When we switch to SMS later, only the delivery channel changes.
- The code is stored **hashed** in the database. If the database leaks, the codes can't be read.
- We use a separate `VerificationCodes` table, which lets us track attempt count (`AttemptCount`), expiry (`ExpiresAt`), and usage (`UsedAt`).

### 10.11 Instant and scheduled requests in one table
Both kinds of request carry the same data: from A to B at some time. The only difference is the time window used in matching. So we use a single Ride table and tell them apart with `IsScheduled` + `DepartureTime`. No separate "expired" status is needed, because old requests are filtered out by `DepartureTime` in the query.

## 11. Practical lessons

- A change you make in Visual Studio isn't on disk until you save it with **Ctrl+Shift+S** (Save All). Git and other tools only see what's on disk.
- Sharing the command output instead of saying "looks fine" catches mistakes. In this session, unsaved fixes were caught twice this way.
- In Visual Studio, Blank Solution creates **a new folder named after the solution** inside the chosen location. That's why our structure is `ShareRide\ShareRide\`. The outer folder is the repo; the inner folder is the .NET backend. React will go next to it later as a separate folder.

---

## Next step

Domain entities: first `BaseEntity` (Guid v7 `Id`, `IsDeleted`, `DeletedAt`), then the tables and the `RideStatus` / `MatchedRideStatus` enums.

# 06 — Session Management and the Home Screen

**Date:** December 22, 2026

**Topics:** auth context, route guards, token refresh, logout, ride apps endpoint, Google Maps, device location, bottom navigation

⭐ = interview topic

---

## ⭐ 1. React Context
Shares a value with every component below the provider, without passing props through each level ("prop drilling").

- **Context only distributes a value.** The value that changes still lives in `useState` inside `AuthProvider`.
- `useAuth()` reads it: `const { session, signOut } = useAuth()`. This is **destructuring**: `signOut` is written in `AuthProvider`; the page only takes it out of the context value.
- When the value changes, the components that read it re-render.

| Angular | React |
|---|---|
| `signal()` | `useState` |
| `AuthService` + `inject()` | `AuthContext` + `useAuth()` |
| `CanActivate` guard | `ProtectedRoute` / `GuestRoute` |
| `<router-outlet>` | `<Outlet />` |
| `@Input` / `@Output` | props / callback props |

### Session states
`loading` → `authenticated` (with `user`) or `anonymous`. This is a **discriminated union**: TypeScript allows `session.user` only after checking `status === 'authenticated'`.

`loading` is needed because the cookies are HttpOnly: JavaScript can't see them and must wait for `GET /me`. Without it, a signed-in user would be sent to `/login` for a moment on every page refresh.

## ⭐ 2. Route guards are not security
`ProtectedRoute` and `GuestRoute` only decide what is shown. Anyone can change frontend code in their own browser. The real protection is **`[Authorize]` on the backend**.

## ⭐ 3. Refreshing an expired access token
1. A request gets **401**.
2. The client calls `POST /api/auth/refresh`.
3. If it succeeds, the original request is repeated **once**. If it returns 401, the session is over.

- **Single-flight:** if several requests get 401 together, they wait for the same refresh promise, so only one refresh is sent.
- **Several tabs:** a variable in memory belongs to one tab. Two tabs could send the same single-use refresh token; the second gets 401, and the API deletes the cookies. The **Web Locks API** (`navigator.locks`) makes tabs take turns.
- The refresh call doesn't go through the retry logic, so it can't loop forever.

## ⭐ 4. Projection (EF Core)
```csharp
dbContext.RideApps.Select(a => new RideAppDto(a.Id, a.Name)).ToListAsync();
```
- SQL reads only the needed columns, not the whole row.
- The result is a DTO, not an entity, so the Change Tracker has nothing to track.
- Used for **reads**. Writes still load the entity, because the business rules are in it (the Query / Command split in **CQRS**).

## ⭐ 5. Lifting state up
When two components need the same state, it lives in their closest common parent. The home page owns the selected taxi apps, because the picker shows them and the "Find match" button will need them.

- **Data goes down:** `selectedIds={selectedRideAppIds}`
- **Events go up:** `onChange={setSelectedRideAppIds}`

The parent gives the child a function; the child calls it with the new value. `onChange(newList)` inside the picker **is** `setSelectedRideAppIds(newList)`.

## ⭐ 6. Updating arrays in state
React compares by reference, so an array in state is never changed in place. Always create a new one:

| Goal | ❌ Changes the same array | ✅ Creates a new array |
|---|---|---|
| Add | `ids.push(id)` | `[...ids, id]` |
| Remove | `ids.splice(i, 1)` | `ids.filter((x) => x !== id)` |
| Update one item | `items[i] = newItem` | `items.map((x) => (x.id === id ? newItem : x))` |

## ⭐ 7. `key` in lists
Use a stable id from the data (`key={app.id}`). An index is only fine when the list never changes order and nothing is inserted or removed.

## ⭐ 8. Caching
Good candidates are read often, change rarely, and may be slightly out of date. The taxi app list fits.

| Where | How | Saves |
|---|---|---|
| Browser (HTTP cache) | `Cache-Control` header, e.g. `[ResponseCache(Duration = 3600)]` | The whole request |
| API memory | `IMemoryCache` / `HybridCache` | The database query |
| Shared (Redis) | Distributed cache | The query, across several API servers |

- **The hard part is invalidation:** after a change, clients can see old data until the cache expires.
- Never use a public cache for user-specific responses.
- `[ResponseCache]` only writes the header; it doesn't store anything on the server.

---

## 9. Google Maps in React
Package: `@vis.gl/react-google-maps`.

- `APIProvider` loads Google's script and shares it through Context. It wraps the whole home page, because address search will need it too.
- `useMap()` returns the map object, so we can call `panTo` and `setZoom`.
- `defaultCenter` is only the starting point; the user can then move the map freely.
- `reuseMaps` keeps the same map when the page is opened again. Google counts each new map as usage.
- `AdvancedMarker` needs a Map ID. `DEMO_MAP_ID` is only for development.

### ⭐ API keys in the frontend
- Vite puts every `VITE_` variable into the JavaScript sent to the browser. **A frontend key can't be hidden.**
- The key is protected by **restrictions** in Google Cloud: allowed website addresses and allowed APIs. A budget alert helps to notice misuse.
- `.env.local` keeps the key out of git. Real secrets stay on the backend.

## 10. Device location
- The browser asks for permission and answers later, so the location isn't known when the page opens.
- Our order: show "Finding your location…", then start at the user's location. If it is refused, fails or takes over 5 seconds, start at a fallback city.
- ⭐ `getCurrentPosition` uses callbacks. Wrapping it in `new Promise((resolve, reject) => ...)` lets us use `await`.
- Location is personal data (KVKK). It isn't sent to our backend yet.

## 11. Layout route
`AppLayout` draws the bottom navigation once, and the page appears in its `<Outlet />` (like `_Layout.cshtml` with `@RenderBody()`).

- `NavLink` knows which page is open and sets `aria-current="page"`; the active colour uses it.
- Signed-in users see the navigation. Guests see the "Log in" button.
- `/` is public. `/rides`, `/chats` and `/profile` are inside `ProtectedRoute`.
- Inside a layout, a page uses `h-full` (the space it is given), not `h-svh` (the whole screen).

## 12. Mistakes and lessons
- **Quote scoped packages in PowerShell:** `npm install "@vis.gl/react-google-maps"`. Without quotes, PowerShell reads `@vis` as its own syntax and npm never runs.
- **Unused imports** work in dev but break the build. Run `npm run lint` before each commit.
- Headings (`<h1>`) contain only text, not form controls.
- Small SVGs look jagged on a 100% scale monitor. An even height, so it doesn't start on a half pixel, and a slightly larger size help.

## To do later
- Taxi app logos: a nullable column on `RideApps` (to be designed together). Store the file path, not the image itself.
- The selected taxi apps reset when the tab changes. They must also survive the login step.
- Before release: our own Map ID, and the privacy notice's section on data transfer abroad.

---

## Next step
**From / To:** address search with Google Places and picking a point on the map. Then "Find match", which asks guests to log in.

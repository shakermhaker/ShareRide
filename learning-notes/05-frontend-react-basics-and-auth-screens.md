# 05 — Frontend: React + TypeScript Basics, Auth Screens, and KVKK Texts

**Date:** December 20, 2026
**What we did:** Created the React + TypeScript frontend with Vite, connected it to the API through a proxy, took the visual design from Claude Design, switched to Tailwind CSS, built the login, verify-code and register screens, and recorded terms acceptance (KVKK) in the backend.

---

## 1. Setup decisions

| Decision | Why |
|---|---|
| **Vite** (not create-react-app) | CRA is abandoned; Vite is the standard, very fast dev server and bundler |
| **TypeScript** | Familiar from C#; types catch mistakes while writing; frontend types mirror backend DTOs |
| **ESLint** (not Oxlint) | Industry standard; `react-hooks` rules warn when hooks are misused |
| **Monorepo** (`frontend/` next to `ShareRide/`) | A backend endpoint and its frontend counterpart go into the same commit |
| **Mobile-first** | The app is used on the street, on a phone. Desktop = a centered phone-width column (`#root { max-width: 430px }`) |
| **Claude Design as a reference only** | Colors and layout come from the design; rules (KVKK, what anonymous users see) are ours |

### PWA (Progressive Web App)
Not part of React — a **web standard**. Three pieces: a **manifest** (name, icon → "Add to Home Screen"), a **service worker** (offline cache, **push notifications**), and **HTTPS**. One codebase, installable without an app store. We'll add it at the end with `vite-plugin-pwa`.

### ⭐ `node_modules` (interview answer)
> The folder where `npm install` downloads the project's dependencies **and their dependencies** (transitive).

| | |
|---|---|
| `package.json` | Which packages we need (`"react": "^19.3.1"` → `^` = any 19.x, not 20). Like `.csproj` |
| `package-lock.json` | Exact version of **every** package in the tree. **Committed.** |
| `node_modules` | **Not committed** (`.gitignore`); huge; always recreatable with `npm install` |
| `dependencies` / `devDependencies` | Needed at runtime (react) / only for development (vite, typescript, eslint) |
| `node_modules/.bin` | CLI tools; `npm run dev` finds `vite` here |
| Production? | No. `npm run build` bundles only the code that is actually **imported** into a few files in `dist/` |
| `npm ci` | CI install that follows the lock file exactly |
| `npm audit` | Like `dotnet list package --vulnerable` |

NuGet keeps packages in one shared folder (`~/.nuget/packages`); npm creates a `node_modules` per project.

## 2. Project files cheat sheet (no need to memorize)

| How often you touch it | Files |
|---|---|
| **Every day** | `src/**/*.tsx` components, `src/index.css` |
| **Sometimes** | `package.json` (adding packages), `vite.config.ts` (proxy, plugins) |
| **Almost never** | `tsconfig*.json`, `eslint.config.js`, `index.html`, `main.tsx` |

- `index.html` — the entry point: an empty `<div id="root">` and a script that loads `main.tsx`.
- `main.tsx` — mounts React into `#root` (like `Program.cs`). Wraps the app in `<StrictMode>` and `<BrowserRouter>`.
- `tsconfig.app.json` — TS settings for browser code. `"noEmit": true`: TypeScript only **type-checks**; Vite strips the types.
- `tsconfig.node.json` — for `vite.config.ts` (it runs in Node, not the browser).
- `public/` — served as-is (`/favicon.svg`); `src/assets/` — imported files get a hash in their name.

### ⚠️ `npm run dev` does NOT type-check
Vite just removes the types and runs the code, so a type error doesn't show up in the browser. `npm run build` runs `tsc -b` first and **fails** on type errors. We hit this: an unused `Navigate` import worked in dev and broke the build. Before every commit:
```
npm run lint
npm run build
```

## 3. Talking to the API: Vite proxy

```ts
server: {
  proxy: { '/api': { target: 'https://localhost:7046', secure: false } },
},
```
- The frontend calls `fetch('/api/auth/me')`; Vite forwards it to the API.
- For the browser, everything comes from **one origin** (`localhost:5173`) → **no CORS**, and our `SameSite=Strict` cookies just work. `Secure` cookies work on `http://localhost` because browsers treat localhost as secure.
- `secure: false` = accept the API's self-signed dev certificate (development only).
- Production will use the same idea: frontend and API under one domain.

## 4. Styling

### Design tokens
Colors, fonts and radii live in **one place** (`@theme` in `index.css`), like a constant in C#. Changing a color = one line.

### Self-hosted fonts (KVKK)
The design loaded fonts from `fonts.googleapis.com`, which sends every visitor's **IP address to Google**. We install them as npm packages (`@fontsource-variable/inter`, `@fontsource-variable/space-grotesk`) and serve them ourselves.

### CSS Modules → Tailwind CSS
We first used **CSS Modules** (`LoginPage.module.css`, `styles.page` → a unique hashed class name, so no collisions). Then we switched to **Tailwind CSS v4** while there was only one page.

| Option | Verdict |
|---|---|
| Bootstrap | Every site looks the same; overriding it to match our design means *more* CSS |
| MUI / Mantine / Chakra | Their own look (e.g. Material); hard to match our design |
| **Tailwind** | Industry standard; we keep our own design, it just makes CSS shorter |
| shadcn/ui | Tailwind-based components to copy in; later, for dialogs/toasts |

```css
@import 'tailwindcss';
@theme {
  --color-ink: #0E1116;      /* → bg-ink, text-ink, border-ink */
  --font-heading: '...';     /* → font-heading */
  --radius-button: 14px;     /* → rounded-button */
  --font-sans: 'Inter Variable', ...;  /* default font everywhere */
}
```
- Tailwind scans the code and generates CSS **only for classes that are used** (our CSS: ~4 kB gzip).
- Spacing: number × 4px (`h-14` = 56px). `[...]` = arbitrary value (`text-[32px]`). `focus:`, `disabled:`, `before:` = variants.
- **Preflight** (Tailwind's reset) removes margins from headings/paragraphs and link styles → add them explicitly (`underline`).
- Tailwind doesn't remove the need to know CSS (flex, gap, padding); it shortens it. Long `className`s are solved by extracting components.

## 5. React fundamentals

### Components and JSX
- A component is **a function that returns JSX**. Its name **must** start with a capital letter (`<loginPage />` would be treated as an HTML tag).
- One component per file, PascalCase file name (like one class per file in C#).
- JSX vs HTML: `className` (not `class`), `htmlFor` (not `for`), **camelCase** attributes (`strokeWidth`), numbers in braces (`{0.07}`), **every tag must be closed** (`<br />`), `{expression}` for JavaScript, `<>…</>` (fragment) to return several elements, `{' '}` to keep a space across line breaks.
- `currentColor` in SVG: the icon takes its color from CSS (`text-accent`), no hard-coded color.

### Props
Parameters passed to a component — like constructor parameters in C#:
```tsx
type VerifyFormProps = { email: string }
function VerifyForm({ email }: VerifyFormProps) { ... }
<VerifyForm email={email} />
```

### State: `useState`
```tsx
let email = ''                          // ❌ reset on every render, React doesn't know it changed
const [email, setEmail] = useState('')  // ✅ React keeps it and re-renders when it changes
```
- A component **re-runs on every render**. Normal variables are recreated; state is kept by React outside the function.
- `setX(...)` → React re-renders. **Anything visible that can change lives in state.**
- `useState<string | null>(null)` = like `string?` in C#.

### Controlled input
```tsx
<input value={email} onChange={(event) => setEmail(event.target.value)} />
```
React owns the value; every keystroke updates state. The basis of all React forms.

### ⭐ Object state and immutability (interview topic)
```tsx
setForm((current) => ({ ...current, [field]: value }))
```
- **Never mutate state** (`form.email = 'x'`): React compares by **reference** (`Object.is`); same object = "nothing changed" = no re-render.
- Always create a **new** object: `...current` copies, `[field]: value` overwrites one field. Same idea as C#'s `record with { Email = "x" }`.
- `(current) => ...` (functional update) uses the latest value, so quick successive updates don't overwrite each other.

### Hooks rules
Functions starting with `use` (`useState`, `useEffect`, `useNavigate`…). Call them **at the top of the component**, never inside `if`/loops. ESLint's `react-hooks` rules enforce this.

### `useEffect`: side effects
```tsx
useEffect(() => {
  const intervalId = setInterval(() => setNow(Date.now()), 1000)
  return () => clearInterval(intervalId)   // cleanup
}, [])                                     // [] = run once, when the component appears
```
- For talking to the world outside React: timers, browser APIs, subscriptions. Runs **after** render.
- Dependency array: `[]` = once; `[x]` = again whenever `x` changes.
- **Cleanup** runs when the component disappears. Without it the timer runs forever (memory leak). Like `IDisposable.Dispose()`.
- **StrictMode** (dev only) runs effects **twice** (run → cleanup → run) to expose missing cleanups. "Why does my request go twice?" → this.

### Derived state
The countdown is computed as `sentAt + 10 min - now`, not decremented every second. Browsers slow down timers in background tabs; computing from the real clock stays correct. (The server is still the source of truth for code expiry.)

### `useRef`
A box that survives renders but **doesn't** trigger a re-render when it changes. `ref={inputRef}` + `inputRef.current?.focus()` → focus an input after a wrong code.

### Lists and `key`
```tsx
{Array.from({ length: 6 }, (_, index) => <div key={index}>…</div>)}
```
`key` lets React track which element is which when a list changes. Index is fine for a fixed list; use record ids for lists that can reorder (messages).

### Conditional rendering
`{error && <p role="alert">{error}</p>}` — nothing if `error` is null. `{a ? <X /> : <Y />}` for either/or.

### Events
`event.preventDefault()` in `onSubmit` stops the browser's default behavior (posting the form and reloading the page).

## 6. Routing: SPA and React Router

- **SPA**: one `index.html`. The router changes the URL with the History API and draws the matching component — **no page reload**, state isn't lost, back button still works. (Proof: no new *document* request in the Network tab.)
- Package is `react-router` (v7+; `react-router-dom` in older tutorials).
- `<BrowserRouter>` wraps the app once (like `app.UseRouting()`); `<Routes>` + `<Route path element>` maps URLs to components; `path="*"` = 404.
- **`<Link to>` vs `<a href>`**: `<a>` reloads the whole page; `<Link>` only changes the URL.
- `<Navigate to="/login" replace />` redirects; `replace` avoids a history entry (no back-button loop).
- `navigate('/verify', { state: { email } })` passes data invisibly. **Personal data never goes into the URL** (it ends up in history and server logs).
- `navigate('/', { replace: true })` after login → back button doesn't return to the code screen.
- `location.key === 'default'` = first page of this tab (e.g. opened in a new tab) → "back" should go home instead of leaving the site.

## 7. API layer

Pages don't call `fetch` directly; they call functions in `src/api/` (like controllers not touching DbContext).

```ts
export class ApiError extends Error {
  readonly status: number
  readonly code: string   // backend error code, e.g. 'Auth.InvalidCode'
}

export async function apiPost(path: string, body?: unknown): Promise<void> {
  const response = await fetch(path, { method: 'POST', ... })
  if (!response.ok) throw await toApiError(response)
}
```

### ⭐ `fetch` does NOT throw on 4xx/5xx (interview question)
**`fetch` only rejects on a network error** (the server can't be reached at all). A `404`, `409` or `500` response is still a "successful" fetch. That's why we check **`response.ok`** (status 200–299) ourselves and throw an `ApiError`. Libraries like **axios** do this automatically.

- `ErrorResponse { code, message }` = the backend's `record ErrorResponse(string Code, string Message)`. Both sides speak the same contract.
- Pages decide by code: `err instanceof ApiError && err.code === 'User.EmailAlreadyExists'` → a specific message.
- `unknown` = a safe `object`: you must check what it is before using it. `Promise<T>` = C#'s `Task<T>`.

## 8. The screens

### Login
Controlled email input → `requestCode(email)` → `navigate('/verify', { state: { email } })`. The error message is generic on purpose: `request-code` returns 204 even for unknown emails (no account enumeration).

### Verify
- `VerifyPage` is a **gate**: no email in router state → redirect to `/login`; otherwise render `<VerifyForm email={email} />`. Splitting also fixed a TypeScript problem: after `if (!email) return`, inner functions still saw `string | undefined`; inside `VerifyForm` it's simply `string`.
- **Six boxes, one input**: an invisible input (`opacity-0`) over six display boxes. Paste works for free, and `autoComplete="one-time-code"` lets the phone suggest the code from email/SMS. `replace(/\D/g, '')` keeps digits only.
- Countdown (10 min) and resend cooldown (45 s) from one `now` state. Resending makes the old code useless because the backend checks only the **latest** code.

### Register
- Reusable components:
  - **`Button`**: `ButtonHTMLAttributes<HTMLButtonElement> & { variant?: ... }` (everything a `<button>` accepts + our variant). Default `type="button"` — in HTML a button inside a form defaults to `submit`.
  - **`TextField`**: label + input + optional `prefixText` (`+90`). `useId()` creates a unique id so each label points to its own input. `focus-within` highlights the whole box.
  - **`icons.tsx`**: named exports (`import { ArrowLeftIcon } from ...`); `{...props}` last so callers can override.
- TypeScript tools: **union types** (`'primary' | 'accent' | 'outline'`, `'Tr' | 'En'`), **`Record<K, V>`** (one entry per variant, compiler checks), **`keyof`**, **`typeof emptyForm`**, **rest/spread** (`...rest` / `{...rest}`).
- Phone: user types 10 digits, we send **E.164** (`+905xxxxxxxxx`); `pattern="5\d{9}"`.
- Language: from `navigator.language`, not asked.

### Small TypeScript notes
- `import { type SubmitEvent }`: `verbatimModuleSyntax` requires type-only imports to be marked, because types are erased.
- Most tutorials use `FormEvent`; the installed React types mark it **deprecated** → use `SubmitEvent` for `onSubmit`. (Checked in `node_modules/@types/react`.)
- `erasableSyntaxOnly`: no C#-style parameter properties (`constructor(public x)`); declare fields explicitly.

## 9. Emails and the "Turkish I problem"

- `type="email"` rejects `ı`, `ş`, `ğ` before the `@`. Correct: providers don't allow them. The real risk is typing `ı` instead of `i` (`gmaıl.com`) → a clearer message later with i18n.
- ⭐ Backend uses `ToLowerInvariant()`. Plain `ToLower()` on a Turkish-culture server turns `"MAIL"` into `"maıl"` — the famous **Turkish I problem** (interview topic).

## 10. KVKK: three different things

Not legal advice — the texts are **drafts** and need a lawyer before going live.

| Concept | What | Consent needed? | What we store |
|---|---|---|---|
| **Aydınlatma metni** (KVKK art. 10) | Informing: what data, why, how long, shared with whom, your rights | **No**, showing it is enough | The **version** shown |
| **Kullanım Koşulları** (Terms) | The contract with the user | **Yes**, accepted | Version + **when** |
| **Açık rıza** (explicit consent) | Only when there is **no other legal basis**; free, informed, withdrawable | Yes, separate and optional | When given / withdrawn |

- Our core data (name, email, phone, trip, messages) is processed to provide the service → **contract performance** (art. 5/2-c); no explicit consent needed.
- ⚠️ Don't turn the privacy notice into consent ("I've read and accept…"). Our checkbox now says only **"I agree to the Terms of Use"**; the privacy notice is a separate link. Links open in a **new tab** so the form isn't lost.
- We don't store the text per user — texts are versioned; per user we store **which version and when**.

### What we built (the simple option, by choice)
- `Users`: `TermsVersion`, `TermsAcceptedAt`, `PrivacyNoticeVersion` (nullable — older users have no value). Migration `AddTermsAcceptanceToUsers`.
- `Domain/Common/LegalDocuments.cs`: current versions (`1`). `User.AcceptTerms(...)` sets them.
- `RegisterUserRequest.AcceptTerms` → handler returns `User.TermsNotAccepted` (400) if false. The backend writes the current version itself; the client only says "accepted".
- Frontend: draft TR texts in `src/legal/documents.ts`, `/privacy` and `/terms` via one `LegalDocumentPage` component. Versions must match the backend constant.
- Later (only when needed): separate `LegalDocuments` + `UserAcceptances` tables to keep history, re-acceptance flow when a version changes, lawyer review, cross-border transfer (art. 9).

## 11. Mistakes and lessons

- I said the heading would use Space Grotesk before any CSS set it — check claims against the code.
- I said "react-router v7"; the installed version was **8.5.5** (the API we use is the same).
- Before handing over code, I compiled and linted it in a temporary file — that's how the `string | undefined` closure problem was caught before you typed it.

---

## Next step

**Session management:** `GET /api/auth/me` on startup, an **AuthContext** (React Context) for the signed-in user, **protected routes**, a **single-flight refresh** on 401 (only one `/refresh` call even if several requests fail at once), and a **logout** button. Then i18n (TR/EN) or the home screen with the map.

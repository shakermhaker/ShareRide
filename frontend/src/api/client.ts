export type ErrorResponse = {
  code: string
  message: string
}

export class ApiError extends Error {
  readonly status: number
  readonly code: string

  constructor(status: number, code: string, message: string) {
    super(message)
    this.status = status
    this.code = code
  }
}

export async function apiGet<T>(path: string): Promise<T> {
  const response = await request('GET', path)
  return (await response.json()) as T
}

export async function apiPost(path: string, body?: unknown): Promise<void> {
  await request('POST', path, body)
}

async function request(method: string, path: string, body?: unknown): Promise<Response> {
  let response = await send(method, path, body)

  // Access token expired: refresh the session once, then repeat the request.
  if (response.status === 401 && (await refreshSession())) {
    response = await send(method, path, body)
  }

  if (!response.ok) {
    throw await toApiError(response)
  }
  return response
}

function send(method: string, path: string, body?: unknown) {
  return fetch(path, {
    method,
    headers: body === undefined ? undefined : { 'Content-Type': 'application/json' },
    body: body === undefined ? undefined : JSON.stringify(body),
  })
}

let refreshPromise: Promise<boolean> | null = null

// Single-flight: requests that fail together share one refresh call.
function refreshSession(): Promise<boolean> {
  refreshPromise ??= navigator.locks
    // The lock is shared by all tabs, so two tabs never refresh at the same time.
    .request('auth-refresh', sendRefresh)
    .finally(() => {
      refreshPromise = null
    })
  return refreshPromise
}

async function sendRefresh(): Promise<boolean> {
  const response = await send('POST', '/api/auth/refresh')
  if (response.status === 401) return false
  if (!response.ok) throw await toApiError(response)
  return true
}

async function toApiError(response: Response): Promise<ApiError> {
  try {
    const data = (await response.json()) as Partial<ErrorResponse>
    if (data.code) {
      return new ApiError(response.status, data.code, data.message ?? '')
    }
  } catch {
    // Body is not JSON (e.g. a proxy error page)
  }
  return new ApiError(response.status, 'Unknown', response.statusText)
}
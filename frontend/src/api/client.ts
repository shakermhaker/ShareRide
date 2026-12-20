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

export async function apiPost(path: string, body?: unknown): Promise<void> {
  const response = await fetch(path, {
    method: 'POST',
    headers: body === undefined ? undefined : { 'Content-Type': 'application/json' },
    body: body === undefined ? undefined : JSON.stringify(body),
  })

  if (!response.ok) {
    throw await toApiError(response)
  }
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
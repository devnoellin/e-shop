export interface ApiErrorPayload {
  code: string
  message: string
}

export interface ApiEnvelope<T> {
  success: boolean
  data: T | null
  error: ApiErrorPayload | null
}

const HTTP_STATUS_BAD_REQUEST = 400

export class ApiClientError extends Error {
  public readonly code: string
  public readonly status: number

  constructor(code: string, message: string, status = HTTP_STATUS_BAD_REQUEST) {
    super(message)
    this.code = code
    this.status = status
  }
}

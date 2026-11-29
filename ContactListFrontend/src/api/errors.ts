import axios from 'axios'
import type { ProblemDetails } from '../types/api'

const DEFAULT_MESSAGE = 'Wystąpił nieoczekiwany błąd.'
const NETWORK_MESSAGE = 'Brak połączenia z serwerem.'
const VALIDATION_MESSAGE = 'Popraw zaznaczone pola formularza.'

export function isCanceled(error: unknown): boolean {
  return axios.isCancel(error)
}

export function getProblem(error: unknown): ProblemDetails | null {
  if (!axios.isAxiosError(error)) {
    return null
  }
  const data = error.response?.data
  return data && typeof data === 'object' ? (data as ProblemDetails) : null
}

export function getStatus(error: unknown): number | null {
  return axios.isAxiosError(error) ? (error.response?.status ?? null) : null
}

export function getErrorMessage(error: unknown, fallback = DEFAULT_MESSAGE): string {
  if (axios.isAxiosError(error) && !error.response) {
    return NETWORK_MESSAGE
  }
  const problem = getProblem(error)
  if (problem?.errors && Object.keys(problem.errors).length > 0) {
    return VALIDATION_MESSAGE
  }
  if (problem?.title) {
    return problem.title
  }
  if (getStatus(error) === 401) {
    return 'Musisz się zalogować, aby wykonać tę operację.'
  }
  return fallback
}

function normalizeFieldName(key: string): string {
  const name = key.replace(/^\$\./, '').split('.').pop() ?? key
  return name.charAt(0).toLowerCase() + name.slice(1)
}

export function getFieldErrors(error: unknown): Record<string, string> {
  const errors = getProblem(error)?.errors
  if (!errors) {
    return {}
  }
  return Object.entries(errors).reduce<Record<string, string>>((result, [key, messages]) => {
    if (messages.length > 0) {
      result[normalizeFieldName(key)] = messages[0]
    }
    return result
  }, {})
}

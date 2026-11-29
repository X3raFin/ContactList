import type { AuthUser, LoginRequest } from '../types/auth'
import { apiClient } from './client'

export async function login(request: LoginRequest): Promise<AuthUser> {
  const { data } = await apiClient.post<AuthUser>('/auth/login', request)
  return data
}

export async function getCurrentUser(): Promise<AuthUser> {
  const { data } = await apiClient.get<AuthUser>('/auth/me')
  return data
}

export async function logout(): Promise<void> {
  await apiClient.post('/auth/logout')
}

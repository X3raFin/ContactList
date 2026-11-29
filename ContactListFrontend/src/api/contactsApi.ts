import type { PagedResult } from '../types/api'
import type { ContactDetails, ContactListItem, ContactWritePayload } from '../types/contact'
import { apiClient } from './client'

export async function getContactsPage(
  page: number,
  pageSize: number,
  signal?: AbortSignal,
): Promise<PagedResult<ContactListItem>> {
  const { data } = await apiClient.get<PagedResult<ContactListItem>>('/contacts', {
    params: { page, pageSize },
    signal,
  })
  return data
}

export async function getContact(id: number, signal?: AbortSignal): Promise<ContactDetails> {
  const { data } = await apiClient.get<ContactDetails>(`/contacts/${id}`, { signal })
  return data
}

export async function createContact(payload: ContactWritePayload): Promise<ContactDetails> {
  const { data } = await apiClient.post<ContactDetails>('/contacts', payload)
  return data
}

export async function updateContact(id: number, payload: ContactWritePayload): Promise<void> {
  await apiClient.put(`/contacts/${id}`, payload)
}

export async function deleteContact(id: number): Promise<void> {
  await apiClient.delete(`/contacts/${id}`)
}

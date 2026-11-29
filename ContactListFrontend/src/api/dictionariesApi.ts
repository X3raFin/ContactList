import type { DictionaryItem } from '../types/dictionary'
import { apiClient } from './client'

export async function getCategories(): Promise<DictionaryItem[]> {
  const { data } = await apiClient.get<DictionaryItem[]>('/categories')
  return data
}

export async function getBusinessSubCategories(): Promise<DictionaryItem[]> {
  const { data } = await apiClient.get<DictionaryItem[]>('/business-subcategories')
  return data
}

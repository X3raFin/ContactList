import { useEffect, useState } from 'react'
import { toast } from 'sonner'
import { getBusinessSubCategories, getCategories } from '../api/dictionariesApi'
import { getErrorMessage } from '../api/errors'
import type { DictionaryItem } from '../types/dictionary'

export function useDictionaries(enabled: boolean) {
  const [categories, setCategories] = useState<DictionaryItem[]>([])
  const [subCategories, setSubCategories] = useState<DictionaryItem[]>([])
  const [loaded, setLoaded] = useState(false)

  useEffect(() => {
    if (!enabled || loaded) {
      return
    }
    let active = true
    Promise.all([getCategories(), getBusinessSubCategories()])
      .then(([categoryItems, subCategoryItems]) => {
        if (!active) {
          return
        }
        setCategories([...categoryItems].sort((a, b) => a.id - b.id))
        setSubCategories(subCategoryItems)
        setLoaded(true)
      })
      .catch((error: unknown) => {
        if (active) {
          toast.error(getErrorMessage(error, 'Nie udało się pobrać kategorii.'))
        }
      })
    return () => {
      active = false
    }
  }, [enabled, loaded])

  return { categories, subCategories, loaded }
}

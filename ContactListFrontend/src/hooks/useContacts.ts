import { useCallback, useEffect, useState } from 'react'
import { toast } from 'sonner'
import { getContactsPage } from '../api/contactsApi'
import { getErrorMessage, isCanceled } from '../api/errors'
import type { PagedResult } from '../types/api'
import type { ContactListItem } from '../types/contact'

export const PAGE_SIZE = 20

export function useContacts() {
  const [page, setPage] = useState(1)
  const [data, setData] = useState<PagedResult<ContactListItem> | null>(null)
  const [loading, setLoading] = useState(true)
  const [reloadKey, setReloadKey] = useState(0)

  useEffect(() => {
    const controller = new AbortController()
    getContactsPage(page, PAGE_SIZE, controller.signal)
      .then((result) => {
        if (result.items.length === 0 && page > 1) {
          setPage((current) => current - 1)
          return
        }
        setData(result)
        setLoading(false)
      })
      .catch((error: unknown) => {
        if (isCanceled(error)) {
          return
        }
        toast.error(getErrorMessage(error, 'Nie udało się pobrać listy kontaktów.'))
        setLoading(false)
      })
    return () => controller.abort()
  }, [page, reloadKey])

  const goToPage = useCallback((nextPage: number) => {
    setLoading(true)
    setPage(nextPage)
  }, [])

  const reload = useCallback(() => {
    setLoading(true)
    setReloadKey((key) => key + 1)
  }, [])

  return { data, page, goToPage, loading, reload }
}

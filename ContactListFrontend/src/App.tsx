import { useCallback, useState } from 'react'
import { useAuth } from './auth/useAuth'
import { ContactDetailsModal } from './components/contacts/ContactDetailsModal'
import { ContactFormModal } from './components/contacts/ContactFormModal'
import { ContactsTable } from './components/contacts/ContactsTable'
import { ContactsToolbar } from './components/contacts/ContactsToolbar'
import { DeleteContactDialog } from './components/contacts/DeleteContactDialog'
import { Pagination } from './components/contacts/Pagination'
import { Background } from './components/layout/Background'
import { Header } from './components/layout/Header'
import { PAGE_SIZE, useContacts } from './hooks/useContacts'
import type { ContactListItem, ContactReference } from './types/contact'

type ModalState =
  | { type: 'none' }
  | { type: 'details'; id: number }
  | { type: 'create' }
  | { type: 'edit'; id: number }
  | { type: 'delete'; contact: ContactReference }

export default function App() {
  const { isAuthenticated } = useAuth()
  const { data, page, goToPage, loading, reload } = useContacts()
  const [requestedModal, setModal] = useState<ModalState>({ type: 'none' })
  const modal: ModalState =
    isAuthenticated || requestedModal.type === 'details' ? requestedModal : { type: 'none' }

  const closeModal = useCallback(() => setModal({ type: 'none' }), [])

  const handleSaved = useCallback(() => {
    closeModal()
    reload()
  }, [closeModal, reload])

  const openDetails = (contact: ContactListItem) => setModal({ type: 'details', id: contact.id })
  const openEdit = (contact: ContactListItem) => setModal({ type: 'edit', id: contact.id })
  const openDelete = (contact: ContactListItem) =>
    setModal({ type: 'delete', contact: { id: contact.id, name: contact.name, lastName: contact.lastName } })

  return (
    <>
      <Background />
      <div className="mx-auto max-w-[1200px] px-5 pb-16 sm:px-8">
        <Header />
        <main>
          <ContactsToolbar
            totalCount={data?.totalCount ?? null}
            canEdit={isAuthenticated}
            onAdd={() => setModal({ type: 'create' })}
          />
          <div className="overflow-hidden rounded-2xl border border-slate-400/15 bg-ink-900/70 shadow-[0_30px_80px_rgba(2,6,23,0.6)] backdrop-blur-sm">
            <ContactsTable
              contacts={data?.items ?? []}
              loading={loading}
              canEdit={isAuthenticated}
              onSelect={openDetails}
              onEdit={openEdit}
              onDelete={openDelete}
            />
            {data && data.totalCount > 0 && (
              <Pagination
                page={page}
                pageSize={PAGE_SIZE}
                totalCount={data.totalCount}
                totalPages={data.totalPages}
                disabled={loading}
                onChange={goToPage}
              />
            )}
          </div>
        </main>
      </div>

      {modal.type === 'details' && (
        <ContactDetailsModal
          contactId={modal.id}
          canEdit={isAuthenticated}
          onClose={closeModal}
          onEdit={(id) => setModal({ type: 'edit', id })}
          onDelete={(contact) => setModal({ type: 'delete', contact })}
        />
      )}
      {(modal.type === 'create' || modal.type === 'edit') && (
        <ContactFormModal
          key={modal.type === 'edit' ? `edit-${modal.id}` : 'create'}
          contactId={modal.type === 'edit' ? modal.id : null}
          onClose={closeModal}
          onSaved={handleSaved}
        />
      )}
      {modal.type === 'delete' && (
        <DeleteContactDialog contact={modal.contact} onClose={closeModal} onDeleted={handleSaved} />
      )}
    </>
  )
}

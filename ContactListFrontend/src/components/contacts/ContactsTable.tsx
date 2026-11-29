import type { ContactListItem } from '../../types/contact'
import { EmptyState } from '../ui/EmptyState'
import { ContactRow } from './ContactRow'

interface ContactsTableProps {
  contacts: ContactListItem[]
  loading: boolean
  canEdit: boolean
  onSelect: (contact: ContactListItem) => void
  onEdit: (contact: ContactListItem) => void
  onDelete: (contact: ContactListItem) => void
}

const headerCellClass = 'px-5 py-3.5 text-xs font-semibold tracking-[0.06em] text-text-muted uppercase'

function SkeletonRow() {
  return (
    <tr className="border-t border-slate-400/10">
      <td className="px-5 py-3.5">
        <div className="flex items-center gap-3">
          <span className="size-[34px] animate-pulse rounded-full bg-slate-400/15" />
          <span className="h-3.5 w-36 animate-pulse rounded bg-slate-400/15" />
        </div>
      </td>
      <td className="px-5 py-3.5">
        <span className="block h-3.5 w-52 animate-pulse rounded bg-slate-400/10" />
      </td>
      <td className="px-5 py-3.5">
        <span className="block h-[26px] w-20 animate-pulse rounded-full bg-slate-400/10" />
      </td>
      <td className="px-5 py-3.5" />
    </tr>
  )
}

export function ContactsTable({ contacts, loading, canEdit, onSelect, onEdit, onDelete }: ContactsTableProps) {
  if (!loading && contacts.length === 0) {
    return (
      <EmptyState
        title="Brak kontaktów"
        description={canEdit ? 'Dodaj pierwszy kontakt przyciskiem „Dodaj kontakt”.' : 'Zaloguj się, aby dodać pierwszy kontakt.'}
      />
    )
  }

  return (
    <div className="overflow-x-auto">
      <table className="w-full min-w-[760px] border-collapse text-sm" aria-busy={loading}>
        <caption className="sr-only">Lista kontaktów</caption>
        <thead>
          <tr className="bg-slate-400/[0.06] text-left">
            <th scope="col" className={headerCellClass}>
              Imię i nazwisko
            </th>
            <th scope="col" className={headerCellClass}>
              Email
            </th>
            <th scope="col" className={headerCellClass}>
              Kategoria
            </th>
            <th scope="col" className={`${headerCellClass} text-right`}>
              Akcje
            </th>
          </tr>
        </thead>
        <tbody>
          {loading && contacts.length === 0
            ? Array.from({ length: 6 }, (_, index) => <SkeletonRow key={index} />)
            : contacts.map((contact) => (
                <ContactRow
                  key={contact.id}
                  contact={contact}
                  canEdit={canEdit}
                  onSelect={onSelect}
                  onEdit={onEdit}
                  onDelete={onDelete}
                />
              ))}
        </tbody>
      </table>
    </div>
  )
}

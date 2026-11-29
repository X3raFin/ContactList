import { useEffect, useState, type ReactNode } from 'react'
import { toast } from 'sonner'
import { getContact } from '../../api/contactsApi'
import { getErrorMessage, isCanceled } from '../../api/errors'
import { categoryLabel, subCategoryLabel } from '../../constants/categories'
import type { ContactDetails, ContactReference } from '../../types/contact'
import { formatDate } from '../../utils/format'
import { Avatar } from '../ui/Avatar'
import { Button } from '../ui/Button'
import { CalendarIcon, MailIcon, PencilIcon, PhoneIcon, TagIcon, TrashIcon } from '../ui/icons'
import { Modal } from '../ui/Modal'
import { Spinner } from '../ui/Spinner'
import { CategoryBadge } from './CategoryBadge'

interface ContactDetailsModalProps {
  contactId: number
  canEdit: boolean
  onClose: () => void
  onEdit: (id: number) => void
  onDelete: (contact: ContactReference) => void
}

function DetailItem({ icon, label, children }: { icon: ReactNode; label: string; children: ReactNode }) {
  return (
    <div className="flex items-start gap-3 rounded-xl border border-slate-400/10 bg-white/[0.02] p-4">
      <span className="mt-0.5 inline-flex size-8 shrink-0 items-center justify-center rounded-lg bg-blue-500/10 text-blue-300">
        {icon}
      </span>
      <div className="flex min-w-0 flex-col gap-1">
        <dt className="text-xs font-medium text-text-muted">{label}</dt>
        <dd className="m-0 text-sm break-words text-text-strong">{children}</dd>
      </div>
    </div>
  )
}

function subCategoryText(contact: ContactDetails): string {
  if (contact.businessSubCategoryName) {
    return subCategoryLabel(contact.businessSubCategoryName)
  }
  return contact.otherCategory ?? 'Brak'
}

export function ContactDetailsModal({ contactId, canEdit, onClose, onEdit, onDelete }: ContactDetailsModalProps) {
  const [contact, setContact] = useState<ContactDetails | null>(null)

  useEffect(() => {
    const controller = new AbortController()
    getContact(contactId, controller.signal)
      .then(setContact)
      .catch((error: unknown) => {
        if (isCanceled(error)) {
          return
        }
        toast.error(getErrorMessage(error, 'Nie udało się pobrać szczegółów kontaktu.'))
        onClose()
      })
    return () => controller.abort()
  }, [contactId, onClose])

  const footer =
    contact && canEdit ? (
      <>
        <Button
          variant="dangerOutline"
          icon={<TrashIcon width={15} height={15} />}
          onClick={() => onDelete({ id: contact.id, name: contact.name, lastName: contact.lastName })}
        >
          Usuń
        </Button>
        <Button icon={<PencilIcon width={15} height={15} />} onClick={() => onEdit(contact.id)}>
          Edytuj
        </Button>
      </>
    ) : (
      <Button variant="secondary" onClick={onClose}>
        Zamknij
      </Button>
    )

  return (
    <Modal open title="Szczegóły kontaktu" onClose={onClose} footer={footer}>
      {contact ? (
        <div className="flex flex-col gap-5">
          <div className="flex items-center gap-4">
            <Avatar name={contact.name} lastName={contact.lastName} size="lg" />
            <div className="flex flex-col items-start gap-1.5">
              <p className="font-display text-2xl font-semibold tracking-tight text-text-strong">
                {contact.name} {contact.lastName}
              </p>
              <CategoryBadge name={contact.categoryName} />
            </div>
          </div>
          <dl className="m-0 grid gap-3 sm:grid-cols-2">
            <DetailItem icon={<MailIcon />} label="Email">
              <a href={`mailto:${contact.email}`} className="text-blue-300 hover:text-blue-200">
                {contact.email}
              </a>
            </DetailItem>
            <DetailItem icon={<PhoneIcon />} label="Telefon">
              <a href={`tel:${contact.phoneNumber.replace(/\s+/g, '')}`} className="text-blue-300 hover:text-blue-200">
                {contact.phoneNumber}
              </a>
            </DetailItem>
            <DetailItem icon={<CalendarIcon />} label="Data urodzenia">
              {formatDate(contact.dateOfBirth)}
            </DetailItem>
            <DetailItem icon={<TagIcon />} label={`Kategoria · ${categoryLabel(contact.categoryName)}`}>
              Podkategoria: {subCategoryText(contact)}
            </DetailItem>
          </dl>
        </div>
      ) : (
        <div className="flex items-center justify-center gap-3 py-10 text-text-muted">
          <Spinner className="size-5" />
          Wczytywanie szczegółów…
        </div>
      )}
    </Modal>
  )
}

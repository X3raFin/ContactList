import type { ContactListItem } from '../../types/contact'
import { Avatar } from '../ui/Avatar'
import { Button } from '../ui/Button'
import { PencilIcon, TrashIcon } from '../ui/icons'
import { CategoryBadge } from './CategoryBadge'

interface ContactRowProps {
  contact: ContactListItem
  canEdit: boolean
  onSelect: (contact: ContactListItem) => void
  onEdit: (contact: ContactListItem) => void
  onDelete: (contact: ContactListItem) => void
}

export function ContactRow({ contact, canEdit, onSelect, onEdit, onDelete }: ContactRowProps) {
  const fullName = `${contact.name} ${contact.lastName}`

  return (
    <tr
      onClick={() => onSelect(contact)}
      className="cursor-pointer border-t border-slate-400/10 transition-colors hover:bg-blue-400/[0.06]"
    >
      <td className="px-5 py-3.5">
        <div className="flex items-center gap-3">
          <Avatar name={contact.name} lastName={contact.lastName} />
          <span className="font-medium text-text-strong">{fullName}</span>
        </div>
      </td>
      <td className="px-5 py-3.5 text-slate-300">{contact.email}</td>
      <td className="px-5 py-3.5">
        <CategoryBadge name={contact.categoryName} />
      </td>
      <td className="px-5 py-2.5 text-right whitespace-nowrap" onClick={(event) => event.stopPropagation()}>
        <div className="inline-flex items-center gap-1.5">
          <Button variant="ghost" size="sm" onClick={() => onSelect(contact)} aria-label={`Szczegóły: ${fullName}`}>
            Szczegóły
          </Button>
          {canEdit && (
            <>
              <Button
                variant="secondary"
                size="icon"
                onClick={() => onEdit(contact)}
                aria-label={`Edytuj kontakt: ${fullName}`}
                icon={<PencilIcon width={15} height={15} />}
              />
              <Button
                variant="dangerOutline"
                size="icon"
                onClick={() => onDelete(contact)}
                aria-label={`Usuń kontakt: ${fullName}`}
                icon={<TrashIcon width={15} height={15} />}
              />
            </>
          )}
        </div>
      </td>
    </tr>
  )
}

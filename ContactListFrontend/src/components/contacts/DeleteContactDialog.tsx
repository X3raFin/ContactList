import { useState } from 'react'
import { toast } from 'sonner'
import { deleteContact } from '../../api/contactsApi'
import { getErrorMessage } from '../../api/errors'
import type { ContactReference } from '../../types/contact'
import { Button } from '../ui/Button'
import { Modal } from '../ui/Modal'

interface DeleteContactDialogProps {
  contact: ContactReference
  onClose: () => void
  onDeleted: () => void
}

export function DeleteContactDialog({ contact, onClose, onDeleted }: DeleteContactDialogProps) {
  const [deleting, setDeleting] = useState(false)
  const fullName = `${contact.name} ${contact.lastName}`

  const handleDelete = async () => {
    setDeleting(true)
    try {
      await deleteContact(contact.id)
      toast.success(`Usunięto kontakt ${fullName}.`)
      onDeleted()
    } catch (error) {
      toast.error(getErrorMessage(error, 'Nie udało się usunąć kontaktu.'))
      setDeleting(false)
    }
  }

  return (
    <Modal
      open
      size="sm"
      title="Usunąć kontakt?"
      onClose={onClose}
      footer={
        <>
          <Button variant="secondary" onClick={onClose} disabled={deleting}>
            Anuluj
          </Button>
          <Button variant="danger" onClick={handleDelete} loading={deleting}>
            Usuń
          </Button>
        </>
      }
    >
      <p className="text-sm text-text-muted">
        Kontakt <span className="font-semibold text-text-strong">{fullName}</span> zostanie trwale usunięty. Tej operacji
        nie można cofnąć.
      </p>
    </Modal>
  )
}

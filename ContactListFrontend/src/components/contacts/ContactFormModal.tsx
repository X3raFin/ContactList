import { useEffect, useState, type FormEvent } from 'react'
import { toast } from 'sonner'
import { createContact, getContact, updateContact } from '../../api/contactsApi'
import { getErrorMessage, getFieldErrors, getProblem, getStatus, isCanceled } from '../../api/errors'
import { categoryLabel, subCategoryLabel } from '../../constants/categories'
import { useDictionaries } from '../../hooks/useDictionaries'
import { todayIso } from '../../utils/format'
import { Button } from '../ui/Button'
import { Modal } from '../ui/Modal'
import { SelectField } from '../ui/SelectField'
import { Spinner } from '../ui/Spinner'
import { TextField } from '../ui/TextField'
import {
  emptyFormValues,
  isBusiness,
  isOther,
  PASSWORD_HINT,
  toPayload,
  validateContactForm,
  valuesFromContact,
  type ContactFormErrors,
  type ContactFormValues,
} from './contactForm'

interface ContactFormModalProps {
  contactId: number | null
  onClose: () => void
  onSaved: () => void
}

const FORM_ID = 'contact-form'

export function ContactFormModal({ contactId, onClose, onSaved }: ContactFormModalProps) {
  const isEdit = contactId !== null
  const { categories, subCategories, loaded } = useDictionaries(true)
  const [values, setValues] = useState<ContactFormValues>(emptyFormValues)
  const [errors, setErrors] = useState<ContactFormErrors>({})
  const [loadingContact, setLoadingContact] = useState(isEdit)
  const [submitting, setSubmitting] = useState(false)

  useEffect(() => {
    if (contactId === null) {
      return
    }
    const controller = new AbortController()
    getContact(contactId, controller.signal)
      .then((contact) => {
        setValues(valuesFromContact(contact))
        setLoadingContact(false)
      })
      .catch((error: unknown) => {
        if (isCanceled(error)) {
          return
        }
        toast.error(getErrorMessage(error, 'Nie udało się pobrać kontaktu do edycji.'))
        onClose()
      })
    return () => controller.abort()
  }, [contactId, onClose])

  const setField = (field: keyof ContactFormValues, value: string) => {
    setValues((current) => ({ ...current, [field]: value }))
    setErrors((current) => ({ ...current, [field]: undefined }))
  }

  const setCategory = (value: string) => {
    setValues((current) => {
      const next = { ...current, categoryId: value }
      return {
        ...next,
        businessSubCategoryId: isBusiness(next) ? current.businessSubCategoryId : '',
        otherCategory: isOther(next) ? current.otherCategory : '',
      }
    })
    setErrors((current) => ({ ...current, categoryId: undefined, businessSubCategoryId: undefined, otherCategory: undefined }))
  }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    const validationErrors = validateContactForm(values, !isEdit)
    if (Object.keys(validationErrors).length > 0) {
      setErrors(validationErrors)
      toast.error('Popraw zaznaczone pola formularza.')
      return
    }
    setSubmitting(true)
    try {
      const payload = toPayload(values)
      if (contactId === null) {
        await createContact(payload)
        toast.success('Kontakt został dodany.')
      } else {
        await updateContact(contactId, payload)
        toast.success('Zmiany zostały zapisane.')
      }
      onSaved()
    } catch (error) {
      const serverErrors: ContactFormErrors = getFieldErrors(error)
      if (getStatus(error) === 409) {
        serverErrors.email = getProblem(error)?.title ?? 'Email jest już zajęty.'
      }
      setErrors(serverErrors)
      toast.error(getErrorMessage(error, 'Nie udało się zapisać kontaktu.'))
    } finally {
      setSubmitting(false)
    }
  }

  const ready = loaded && !loadingContact
  const categoryOptions = categories.map((category) => ({ value: String(category.id), label: categoryLabel(category.name) }))
  const subCategoryOptions = subCategories.map((item) => ({ value: String(item.id), label: subCategoryLabel(item.name) }))

  return (
    <Modal
      open
      size="lg"
      title={isEdit ? 'Edytuj kontakt' : 'Nowy kontakt'}
      description={isEdit ? 'Zmień dane i zapisz. Puste hasło zostawia dotychczasowe.' : 'Uzupełnij dane nowego kontaktu.'}
      onClose={onClose}
      footer={
        <>
          <Button variant="secondary" onClick={onClose} disabled={submitting}>
            Anuluj
          </Button>
          <Button type="submit" form={FORM_ID} loading={submitting} disabled={!ready}>
            {isEdit ? 'Zapisz zmiany' : 'Dodaj kontakt'}
          </Button>
        </>
      }
    >
      {ready ? (
        <form id={FORM_ID} onSubmit={handleSubmit} noValidate className="grid gap-4 sm:grid-cols-2">
          <TextField
            label="Imię"
            required
            maxLength={20}
            autoComplete="off"
            value={values.name}
            error={errors.name}
            onChange={(event) => setField('name', event.target.value)}
          />
          <TextField
            label="Nazwisko"
            required
            maxLength={25}
            autoComplete="off"
            value={values.lastName}
            error={errors.lastName}
            onChange={(event) => setField('lastName', event.target.value)}
          />
          <TextField
            label="Email"
            type="email"
            required
            maxLength={254}
            autoComplete="off"
            value={values.email}
            error={errors.email}
            onChange={(event) => setField('email', event.target.value)}
          />
          <TextField
            label="Telefon"
            type="tel"
            required
            maxLength={20}
            autoComplete="off"
            placeholder="+48 600 100 200"
            value={values.phoneNumber}
            error={errors.phoneNumber}
            onChange={(event) => setField('phoneNumber', event.target.value)}
          />
          <TextField
            label="Data urodzenia"
            type="date"
            required
            max={todayIso()}
            value={values.dateOfBirth}
            error={errors.dateOfBirth}
            onChange={(event) => setField('dateOfBirth', event.target.value)}
          />
          <TextField
            label={isEdit ? 'Nowe hasło' : 'Hasło'}
            type="password"
            required={!isEdit}
            maxLength={128}
            autoComplete="new-password"
            value={values.password}
            error={errors.password}
            hint={isEdit ? `Zostaw puste, aby nie zmieniać. ${PASSWORD_HINT}` : PASSWORD_HINT}
            onChange={(event) => setField('password', event.target.value)}
          />
          <SelectField
            label="Kategoria"
            required
            placeholder="Wybierz kategorię"
            options={categoryOptions}
            value={values.categoryId}
            error={errors.categoryId}
            onChange={(event) => setCategory(event.target.value)}
          />
          {isBusiness(values) && (
            <SelectField
              label="Podkategoria"
              placeholder="— brak —"
              options={subCategoryOptions}
              value={values.businessSubCategoryId}
              error={errors.businessSubCategoryId}
              onChange={(event) => setField('businessSubCategoryId', event.target.value)}
            />
          )}
          {isOther(values) && (
            <TextField
              label="Własna podkategoria"
              maxLength={20}
              placeholder="np. Sąsiad"
              value={values.otherCategory}
              error={errors.otherCategory}
              onChange={(event) => setField('otherCategory', event.target.value)}
            />
          )}
        </form>
      ) : (
        <div className="flex items-center justify-center gap-3 py-10 text-text-muted">
          <Spinner className="size-5" />
          Wczytywanie formularza…
        </div>
      )}
    </Modal>
  )
}

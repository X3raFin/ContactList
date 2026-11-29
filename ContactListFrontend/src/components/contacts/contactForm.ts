import { BUSINESS_CATEGORY_ID, OTHER_CATEGORY_ID } from '../../constants/categories'
import type { ContactDetails, ContactWritePayload } from '../../types/contact'
import { todayIso } from '../../utils/format'

export interface ContactFormValues {
  name: string
  lastName: string
  email: string
  password: string
  phoneNumber: string
  dateOfBirth: string
  categoryId: string
  businessSubCategoryId: string
  otherCategory: string
}

export type ContactFormErrors = Partial<Record<keyof ContactFormValues, string>>

const PASSWORD_PATTERN = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).{8,128}$/
const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
const PHONE_PATTERN = /^[+\d][\d\s()-]{5,19}$/

export const PASSWORD_HINT = '8–128 znaków, mała i wielka litera, cyfra oraz znak specjalny.'

export const emptyFormValues: ContactFormValues = {
  name: '',
  lastName: '',
  email: '',
  password: '',
  phoneNumber: '',
  dateOfBirth: '',
  categoryId: '',
  businessSubCategoryId: '',
  otherCategory: '',
}

export function valuesFromContact(contact: ContactDetails): ContactFormValues {
  return {
    name: contact.name,
    lastName: contact.lastName,
    email: contact.email,
    password: '',
    phoneNumber: contact.phoneNumber,
    dateOfBirth: contact.dateOfBirth,
    categoryId: String(contact.categoryId),
    businessSubCategoryId: contact.businessSubCategoryId ? String(contact.businessSubCategoryId) : '',
    otherCategory: contact.otherCategory ?? '',
  }
}

export function isBusiness(values: ContactFormValues): boolean {
  return Number(values.categoryId) === BUSINESS_CATEGORY_ID
}

export function isOther(values: ContactFormValues): boolean {
  return Number(values.categoryId) === OTHER_CATEGORY_ID
}

export function validateContactForm(values: ContactFormValues, passwordRequired: boolean): ContactFormErrors {
  const errors: ContactFormErrors = {}
  if (!values.name.trim()) errors.name = 'Podaj imię.'
  if (!values.lastName.trim()) errors.lastName = 'Podaj nazwisko.'
  if (!values.email.trim()) errors.email = 'Podaj email.'
  else if (!EMAIL_PATTERN.test(values.email.trim())) errors.email = 'Podaj poprawny adres email.'
  if (!values.phoneNumber.trim()) errors.phoneNumber = 'Podaj numer telefonu.'
  else if (!PHONE_PATTERN.test(values.phoneNumber.trim())) errors.phoneNumber = 'Podaj poprawny numer telefonu.'
  if (!values.dateOfBirth) errors.dateOfBirth = 'Podaj datę urodzenia.'
  else if (values.dateOfBirth > todayIso()) errors.dateOfBirth = 'Data urodzenia nie może być z przyszłości.'
  if (!values.categoryId) errors.categoryId = 'Wybierz kategorię.'
  if (passwordRequired && !values.password) errors.password = 'Podaj hasło.'
  else if (values.password && !PASSWORD_PATTERN.test(values.password)) errors.password = `Hasło musi mieć ${PASSWORD_HINT.charAt(0).toLowerCase()}${PASSWORD_HINT.slice(1)}`
  return errors
}

export function toPayload(values: ContactFormValues): ContactWritePayload {
  const otherCategory = values.otherCategory.trim()
  return {
    name: values.name.trim(),
    lastName: values.lastName.trim(),
    email: values.email.trim(),
    phoneNumber: values.phoneNumber.trim(),
    dateOfBirth: values.dateOfBirth,
    categoryId: Number(values.categoryId),
    businessSubCategoryId:
      isBusiness(values) && values.businessSubCategoryId ? Number(values.businessSubCategoryId) : null,
    otherCategory: isOther(values) && otherCategory ? otherCategory : null,
    password: values.password ? values.password : null,
  }
}

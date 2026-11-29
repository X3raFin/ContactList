export interface ContactListItem {
  id: number
  name: string
  lastName: string
  email: string
  categoryName: string
}

export interface ContactDetails {
  id: number
  name: string
  lastName: string
  email: string
  phoneNumber: string
  dateOfBirth: string
  categoryId: number
  categoryName: string
  businessSubCategoryId: number | null
  businessSubCategoryName: string | null
  otherCategory: string | null
}

export interface ContactWritePayload {
  name: string
  lastName: string
  email: string
  phoneNumber: string
  dateOfBirth: string
  categoryId: number
  businessSubCategoryId: number | null
  otherCategory: string | null
  password: string | null
}

export interface ContactReference {
  id: number
  name: string
  lastName: string
}

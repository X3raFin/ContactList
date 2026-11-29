export const BUSINESS_CATEGORY_ID = 1
export const OTHER_CATEGORY_ID = 3

const CATEGORY_LABELS: Record<string, string> = {
  Business: 'Służbowy',
  Personal: 'Prywatny',
  Other: 'Inny',
}

const SUBCATEGORY_LABELS: Record<string, string> = {
  Boss: 'Szef',
  Client: 'Klient',
  Employee: 'Pracownik',
}

export function categoryLabel(name: string): string {
  return CATEGORY_LABELS[name] ?? name
}

export function subCategoryLabel(name: string): string {
  return SUBCATEGORY_LABELS[name] ?? name
}

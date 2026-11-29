import { Button } from '../ui/Button'
import { PlusIcon } from '../ui/icons'

interface ContactsToolbarProps {
  totalCount: number | null
  canEdit: boolean
  onAdd: () => void
}

function countLabel(count: number): string {
  if (count === 1) {
    return '1 kontakt'
  }
  const lastDigit = count % 10
  const lastTwoDigits = count % 100
  if (lastDigit >= 2 && lastDigit <= 4 && (lastTwoDigits < 12 || lastTwoDigits > 14)) {
    return `${count} kontakty`
  }
  return `${count} kontaktów`
}

export function ContactsToolbar({ totalCount, canEdit, onAdd }: ContactsToolbarProps) {
  return (
    <section className="flex flex-wrap items-end justify-between gap-4 pt-10 pb-5">
      <div className="flex flex-col gap-2">
        <h1 className="font-display text-4xl font-semibold tracking-tight text-text-strong">Kontakty</h1>
        <p className="text-[15px] text-text-muted">
          {totalCount === null ? 'Wczytywanie…' : `${countLabel(totalCount)} · kliknij wiersz, aby zobaczyć szczegóły`}
        </p>
      </div>
      {canEdit && (
        <Button onClick={onAdd} icon={<PlusIcon />}>
          Dodaj kontakt
        </Button>
      )}
    </section>
  )
}

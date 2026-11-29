import { ChevronLeftIcon, ChevronRightIcon } from '../ui/icons'

interface PaginationProps {
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
  disabled?: boolean
  onChange: (page: number) => void
}

function visiblePages(page: number, totalPages: number): (number | 'gap')[] {
  if (totalPages <= 7) {
    return Array.from({ length: totalPages }, (_, index) => index + 1)
  }
  const pages = new Set([1, totalPages, page - 1, page, page + 1])
  const sorted = [...pages].filter((value) => value >= 1 && value <= totalPages).sort((a, b) => a - b)
  return sorted.flatMap((value, index) =>
    index > 0 && value - sorted[index - 1] > 1 ? (['gap', value] as const) : [value],
  )
}

const navButtonClass =
  'inline-flex h-9 cursor-pointer items-center gap-1 rounded-lg border border-slate-400/20 px-3 text-[13px] font-medium text-text transition-colors hover:bg-white/5 disabled:cursor-not-allowed disabled:text-text-faint disabled:hover:bg-transparent focus-visible:outline-2 focus-visible:outline-blue-400'

export function Pagination({ page, pageSize, totalCount, totalPages, disabled, onChange }: PaginationProps) {
  const from = totalCount === 0 ? 0 : (page - 1) * pageSize + 1
  const to = Math.min(page * pageSize, totalCount)

  return (
    <div className="flex flex-wrap items-center justify-between gap-3 border-t border-slate-400/12 px-5 py-3.5">
      <span className="text-[13px] text-text-muted">
        Wyświetlono {from}–{to} z {totalCount}
      </span>
      <nav aria-label="Stronicowanie" className="flex items-center gap-1.5">
        <button
          type="button"
          className={navButtonClass}
          disabled={disabled || page <= 1}
          onClick={() => onChange(page - 1)}
        >
          <ChevronLeftIcon width={14} height={14} />
          Poprzednia
        </button>
        {visiblePages(page, Math.max(totalPages, 1)).map((value, index) =>
          value === 'gap' ? (
            <span key={`gap-${index}`} className="px-1 text-text-faint" aria-hidden="true">
              …
            </span>
          ) : (
            <button
              key={value}
              type="button"
              aria-current={value === page ? 'page' : undefined}
              aria-label={`Strona ${value}`}
              disabled={disabled}
              onClick={() => onChange(value)}
              className={`inline-flex h-9 min-w-9 cursor-pointer items-center justify-center rounded-lg text-[13px] font-semibold transition-colors focus-visible:outline-2 focus-visible:outline-blue-400 ${
                value === page ? 'bg-blue-500/20 text-blue-100' : 'text-text-muted hover:bg-white/5'
              }`}
            >
              {value}
            </button>
          ),
        )}
        <button
          type="button"
          className={navButtonClass}
          disabled={disabled || page >= totalPages}
          onClick={() => onChange(page + 1)}
        >
          Następna
          <ChevronRightIcon width={14} height={14} />
        </button>
      </nav>
    </div>
  )
}

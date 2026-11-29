export const fieldBaseClass =
  'h-11 w-full rounded-[10px] border bg-ink-800/70 px-3 text-sm text-text placeholder:text-text-faint transition-colors focus:outline-2 focus:outline-offset-1 focus:outline-blue-500'

export function fieldClass(hasError: boolean): string {
  return `${fieldBaseClass} ${hasError ? 'border-red-400/70' : 'border-slate-400/25 hover:border-slate-400/40'}`
}

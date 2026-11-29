import { categoryLabel } from '../../constants/categories'

const badgeClasses: Record<string, string> = {
  Business: 'border-blue-400/35 bg-blue-500/15 text-blue-200',
  Personal: 'border-orange-400/35 bg-orange-400/15 text-orange-200',
  Other: 'border-slate-400/30 bg-slate-400/15 text-slate-200',
}

export function CategoryBadge({ name }: { name: string }) {
  const classes = badgeClasses[name] ?? badgeClasses.Other
  return (
    <span className={`inline-flex h-[26px] items-center rounded-full border px-2.5 text-xs font-semibold ${classes}`}>
      {categoryLabel(name)}
    </span>
  )
}

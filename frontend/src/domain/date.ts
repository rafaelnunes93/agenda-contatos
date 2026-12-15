const shortDate = new Intl.DateTimeFormat('pt-BR', {
  day: '2-digit',
  month: 'short',
  year: 'numeric',
})

export function formatDate(isoDate: string): string {
  return shortDate
    .format(new Date(isoDate))
    .replace(/\.| de /g, ' ')
    .replace(/\s+/g, ' ')
    .trim()
}

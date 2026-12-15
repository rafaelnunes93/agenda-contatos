export function initialsOf(name: string): string {
  const words = name.trim().split(/\s+/).filter(Boolean)

  if (words.length === 0) {
    return '?'
  }

  const first = words[0]
  const last = words.length > 1 ? words[words.length - 1] : ''

  return (firstLetter(first) + firstLetter(last)).toLocaleUpperCase('pt-BR')
}

function firstLetter(word: string): string {
  return [...word][0] ?? ''
}

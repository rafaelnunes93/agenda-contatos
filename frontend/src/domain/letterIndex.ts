const OTHER = '#'

export function indexLetterOf(name: string): string {
  const first = [...name.trim().normalize('NFD')][0] ?? ''
  const letter = first.toLocaleUpperCase('pt-BR')

  return /^\p{L}$/u.test(letter) ? letter : OTHER
}

export function leadingLetters(names: string[]): (string | null)[] {
  return names.map((name, position) => {
    const letter = indexLetterOf(name)
    const sameAsPrevious = position > 0 && indexLetterOf(names[position - 1]) === letter

    return sameAsPrevious ? null : letter
  })
}

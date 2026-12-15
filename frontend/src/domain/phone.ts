const COUNTRY_CODE = '55'
const LANDLINE_LENGTH = 10
const MOBILE_LENGTH = 11

const AREA_CODES = new Set([
  '11',
  '12',
  '13',
  '14',
  '15',
  '16',
  '17',
  '18',
  '19',
  '21',
  '22',
  '24',
  '27',
  '28',
  '31',
  '32',
  '33',
  '34',
  '35',
  '37',
  '38',
  '41',
  '42',
  '43',
  '44',
  '45',
  '46',
  '47',
  '48',
  '49',
  '51',
  '53',
  '54',
  '55',
  '61',
  '62',
  '63',
  '64',
  '65',
  '66',
  '67',
  '68',
  '69',
  '71',
  '73',
  '74',
  '75',
  '77',
  '79',
  '81',
  '82',
  '83',
  '84',
  '85',
  '86',
  '87',
  '88',
  '89',
  '91',
  '92',
  '93',
  '94',
  '95',
  '96',
  '97',
  '98',
  '99',
])

export function normalizePhone(value: string): string {
  const digits = value.replace(/\D/g, '')
  const national =
    digits.length > MOBILE_LENGTH && digits.startsWith(COUNTRY_CODE)
      ? digits.slice(COUNTRY_CODE.length)
      : digits

  return national.slice(0, MOBILE_LENGTH)
}

export function formatPhone(value: string): string {
  const digits = normalizePhone(value)

  if (digits.length <= 2) {
    return digits && `(${digits}`
  }

  const areaCode = digits.slice(0, 2)
  const subscriber = digits.slice(2)
  const prefixLength = digits.length === MOBILE_LENGTH ? 5 : 4

  return subscriber.length <= prefixLength
    ? `(${areaCode}) ${subscriber}`
    : `(${areaCode}) ${subscriber.slice(0, prefixLength)}-${subscriber.slice(prefixLength)}`
}

export function isMobile(value: string): boolean {
  return normalizePhone(value).length === MOBILE_LENGTH
}

export function validatePhone(value: string): string | null {
  const digits = normalizePhone(value)

  if (!digits) {
    return 'Informe o telefone.'
  }

  if (digits.length !== LANDLINE_LENGTH && digits.length !== MOBILE_LENGTH) {
    return 'Informe um telefone válido com DDD, fixo ou celular.'
  }

  if (!AREA_CODES.has(digits.slice(0, 2))) {
    return 'O DDD informado não existe.'
  }

  const firstSubscriberDigit = digits[2]
  const hasValidPrefix =
    digits.length === MOBILE_LENGTH
      ? firstSubscriberDigit === '9'
      : firstSubscriberDigit >= '2' && firstSubscriberDigit <= '5'

  return hasValidPrefix ? null : 'Informe um telefone válido com DDD, fixo ou celular.'
}

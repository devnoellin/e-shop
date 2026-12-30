type TranslatorFn = (key: string, params?: Record<string, unknown>) => string

export function resolveCouponTone(isUsed: boolean, isExpired: boolean): 'neutral' | 'danger' | 'success' {
  if (isUsed) {
    return 'neutral'
  }
  if (isExpired) {
    return 'danger'
  }

  return 'success'
}

export function resolveCouponLabel(
  isUsed: boolean,
  isExpired: boolean,
  translate: TranslatorFn,
): string {
  if (isUsed) {
    return translate('member.couponStatusUsed')
  }
  if (isExpired) {
    return translate('member.couponStatusExpired')
  }

  return translate('member.couponStatusAvailable')
}

import { memberApi, type CreateAddressPayload } from '@/api'
import { i18n } from '@/core/i18n'
import { useToast } from '@/core/toast/toastService'
import { notifyMemberError } from '../memberErrorHelper'
import { useMemberSessionStore } from '../session/useMemberSessionStore'
import { useMemberAddressesStore } from './useMemberAddressesStore'

const DEFAULT_POSTAL_CODE = '106'

/** 會員收件地址簿管理 Action 協調器 */
export function useMemberAddressesAction() {
  const memberAddressesStore = useMemberAddressesStore()
  const memberSessionStore = useMemberSessionStore()
  const toast = useToast()

  function hydrateAddressForm(defaultCity: string): void {
    if (!memberAddressesStore.addressForm.city) {
      memberAddressesStore.addressForm.city = defaultCity
    }
    if (!memberSessionStore.currentUser) {
      return
    }
    memberAddressesStore.addressForm.recipientName = memberSessionStore.currentUser.displayName
    memberAddressesStore.addressForm.phone = memberSessionStore.currentUser.phone
  }

  async function loadAddresses(): Promise<void> {
    if (!memberSessionStore.isAuthenticated) {
      return
    }

    try {
      memberAddressesStore.addresses = await memberApi.getAddresses()
    } catch (error) {
      notifyMemberError(toast, error)
    }
  }

  async function addAddress(payload: CreateAddressPayload): Promise<boolean> {
    try {
      await memberApi.addAddress(payload)
      memberAddressesStore.addresses = await memberApi.getAddresses()
      toast.success(i18n.global.t('member.addressAdded'))

      return true
    } catch (error) {
      notifyMemberError(toast, error)

      return false
    }
  }

  async function submitAddressForm(): Promise<void> {
    const form = memberAddressesStore.addressForm
    const isOk = await addAddress({
      recipientName: form.recipientName,
      phone: form.phone,
      city: form.city,
      postalCode: form.postalCode,
      addressLine: form.addressLine,
      isDefault: memberAddressesStore.addresses.length === 0,
    })

    if (isOk) {
      memberAddressesStore.addressForm.addressLine = ''
    }
  }

  async function deleteAddress(addressId: string): Promise<void> {
    try {
      await memberApi.deleteAddress(addressId)
      memberAddressesStore.addresses = await memberApi.getAddresses()
      toast.info(i18n.global.t('member.addressDeleted'))
    } catch (error) {
      notifyMemberError(toast, error)
    }
  }

  function resetAddresses(): void {
    memberAddressesStore.addresses = []
    memberAddressesStore.addressForm.recipientName = ''
    memberAddressesStore.addressForm.phone = ''
    memberAddressesStore.addressForm.city = ''
    memberAddressesStore.addressForm.postalCode = DEFAULT_POSTAL_CODE
    memberAddressesStore.addressForm.addressLine = ''
  }

  return {
    hydrateAddressForm,
    loadAddresses,
    addAddress,
    submitAddressForm,
    deleteAddress,
    resetAddresses,
  }
}

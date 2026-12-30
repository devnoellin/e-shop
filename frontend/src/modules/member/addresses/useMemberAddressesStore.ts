import { reactive, ref } from 'vue'
import { defineStore } from 'pinia'
import type { MemberAddressFormState, ShippingAddressDto } from '../member.types'

const DEFAULT_POSTAL_CODE = '106'

/**
 * 會員收件地址簿與新增地址表單純狀態 Store（零函式、零副作用）。
 */
export const useMemberAddressesStore = defineStore('member-addresses', () => {
  const addresses = ref<ShippingAddressDto[]>([])
  const addressForm = reactive<MemberAddressFormState>({
    recipientName: '',
    phone: '',
    city: '',
    postalCode: DEFAULT_POSTAL_CODE,
    addressLine: '',
  })

  return {
    addresses,
    addressForm,
  }
})

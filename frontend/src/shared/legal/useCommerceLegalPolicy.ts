import { useMemo } from 'react'
import { businessInfo } from '@/shared/config/legal'
import {
  businessActivitySummaryOnline,
  resolveTransactionPolicy,
} from '@/shared/config/legal/transactionPolicyCommerce'
import { useRetailCommerce } from '@/shared/commerce/RetailCommerceProvider'

/** Chính sách giao dịch + mô tả HKD theo trạng thái TMĐT (khi đang tải → coi như showcase). */
export function useCommerceLegalPolicy() {
  const { retailOrderingOnline, loading } = useRetailCommerce()
  const effectiveRetail = !loading && retailOrderingOnline

  return useMemo(
    () => ({
      loading,
      retailOrderingOnline: effectiveRetail,
      policy: resolveTransactionPolicy(effectiveRetail),
      businessActivitySummary: effectiveRetail ? businessActivitySummaryOnline : businessInfo.businessActivitySummary,
    }),
    [effectiveRetail, loading],
  )
}
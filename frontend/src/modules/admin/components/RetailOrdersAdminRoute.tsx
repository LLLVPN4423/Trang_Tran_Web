import { Navigate } from 'react-router-dom'
import { useAuth } from '@/shared/auth/AuthProvider'
import { useRetailCommerce } from '@/shared/commerce/RetailCommerceProvider'
import { LoadingState } from '@/shared/components/LoadingState'

export function RetailOrdersAdminRoute({ children }: { children: React.ReactNode }) {
  const { isLoading, isAdmin, adminRole } = useAuth()
  const { retailOrderingOnline, loading: commerceLoading } = useRetailCommerce()

  if (isLoading || commerceLoading) return <LoadingState label="Đang tải..." />
  if (!isAdmin) return <Navigate to="/login" replace />

  if (adminRole === 'salon' && !retailOrderingOnline) {
    return <Navigate to="/admin" replace state={{ adminForbidden: true }} />
  }

  return children
}
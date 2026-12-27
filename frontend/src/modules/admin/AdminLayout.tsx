import { Link, Navigate, Outlet, useLocation } from 'react-router-dom'
import { useCallback, useEffect, useRef, useState } from 'react'
import { useAuth } from '@/shared/auth/AuthProvider'
import { PageLayout } from '@/shared/components/PageLayout'
import { LoadingState } from '@/shared/components/LoadingState'
import { ApiErrorState } from '@/shared/components/ApiErrorState'
import {
  fetchCustomerCount,
  fetchAppointments,
  fetchOrders,
  fetchServiceInvoices,
} from '@/shared/api/endpoints'
import {
  computeRevenueBreakdown,
  finalizeBreakdown,
} from '@/modules/admin/lib/salonRevenue'
import { formatVnd } from '@/shared/api/types'
import { AdminNotificationBell } from './components/AdminNotificationBell'
import { AdminLiveBadge } from './components/AdminLiveBadge'
import { adminChangeFeed, useAdminChanges } from './hooks/useAdminLiveRefresh'
import { useRetailCommerce } from '@/shared/commerce/RetailCommerceProvider'

const TITLES: Record<string, string> = {
  '/admin': 'Tổng quan',
  '/admin/orders': 'Đơn hàng',
  '/admin/service-invoices': 'Hóa đơn dịch vụ',
  '/admin/revenue': 'Doanh thu',
  '/admin/appointments': 'Lịch hẹn',
  '/admin/services': 'Dịch vụ',
  '/admin/products': 'Sản phẩm',
  '/admin/site-content': 'Nội dung & liên hệ',
  '/admin/promotions': 'Khuyến mãi',
  '/admin/customers': 'Khách hàng',
  '/admin/privacy-requests': 'Yêu cầu quyền riêng tư',
  '/admin/tools': 'Công cụ kỹ thuật',
}

export function AdminLayout() {
  const { isConfigured, isLoading, isAdmin, adminRole, user } = useAuth()
  const location = useLocation()

  if (!isConfigured) {
    return (
      <PageLayout variant="admin">
        <div className="mx-auto max-w-lg px-6 py-24 text-center">
          <h1 className="font-serif text-3xl text-ink-secondary">Firebase chưa cấu hình</h1>
          <Link to="/" className="mt-8 inline-block text-sm text-gold-700 hover:underline">← Trang chủ</Link>
        </div>
      </PageLayout>
    )
  }

  if (isLoading) {
    return (
      <PageLayout variant="admin">
        <LoadingState label="Đang kiểm tra quyền..." />
      </PageLayout>
    )
  }

  if (!user) return <Navigate to="/login" replace />
  if (!isAdmin) {
    return (
      <PageLayout>
        <div className="mx-auto max-w-lg px-6 py-24 text-center">
          <h1 className="font-serif text-3xl text-ink-secondary">Không có quyền Admin</h1>
          <p className="mt-4 text-sm text-ink-subtle">
            Tài khoản chưa được cấp quyền (hoặc thiếu claim Firebase). Platform: UID trong{' '}
            <code className="text-ink-muted">FIREBASE_ADMIN_UIDS</code> rồi chạy{' '}
            <code className="text-ink-muted">node scripts/set-admin.js UID platform</code> — đăng xuất/đăng
            nhập lại. Xem <code className="text-ink-muted">docs/ADMIN_RBAC.md</code>.
          </p>
          <Link to="/" className="mt-8 inline-block text-sm text-gold-700 hover:underline">← Trang chủ</Link>
        </div>
      </PageLayout>
    )
  }

  return (
    <PageLayout variant="admin">
      <div className="px-4 py-8 sm:px-6 sm:py-12">
        <div className="mb-8 flex flex-wrap items-start justify-between gap-4 border-b border-edge pb-6">
          <div>
            <p className="text-xs uppercase tracking-[0.35em] text-gold-700">Admin Portal</p>
            <h1 className="mt-2 font-serif text-2xl text-ink sm:text-3xl">
              {TITLES[location.pathname] ?? 'Quản lý Salon'}
            </h1>
            <p className="mt-1 text-sm text-ink-subtle">
              {user.email}
              {adminRole && (
                <span className="ml-2 text-xs uppercase tracking-wider text-gold-700">
                  · {adminRole === 'platform' ? 'Platform Admin' : 'Salon Admin'}
                </span>
              )}
            </p>
          </div>
          <AdminNotificationBell />
        </div>

        <Outlet />
      </div>
    </PageLayout>
  )
}

export function AdminOverview() {
  const location = useLocation()
  const { adminRole } = useAuth()
  const { retailOrderingOnline } = useRetailCommerce()
  const forbidden = (location.state as { adminForbidden?: boolean } | null)?.adminForbidden
  const showSalonRetail = retailOrderingOnline || adminRole === 'platform'

  const [stats, setStats] = useState({
    pendingRetail: 0,
    pendingServiceInvoices: 0,
    pendingAppointments: 0,
    customers: 0,
    revenueTodayTotal: 0,
    revenueTodayService: 0,
    revenueTodayRetail: 0,
  })
  const [loading, setLoading] = useState(true)
  const [refreshing, setRefreshing] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [lastUpdated, setLastUpdated] = useState<Date | null>(null)
  const hasLoadedRef = useRef(false)
  const requestRef = useRef(0)

  const loadStats = useCallback(async (showSpinner = true) => {
    const request = ++requestRef.current
    const isFirst = !hasLoadedRef.current
    if (isFirst && showSpinner) setLoading(true)
    else if (showSpinner) setRefreshing(true)

    if (isFirst || showSpinner) setError(null)

    const includeRetail = retailOrderingOnline || adminRole === 'platform'

    try {
      const [retailOrders, serviceInvoices, appointments, customers] = await Promise.all([
        includeRetail ? fetchOrders({ kind: 'Retail', live: !showSpinner }) : Promise.resolve([]),
        fetchServiceInvoices({ live: !showSpinner }),
        fetchAppointments(undefined, { live: !showSpinner }),
        fetchCustomerCount(),
      ])
      if (request !== requestRef.current) return
      const rev = finalizeBreakdown(
        computeRevenueBreakdown(retailOrders ?? [], serviceInvoices ?? []),
      )
      const revenueTodayTotal = includeRetail ? rev.totalPaidToday : rev.servicePaidToday
      setStats({
        pendingRetail: rev.pendingRetail,
        pendingServiceInvoices: rev.pendingService,
        pendingAppointments: (appointments ?? []).filter((a) => a.status === 'Pending').length,
        customers,
        revenueTodayTotal,
        revenueTodayService: rev.servicePaidToday,
        revenueTodayRetail: rev.retailPaidToday,
      })
      hasLoadedRef.current = true
      setLastUpdated(new Date())
    } catch (err) {
      if (request !== requestRef.current) return
      adminChangeFeed.markStale()
      const message = err instanceof Error ? err.message : 'Không tải được dữ liệu admin'
      if (!hasLoadedRef.current || showSpinner) setError(message)
    } finally {
      if (request === requestRef.current) {
        setLoading(false)
        setRefreshing(false)
      }
    }
  }, [adminRole, retailOrderingOnline])

  useEffect(() => {
    let cancelled = false
    void adminChangeFeed.ready().then(() => {
      if (!cancelled) void loadStats(true)
    })
    return () => {
      cancelled = true
    }
  }, [loadStats])

  useAdminChanges(() => loadStats(false))

  if (error && !hasLoadedRef.current) {
    return <ApiErrorState message={error} onRetry={() => loadStats(true)} />
  }

  return (
    <div className="space-y-8">
      {forbidden && (
        <p className="rounded-sm border border-edge bg-elevated/40 px-4 py-3 text-sm text-ink-muted">
          Đơn sản phẩm chỉ hiển thị khi Platform Admin bật bán TMĐT online. Salon Admin vẫn quản lý lịch hẹn,
          hóa đơn dịch vụ và sản phẩm giới thiệu (ảnh/mô tả).
        </p>
      )}
      <AdminLiveBadge
        lastUpdated={lastUpdated}
        refreshing={refreshing}
        onRefresh={() => loadStats(true)}
      />

      <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-6">
        <StatCard
          label="Hóa đơn DV chờ TT"
          value={loading ? '…' : String(stats.pendingServiceInvoices)}
          href="/admin/service-invoices"
        />
        {showSalonRetail && (
          <StatCard label="Đơn SP chờ TT" value={loading ? '…' : String(stats.pendingRetail)} href="/admin/orders" />
        )}
        <StatCard label="Lịch chờ duyệt" value={loading ? '…' : String(stats.pendingAppointments)} href="/admin/appointments" />
        <StatCard label="Thu dịch vụ hôm nay" value={loading ? '…' : formatVnd(stats.revenueTodayService)} href="/admin/service-invoices" />
        {showSalonRetail && (
          <StatCard label="Thu bán SP hôm nay" value={loading ? '…' : formatVnd(stats.revenueTodayRetail)} href="/admin/orders" />
        )}
        <StatCard
          label={showSalonRetail ? 'Tổng thu hôm nay' : 'Thu dịch vụ hôm nay (tổng)'}
          value={loading ? '…' : formatVnd(stats.revenueTodayTotal)}
          href="/admin/revenue"
        />
      </div>

      <p className="text-sm text-ink-subtle">
        <Link to="/admin/revenue" className="text-gold-500 underline">
          Báo cáo doanh thu chi tiết
        </Link>{' '}
        — lọc theo ngày, so sánh kỳ trước
        {adminRole === 'platform' ? ', xuất CSV' : ' (xem trên màn hình; CSV do quản trị web)'}.
      </p>

      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
        {[
          ...(showSalonRetail
            ? [
                {
                  to: '/admin/orders',
                  label: 'Theo dõi đơn hàng',
                  desc: 'Xem chi tiết, xác nhận thanh toán CK',
                },
              ]
            : []),
          { to: '/admin/service-invoices', label: 'Hóa đơn dịch vụ', desc: 'Tạo bill sau khi làm tóc — CK hoặc tiền mặt' },
          { to: '/admin/appointments', label: 'Lịch hẹn', desc: 'Duyệt yêu cầu đặt lịch từ website' },
          ...(adminRole === 'platform'
            ? [
                { to: '/admin/services', label: 'Quản lý dịch vụ', desc: 'Thêm/sửa bảng giá, bật/tắt dịch vụ' },
                { to: '/admin/site-content', label: 'Nội dung & liên hệ', desc: 'SĐT, địa chỉ, Facebook, Portfolio — tab đầu tiên trên điện thoại' },
                { to: '/admin/promotions', label: 'Khuyến mãi', desc: 'Tạo/sửa mã giảm giá' },
              ]
            : []),
          {
            to: '/admin/products',
            label: retailOrderingOnline ? 'Sản phẩm retail' : 'Sản phẩm salon',
            desc: retailOrderingOnline
              ? 'Moroccanoil — giá, tồn kho, ảnh'
              : 'Ảnh & mô tả giới thiệu — không giá khi TMĐT tắt',
          },
          { to: '/admin/customers', label: 'Khách hàng', desc: 'Điểm tích lũy, điều chỉnh thủ công' },
          {
            to: '/admin/privacy-requests',
            label: 'Yêu cầu quyền riêng tư',
            desc: 'Tiếp nhận DSR: truy cập, sửa, xóa, hạn chế — không tự xóa dữ liệu',
          },
        ].map((card) => (
          <Link
            key={card.to}
            to={card.to}
            className="border border-edge p-6 transition hover:border-edge-strong hover:bg-elevated/30"
          >
            <h2 className="font-serif text-xl text-ink-secondary">{card.label}</h2>
            <p className="mt-2 text-sm text-ink-subtle">{card.desc}</p>
          </Link>
        ))}
      </div>
    </div>
  )
}

function StatCard({ label, value, href }: { label: string; value: string; href?: string }) {
  const content = (
    <div className="border border-edge p-5 transition hover:border-edge-strong">
      <p className="text-xs uppercase tracking-widest text-ink-subtle">{label}</p>
      <p className="mt-2 font-serif text-2xl text-ink">{value}</p>
    </div>
  )
  return href ? <Link to={href}>{content}</Link> : content
}

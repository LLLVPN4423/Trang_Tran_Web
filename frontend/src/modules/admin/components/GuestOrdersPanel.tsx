import { useEffect, useState } from 'react'
import { fetchGuestOrders, linkGuestOrders, type GuestOrder } from '@/shared/api/endpoints'
import type { CustomerResponse } from '@/shared/api/types'
import { formatVnd } from '@/shared/api/types'

const STATUS_LABELS: Record<string, string> = { Pending: 'Chờ thanh toán', Paid: 'Đã thanh toán', Cancelled: 'Đã hủy' }

interface Props {
  customer: CustomerResponse
  onClose: () => void
  onLinked: (count: number, points: number) => void
}

/** Staff confirm that orders placed without an account really belong to this customer. */
export function GuestOrdersPanel({ customer, onClose, onLinked }: Props) {
  const [orders, setOrders] = useState<GuestOrder[] | null>(null)
  const [selected, setSelected] = useState<Set<string>>(new Set())
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    let active = true
    fetchGuestOrders(customer.id)
      .then((list) => active && setOrders(list))
      .catch((err) => active && setError(err instanceof Error ? err.message : 'Không tải được đơn cũ'))
    return () => {
      active = false
    }
  }, [customer.id])

  const toggle = (id: string) =>
    setSelected((prev) => {
      const next = new Set(prev)
      if (!next.delete(id)) next.add(id)
      return next
    })

  const handleLink = async () => {
    setSaving(true)
    setError(null)
    try {
      const result = await linkGuestOrders(customer.id, [...selected])
      onLinked(result.linked, result.loyaltyPoints)
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Không nối được đơn')
      setSaving(false)
    }
  }

  return (
    <section className="glass-card space-y-3 p-4 text-sm">
      <h3 className="font-serif text-xl text-ink-secondary">
        Nối đơn cũ cho {customer.name} · {customer.phone}
      </h3>
      <p className="text-xs text-ink-subtle">
        Gọi lại số {customer.phone} để chắc chắn đúng là khách này. Sau khi nối, họ xem được các đơn và nhận điểm của
        đơn đã thanh toán.
      </p>

      {!orders && !error && <p className="text-xs text-ink-subtle">Đang tìm đơn cùng số điện thoại…</p>}
      {orders?.length === 0 && <p className="text-ink-muted">Không có đơn nào đang chờ nối với số này.</p>}
      {orders && orders.length > 0 && (
        <ul className="space-y-2">
          {orders.map((order) => (
            <li key={order.id}>
              <label className="flex items-start gap-3 text-ink-muted">
                <input
                  type="checkbox"
                  className="mt-1"
                  checked={selected.has(order.id)}
                  onChange={() => toggle(order.id)}
                />
                <span>
                  {order.kind === 'ServiceInvoice' ? 'Hóa đơn' : 'Đơn hàng'} {order.paymentCode} · {order.customerName} ·{' '}
                  {formatVnd(order.totalAmount)} · {STATUS_LABELS[order.status] ?? order.status} ·{' '}
                  {new Date(order.createdAt).toLocaleDateString('vi-VN')}
                </span>
              </label>
            </li>
          ))}
        </ul>
      )}

      {error && <p className="text-sm text-danger/90">{error}</p>}

      <div className="flex flex-wrap gap-2">
        {orders && orders.length > 0 && (
          <button
            type="button"
            disabled={saving || selected.size === 0}
            onClick={() => void handleLink()}
            className="btn-gold px-4 py-2 text-[10px]"
          >
            {saving ? 'Đang nối…' : `Nối ${selected.size} đơn`}
          </button>
        )}
        <button type="button" onClick={onClose} className="btn-editorial px-4 py-2 text-[10px]">
          Đóng
        </button>
      </div>
    </section>
  )
}

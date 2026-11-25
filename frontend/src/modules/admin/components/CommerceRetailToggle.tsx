import { useState } from 'react'
import { useRetailCommerce } from '@/shared/commerce/RetailCommerceProvider'
import { useCartStore } from '@/shared/store/cartStore'
import { AdminButton } from './AdminFormUi'

export function CommerceRetailToggle() {
  const { retailOrderingOnline, setRetailOrderingOnline } = useRetailCommerce()
  const clearCart = useCartStore((s) => s.clearCart)
  const [busy, setBusy] = useState(false)
  const [message, setMessage] = useState<string | null>(null)

  const toggle = async () => {
    setBusy(true)
    setMessage(null)
    try {
      const next = !retailOrderingOnline
      if (!next) clearCart()
      await setRetailOrderingOnline(next)
      setMessage(
        next
          ? 'Đã bật TMĐT: kiểm tra giá/tồn SP và trang pháp lý; Salon Admin thấy đơn SP.'
          : 'Đã tắt TMĐT: giỏ khách đã xóa; Salon chỉ giới thiệu SP (Zalo).',
      )
    } catch (err) {
      setMessage(err instanceof Error ? err.message : 'Không cập nhật được')
    } finally {
      setBusy(false)
    }
  }

  return (
    <div className="rounded-sm border border-edge bg-elevated/30 p-4">
      <h3 className="text-sm font-medium text-ink-secondary">Bán sản phẩm online (TMĐT)</h3>
      <p className="mt-2 text-xs leading-relaxed text-ink-subtle">
        <strong className="text-ink-muted">{retailOrderingOnline ? 'Đang bật' : 'Đang tắt'}</strong>
        {' — '}
        {retailOrderingOnline
          ? 'Giỏ hàng, checkout, đơn shop và giá/tồn (Salon Admin) hoạt động như trước.'
          : 'Chỉ giới thiệu sản phẩm; Salon Admin thêm ảnh/mô tả, không giá; không menu đơn SP.'}
      </p>
      <div className="mt-4">
      <AdminButton variant="primary" disabled={busy} onClick={() => void toggle()}>
        {busy ? 'Đang lưu…' : retailOrderingOnline ? 'Tắt bán online' : 'Bật bán online'}
      </AdminButton>
      </div>
      {message && <p className="mt-3 text-xs text-ink-muted">{message}</p>}
    </div>
  )
}
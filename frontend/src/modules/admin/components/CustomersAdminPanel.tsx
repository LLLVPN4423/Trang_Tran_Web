import { useCallback, useEffect, useState, type FormEvent } from 'react'
import {
  adjustLoyalty,
  createCustomerByAdmin,
  deleteCustomerByAdmin,
  fetchAllCustomers,
  updateCustomerByAdmin,
  type AdminCustomerRequest,
} from '@/shared/api/endpoints'
import type { CustomerResponse } from '@/shared/api/types'
import { formatVnd } from '@/shared/api/types'
import { useAuth } from '@/shared/auth/AuthProvider'
import { ApiErrorState } from '@/shared/components/ApiErrorState'
import { GuestOrdersPanel } from './GuestOrdersPanel'
import { LoadingState } from '@/shared/components/LoadingState'

const EMPTY_FORM: AdminCustomerRequest = { name: '', phone: '', email: '' }

export function CustomersAdminPanel() {
  const { adminRole } = useAuth()
  const canDelete = adminRole === 'platform'
  const [customers, setCustomers] = useState<CustomerResponse[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [editingId, setEditingId] = useState<string | 'new' | null>(null)
  const [form, setForm] = useState<AdminCustomerRequest>(EMPTY_FORM)
  const [saving, setSaving] = useState(false)
  const [linking, setLinking] = useState<CustomerResponse | null>(null)
  const [notice, setNotice] = useState<string | null>(null)
  const [actionError, setActionError] = useState<string | null>(null)

  const load = useCallback(async () => {
    setLoading(true)
    setError(null)
    try {
      setCustomers(await fetchAllCustomers({ sync: true }))
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Lỗi tải khách hàng')
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    load()
  }, [load])

  const openCreate = () => {
    setEditingId('new')
    setForm(EMPTY_FORM)
    setActionError(null)
    setNotice(null)
  }

  const openEdit = (customer: CustomerResponse) => {
    setEditingId(customer.id)
    setForm({ name: customer.name, phone: customer.phone ?? '', email: customer.email ?? '' })
    setActionError(null)
    setNotice(null)
  }

  const closeForm = () => {
    setEditingId(null)
    setForm(EMPTY_FORM)
  }

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    if (!editingId) return
    setSaving(true)
    setActionError(null)
    try {
      if (editingId === 'new') {
        await createCustomerByAdmin(form)
        setNotice(`Đã thêm ${form.email} vào Firebase và danh sách khách.`)
      } else {
        await updateCustomerByAdmin(editingId, form)
        setNotice(`Đã cập nhật ${form.name} trên web và Firebase.`)
      }
      closeForm()
      await load()
    } catch (err) {
      setActionError(err instanceof Error ? err.message : 'Lưu khách hàng thất bại')
    } finally {
      setSaving(false)
    }
  }

  const handleDelete = async (customer: CustomerResponse) => {
    const label = customer.email ?? customer.name
    if (!confirm(`Xóa khách ${label}?\nTài khoản đăng nhập Firebase và hồ sơ (điểm tích lũy) sẽ bị xóa. Đơn hàng cũ vẫn giữ để đối soát.`)) return
    setActionError(null)
    try {
      await deleteCustomerByAdmin(customer.id)
      setNotice(`Đã xóa ${label} khỏi web và Firebase.`)
      await load()
    } catch (err) {
      setActionError(err instanceof Error ? err.message : 'Xóa khách hàng thất bại')
    }
  }

  const handleAdjust = async (customer: CustomerResponse) => {
    const raw = prompt(`Cộng/trừ điểm cho ${customer.name} (vd: 100 hoặc -50):`)
    if (!raw) return
    const points = Number(raw)
    if (Number.isNaN(points)) return
    try {
      await adjustLoyalty(customer.id, points, `Admin điều chỉnh ${points} điểm`)
      load()
    } catch (err) {
      alert(err instanceof Error ? err.message : 'Không thể điều chỉnh điểm')
    }
  }

  if (loading) return <LoadingState label="Đang đồng bộ khách hàng với Firebase..." />
  if (error) return <ApiErrorState message={error} onRetry={load} />

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h2 className="font-serif text-2xl text-ink-secondary">Khách hàng ({customers.length})</h2>
        <div className="flex gap-2">
          <button type="button" onClick={() => void load()} className="btn-editorial px-4 py-2 text-[10px]">
            Đồng bộ lại
          </button>
          <button type="button" onClick={openCreate} className="btn-gold px-4 py-2 text-[10px]">
            Thêm khách
          </button>
        </div>
      </div>
      <p className="text-xs text-ink-subtle">
        Danh sách tự đồng bộ với Firebase Authentication mỗi lần tải: tài khoản thêm trên Firebase sẽ hiện ở đây,
        tài khoản đã xóa trên Firebase sẽ tự biến mất.
      </p>

      {notice && <p className="text-sm text-gold-500">{notice}</p>}
      {actionError && <p className="text-sm text-danger/90">{actionError}</p>}

      {editingId && (
        <form onSubmit={(e) => void handleSubmit(e)} className="glass-card grid gap-3 p-4 sm:grid-cols-3">
          <input
            required
            value={form.name}
            onChange={(e) => setForm({ ...form, name: e.target.value })}
            placeholder="Họ tên"
            className="field-input"
          />
          <input
            value={form.phone}
            onChange={(e) => setForm({ ...form, phone: e.target.value })}
            placeholder="Số điện thoại"
            className="field-input"
          />
          <input
            required
            type="email"
            value={form.email}
            onChange={(e) => setForm({ ...form, email: e.target.value })}
            placeholder="Email (Gmail) đăng nhập"
            className="field-input"
          />
          <div className="flex gap-2 sm:col-span-3">
            <button type="submit" disabled={saving} className="btn-gold px-4 py-2 text-[10px]">
              {saving ? 'Đang lưu…' : editingId === 'new' ? 'Thêm vào Firebase' : 'Lưu thay đổi'}
            </button>
            <button type="button" onClick={closeForm} className="btn-editorial px-4 py-2 text-[10px]">
              Hủy
            </button>
          </div>
          {editingId === 'new' && (
            <p className="text-xs text-ink-subtle sm:col-span-3">
              Khách đăng nhập bằng Google với email này, hoặc dùng "Quên mật khẩu" để tự đặt mật khẩu.
            </p>
          )}
        </form>
      )}

      {linking && (
        <GuestOrdersPanel
          key={linking.id}
          customer={linking}
          onClose={() => setLinking(null)}
          onLinked={(count, points) => {
            setNotice(`Đã nối ${count} đơn cho ${linking.name}. Điểm hiện tại: ${points}.`)
            setLinking(null)
            void load()
          }}
        />
      )}

      <div className="overflow-x-auto">
        <table className="w-full min-w-[820px] text-left text-sm">
          <thead>
            <tr className="border-b border-edge text-xs uppercase tracking-widest text-ink-subtle">
              <th className="py-3 pr-4">Tên</th>
              <th className="py-3 pr-4">SĐT</th>
              <th className="py-3 pr-4">Email</th>
              <th className="py-3 pr-4">Điểm</th>
              <th className="py-3 pr-4">Chi tiêu</th>
              <th className="py-3">Thao tác</th>
            </tr>
          </thead>
          <tbody>
            {customers.map((c) => (
              <tr key={c.id} className="border-b border-edge text-ink-muted">
                <td className="py-3 pr-4 text-ink-secondary">{c.name}</td>
                <td className="py-3 pr-4">{c.phone || '—'}</td>
                <td className="py-3 pr-4">{c.email ?? '—'}</td>
                <td className="py-3 pr-4 text-gold-700">{c.loyaltyPoints}</td>
                <td className="py-3 pr-4">{formatVnd(c.totalSpent)}</td>
                <td className="py-3">
                  <div className="flex flex-wrap gap-3 text-xs">
                    <button type="button" onClick={() => openEdit(c)} className="hover:text-gold-300">
                      Sửa
                    </button>
                    <button type="button" onClick={() => handleAdjust(c)} className="hover:text-gold-300">
                      Điều chỉnh điểm
                    </button>
                    {c.phone && (
                      <button
                        type="button"
                        onClick={() => {
                          setNotice(null)
                          setLinking(c)
                          window.scrollTo({ top: 0, behavior: 'smooth' })
                        }}
                        className="hover:text-gold-300"
                      >
                        Nối đơn cũ
                      </button>
                    )}
                    {canDelete && (
                      <button type="button" onClick={() => void handleDelete(c)} className="hover:text-danger">
                        Xóa
                      </button>
                    )}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}

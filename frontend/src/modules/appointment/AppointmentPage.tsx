import { useState } from 'react'
import { Link } from 'react-router-dom'
import { ModuleErrorBoundary } from '@/shared/components/ModuleErrorBoundary'
import { PageLayout } from '@/shared/components/PageLayout'
import { AppointmentForm } from './components/AppointmentForm'
import { ServiceCartSummary } from './components/ServiceCartSummary'
import { useServiceCartStore } from '@/shared/store/serviceCartStore'

export function AppointmentPage() {
  return (
    <ModuleErrorBoundary moduleName="Appointment">
      <AppointmentContent />
    </ModuleErrorBoundary>
  )
}

function AppointmentContent() {
  const itemCount = useServiceCartStore((s) => s.items.length)
  // Lives here, not in the form: sending empties the cart, which unmounts the form.
  const [sent, setSent] = useState(false)

  return (
    <PageLayout>
      <div className="mx-auto max-w-3xl px-6 py-16">
        <p className="text-xs uppercase tracking-[0.35em] text-gold-700">Dịch vụ salon</p>
        <h1 className="mt-3 font-serif text-4xl text-ink">Đặt lịch dịch vụ</h1>
        <p className="mt-2 text-sm text-ink-subtle">
          Chọn dịch vụ từ{' '}
          <Link to="/catalog" className="text-gold-700 hover:text-gold-300">
            bảng giá
          </Link>
          , xem lại và gửi lịch một lần. Thanh toán khi làm dịch vụ tại tiệm.
        </p>

        <div className="mt-10 space-y-12">
          {sent ? (
            <AppointmentSent />
          ) : (
            <>
              <ServiceCartSummary />
              {itemCount > 0 && <AppointmentForm onSent={() => setSent(true)} />}
            </>
          )}
        </div>
      </div>
    </PageLayout>
  )
}

function AppointmentSent() {
  return (
    <div
      role="status"
      ref={(el) => el?.scrollIntoView({ block: 'center' })}
      className="rounded-sm border border-success/30 bg-success/10 px-6 py-8"
    >
      <p className="font-serif text-2xl text-success">Đã gửi yêu cầu đặt lịch</p>
      <p className="mt-3 text-sm leading-relaxed text-success/90">
        Salon sẽ liên hệ xác nhận lịch trong vòng 24 giờ. Cảm ơn bạn!
      </p>
      <div className="mt-6 flex flex-wrap gap-3">
        <Link to="/catalog" className="btn-editorial px-5 py-2.5">
          Xem thêm dịch vụ
        </Link>
        <Link to="/" className="text-sm text-ink-subtle hover:text-gold-300">
          Về trang chủ
        </Link>
      </div>
    </div>
  )
}

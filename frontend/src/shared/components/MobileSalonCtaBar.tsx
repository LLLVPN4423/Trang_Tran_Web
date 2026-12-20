import { Link, useLocation } from 'react-router-dom'
import { SALON_PUBLIC } from '@/shared/lib/salonPublicInfo'

/** Thanh CTA gọi / Zalo / đặt lịch — mobile, ẩn trên admin. */
export function MobileSalonCtaBar() {
  const { pathname } = useLocation()
  if (pathname.startsWith('/admin')) return null

  return (
    <div
      className="glass-nav fixed bottom-0 left-0 right-0 z-40 border-b-0 border-t px-2 py-2 lg:hidden"
      style={{ paddingBottom: 'max(0.5rem, env(safe-area-inset-bottom))' }}
    >
      <div className="mx-auto flex max-w-lg gap-2">
        <a
          href={`tel:${SALON_PUBLIC.phoneRaw}`}
          className="glass-btn-secondary flex-1 py-2.5 text-center text-[10px] font-medium uppercase tracking-widest text-gold-300"
        >
          Gọi
        </a>
        <a
          href={SALON_PUBLIC.zalo}
          target="_blank"
          rel="noopener noreferrer"
          className="glass-btn-secondary flex-1 py-2.5 text-center text-[10px] font-medium uppercase tracking-widest text-ink-secondary"
        >
          Zalo
        </a>
        <Link
          to="/appointment"
          className="btn-gold flex-[1.2] py-2.5 text-center text-[10px]"
        >
          Đặt lịch
        </Link>
      </div>
    </div>
  )
}

import { useState, type ReactNode } from 'react'
import { SiteHeader } from './SiteHeader'
import { AppSidebar } from './AppSidebar'
import { SiteGlassBackdrop } from './SiteGlassBackdrop'

interface Props {
  children: ReactNode
  variant?: 'customer' | 'admin'
  showSidebar?: boolean
}

export function AppShell({ children, variant = 'customer', showSidebar = true }: Props) {
  const [mobileOpen, setMobileOpen] = useState(false)

  if (!showSidebar) {
    return (
      <div className="site-shell relative min-h-screen text-ink-secondary">
        <SiteGlassBackdrop />
        <div className="relative z-10">
          <SiteHeader onMenuClick={() => setMobileOpen(true)} showMenuButton={false} />
          <main className="pb-20 lg:pb-0">{children}</main>
        </div>
      </div>
    )
  }

  return (
    <div className="site-shell relative min-h-screen text-ink-secondary">
      <SiteGlassBackdrop />
      <div className="relative z-10">
        <SiteHeader onMenuClick={() => setMobileOpen(true)} />

        <div className="shell-columns mx-auto flex max-w-7xl px-0 lg:px-4">
          <div className="hidden w-64 shrink-0 py-4 lg:block">
            <div className="sticky top-[calc(var(--header-height)+1rem)] h-[calc(100dvh-var(--header-height)-2rem)] overflow-y-auto">
              <AppSidebar variant={variant} />
            </div>
          </div>

          <main className="min-w-0 flex-1 overflow-x-hidden pb-20 lg:pb-4">{children}</main>
        </div>

        {mobileOpen && (
          <div className="fixed inset-0 z-[60] lg:hidden">
            <button
              type="button"
              aria-label="Đóng menu"
              className="absolute inset-0 bg-canvas/70 backdrop-blur-sm"
              onClick={() => setMobileOpen(false)}
            />
            <div className="absolute bottom-3 left-3 top-3 w-[min(calc(100%-1.5rem),288px)]">
              <AppSidebar variant={variant} onNavigate={() => setMobileOpen(false)} />
            </div>
          </div>
        )}
      </div>
    </div>
  )
}

/**
 * Fixed ambient backdrop behind the entire app so 24px backdrop-filter
 * glass panels refract subtle warm champagne & bronze light instead of flat black.
 */
export function SiteGlassBackdrop() {
  return (
    <div
      aria-hidden="true"
      className="pointer-events-none fixed inset-0 z-0 overflow-hidden"
    >
      <div className="site-glass-atmosphere absolute inset-0" />
      <div className="site-glass-veil absolute inset-0" />
    </div>
  )
}

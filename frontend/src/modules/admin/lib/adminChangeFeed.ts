/** How often we ask the API whether anything changed (a handful of document reads). */
export const ADMIN_CHECK_MS = 15_000
/** If that question fails, reload the lists this often instead. */
export const ADMIN_FALLBACK_MS = 60_000
/** Reload anyway, to pick up edits made directly in the Firebase console. */
export const ADMIN_FULL_RELOAD_MS = 30 * 60_000

const READY_TIMEOUT_MS = 1_500
const MIN_CHECK_GAP_MS = 2_000

export type AdminChangeFeed = {
  /** Runs the listener whenever admin lists should be reloaded. Returns the unsubscribe function. */
  subscribe: (listener: () => void) => () => void
  /**
   * Resolves once a starting version is known, or shortly after if the API is slow.
   * Await it before a first load so a change landing in between is not missed.
   */
  ready: () => Promise<void>
  /** Call when a list failed to load, so the next check reloads it even if nothing changed. */
  markStale: () => void
  /** Check right away (tab became visible or focused). */
  check: () => Promise<void>
}

/** One shared check for every admin screen, so the bell and the open page do not both poll. */
export function createAdminChangeFeed(
  fetchVersion: () => Promise<string>,
  isHidden: () => boolean,
): AdminChangeFeed {
  const listeners = new Set<() => void>()
  let version: string | null = null
  let stale = false
  let lastReloadAt = 0
  let lastCheckAt = 0
  let inFlight: Promise<void> | null = null
  let timer: ReturnType<typeof setInterval> | null = null

  const reload = () => {
    stale = false
    lastReloadAt = Date.now()
    listeners.forEach((listener) => listener())
  }

  const runCheck = async () => {
    try {
      const next = await fetchVersion()
      const changed = version !== null && next !== version
      version = next
      if (changed || stale || Date.now() - lastReloadAt >= ADMIN_FULL_RELOAD_MS) reload()
    } catch {
      if (Date.now() - lastReloadAt >= ADMIN_FALLBACK_MS) reload()
    }
  }

  const check = (): Promise<void> => {
    if (inFlight) return inFlight
    if (isHidden() || Date.now() - lastCheckAt < MIN_CHECK_GAP_MS) return Promise.resolve()
    lastCheckAt = Date.now()
    inFlight = runCheck().finally(() => {
      inFlight = null
    })
    return inFlight
  }

  return {
    check,
    markStale: () => {
      stale = true
    },
    ready: async () => {
      if (version !== null) return
      await Promise.race([check(), new Promise((resolve) => setTimeout(resolve, READY_TIMEOUT_MS))])
      // Lists are about to load without a starting version: reload once we have one.
      if (version === null) stale = true
    },
    subscribe: (listener) => {
      if (listeners.size === 0) lastReloadAt = Date.now()
      listeners.add(listener)
      timer ??= setInterval(() => void check(), ADMIN_CHECK_MS)

      return () => {
        listeners.delete(listener)
        if (listeners.size === 0 && timer) {
          clearInterval(timer)
          timer = null
        }
      }
    },
  }
}

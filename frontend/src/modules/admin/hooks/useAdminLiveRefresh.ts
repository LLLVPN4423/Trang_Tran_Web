import { useCallback, useEffect, useRef, useState, type Dispatch, type SetStateAction } from 'react'
import { fetchAdminChangeVersion } from '@/shared/api/endpoints'
import { createAdminChangeFeed } from '../lib/adminChangeFeed'

export const adminChangeFeed = createAdminChangeFeed(
  fetchAdminChangeVersion,
  () => document.visibilityState === 'hidden',
)

type LiveRefreshState<T extends { id: string }> = {
  items: T[]
  initialLoading: boolean
  refreshing: boolean
  error: string | null
  lastUpdated: Date | null
  newIds: Set<string>
  refresh: (showSpinner?: boolean) => Promise<void>
  dismissNew: (id: string) => void
  dismissAllNew: () => void
  setItems: Dispatch<SetStateAction<T[]>>
}

export function useAdminLiveRefresh<T extends { id: string }>(
  fetchFn: () => Promise<T[]>,
  resetKey: string,
): LiveRefreshState<T> {
  const [items, setItems] = useState<T[]>([])
  const [initialLoading, setInitialLoading] = useState(true)
  const [refreshing, setRefreshing] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [lastUpdated, setLastUpdated] = useState<Date | null>(null)
  const [newIds, setNewIds] = useState<Set<string>>(() => new Set())

  const knownIdsRef = useRef<Set<string>>(new Set())
  const hasLoadedRef = useRef(false)
  const requestRef = useRef(0)
  const fetchRef = useRef(fetchFn)
  fetchRef.current = fetchFn

  const refresh = useCallback(async (showSpinner = false) => {
    const request = ++requestRef.current
    const isFirst = !hasLoadedRef.current
    if (isFirst || showSpinner) {
      if (isFirst) setInitialLoading(true)
      else setRefreshing(true)
    }

    const loadOnce = async () => fetchRef.current()

    try {
      let data: T[]
      try {
        data = await loadOnce()
      } catch (firstErr) {
        await new Promise((resolve) => setTimeout(resolve, 800))
        data = await loadOnce()
        if (firstErr && !showSpinner && !isFirst) {
          /* recovered on retry */
        }
      }

      // A newer request owns the screen; an older, slower answer must not overwrite it.
      if (request !== requestRef.current) return

      if (!hasLoadedRef.current) {
        knownIdsRef.current = new Set(data.map((d) => d.id))
        hasLoadedRef.current = true
      } else {
        const fresh = data.filter((d) => !knownIdsRef.current.has(d.id))
        if (fresh.length > 0) {
          setNewIds((prev) => {
            const next = new Set(prev)
            fresh.forEach((d) => next.add(d.id))
            return next
          })
          fresh.forEach((d) => knownIdsRef.current.add(d.id))
        }
      }

      setItems(data)
      setLastUpdated(new Date())
      setError(null)
    } catch (err) {
      if (request !== requestRef.current) return
      adminChangeFeed.markStale()
      const message = err instanceof Error ? err.message : 'Lỗi tải dữ liệu'
      if (!hasLoadedRef.current || showSpinner) {
        setError(message)
      }
    } finally {
      if (request === requestRef.current) {
        setInitialLoading(false)
        setRefreshing(false)
      }
    }
  }, [])

  useEffect(() => {
    hasLoadedRef.current = false
    knownIdsRef.current = new Set()
    setNewIds(new Set())
    let cancelled = false
    void adminChangeFeed.ready().then(() => {
      if (!cancelled) void refresh(true)
    })
    return () => {
      cancelled = true
    }
  }, [resetKey, refresh])

  useAdminChanges(() => refresh(false))

  const dismissNew = useCallback((id: string) => {
    setNewIds((prev) => {
      if (!prev.has(id)) return prev
      const next = new Set(prev)
      next.delete(id)
      return next
    })
  }, [])

  const dismissAllNew = useCallback(() => setNewIds(new Set()), [])

  return {
    items,
    initialLoading,
    refreshing,
    error,
    lastUpdated,
    newIds,
    refresh,
    dismissNew,
    dismissAllNew,
    setItems,
  }
}

/** Runs the callback when admin data changed on the server (see adminChangeFeed). */
export function useAdminChanges(callback: () => void | Promise<void>) {
  const callbackRef = useRef(callback)
  callbackRef.current = callback

  useEffect(() => {
    const unsubscribe = adminChangeFeed.subscribe(() => void callbackRef.current())
    const checkNow = () => void adminChangeFeed.check()
    window.addEventListener('focus', checkNow)
    document.addEventListener('visibilitychange', checkNow)

    return () => {
      unsubscribe()
      window.removeEventListener('focus', checkNow)
      document.removeEventListener('visibilitychange', checkNow)
    }
  }, [])
}

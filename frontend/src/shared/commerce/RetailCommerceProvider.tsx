import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from 'react'
import { fetchCommerceSettings, updateCommerceSettings } from '@/shared/api/endpoints'

type RetailCommerceContextValue = {
  retailOrderingOnline: boolean
  loading: boolean
  refresh: () => Promise<void>
  setRetailOrderingOnline: (enabled: boolean) => Promise<void>
}

const RetailCommerceContext = createContext<RetailCommerceContextValue | null>(null)

export function RetailCommerceProvider({ children }: { children: ReactNode }) {
  const [retailOrderingOnline, setOnline] = useState(false)
  const [loading, setLoading] = useState(true)

  const refresh = useCallback(async () => {
    try {
      const data = await fetchCommerceSettings()
      setOnline(data.retailOrderingOnline)
    } catch {
      setOnline(false)
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    void refresh()
  }, [refresh])

  const setRetailOrderingOnline = useCallback(async (enabled: boolean) => {
    const data = await updateCommerceSettings({ retailOrderingOnline: enabled })
    setOnline(data.retailOrderingOnline)
  }, [])

  const value = useMemo(
    () => ({ retailOrderingOnline, loading, refresh, setRetailOrderingOnline }),
    [retailOrderingOnline, loading, refresh, setRetailOrderingOnline],
  )

  return <RetailCommerceContext.Provider value={value}>{children}</RetailCommerceContext.Provider>
}

export function useRetailCommerce(): RetailCommerceContextValue {
  const ctx = useContext(RetailCommerceContext)
  if (!ctx) {
    return {
      retailOrderingOnline: false,
      loading: false,
      refresh: async () => {},
      setRetailOrderingOnline: async () => {},
    }
  }
  return ctx
}

/** Showcase = không checkout; khi đang tải cài đặt → an toàn coi như showcase (tránh nhấp nháy giá/giỏ). */
export function useRetailShowcase() {
  const { retailOrderingOnline, loading } = useRetailCommerce()
  const showcase = loading || !retailOrderingOnline
  return { showcase, loading, retailOrderingOnline: !loading && retailOrderingOnline }
}
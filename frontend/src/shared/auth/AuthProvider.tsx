import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from 'react'
import { useNavigate } from 'react-router-dom'
import type { User } from 'firebase/auth'
import {
  clearGoogleRedirectPending,
  completeGoogleRedirectSignIn,
  consumeGoogleRedirectReturnPath,
  getFirebaseAuth,
  getIdToken,
  isFirebaseConfigured,
  loginWithEmail,
  loginWithGoogle as loginWithGoogleFirebase,
  logoutUser,
  registerWithEmail,
  subscribeAuth,
  wasGoogleRedirectPending,
} from './firebase'
import { completeRedirectSignIn, isRedirectReturnUrl } from './authRedirect'
import { getAuthErrorMessage } from './authErrors'
import { setAuthTokenProvider } from '@/shared/api/client'
import {
  fetchCustomerMe,
  syncCustomer,
  fetchAdminContext,
  type AdminRole,
} from '@/shared/api/endpoints'
import type { CustomerResponse } from '@/shared/api/types'

interface AuthContextValue {
  user: User | null
  customerProfile: CustomerResponse | null
  isConfigured: boolean
  isLoading: boolean
  isRedirectProcessing: boolean
  redirectError: string | null
  isAdmin: boolean
  adminRole: AdminRole | null
  login: (email: string, password: string) => Promise<void>
  loginWithGoogle: () => Promise<void>
  register: (email: string, password: string, name: string, phone: string) => Promise<void>
  logout: () => Promise<void>
  refreshProfile: () => Promise<void>
  applyCustomerProfile: (profile: CustomerResponse) => void
  clearRedirectError: () => void
}

const AuthContext = createContext<AuthContextValue>({
  user: null,
  customerProfile: null,
  isConfigured: false,
  isLoading: true,
  isRedirectProcessing: false,
  redirectError: null,
  isAdmin: false,
  adminRole: null,
  login: async () => {},
  loginWithGoogle: async () => {},
  register: async () => {},
  logout: async () => {},
  refreshProfile: async () => {},
  applyCustomerProfile: () => {},
  clearRedirectError: () => {},
})

async function resolveAdminAccess(user: User | null): Promise<{ isAdmin: boolean; adminRole: AdminRole | null }> {
  if (!user) return { isAdmin: false, adminRole: null }
  try {
    await user.getIdTokenResult(true)
    const ctx = await fetchAdminContext()
    if (!ctx) return { isAdmin: false, adminRole: null }
    return { isAdmin: true, adminRole: ctx.role }
  } catch {
    return { isAdmin: false, adminRole: null }
  }
}

async function loadCustomerProfile(user: User | null): Promise<CustomerResponse | null> {
  if (!user) return null
  try {
    return await fetchCustomerMe()
  } catch {
    return null
  }
}

const REMOVED_ACCOUNT_CODES = new Set([
  'auth/user-not-found',
  'auth/user-disabled',
  'auth/user-token-expired',
  'auth/invalid-user-token',
])

/** Firebase keeps a cached session after the account is deleted/disabled in the console. */
async function dropIfAccountRemoved(user: User | null): Promise<User | null> {
  if (!user) return null
  try {
    await user.reload()
    return user
  } catch (err) {
    const code = (err as { code?: string } | null)?.code
    if (code && REMOVED_ACCOUNT_CODES.has(code)) {
      await logoutUser()
      return null
    }
    return user
  }
}

async function applyUserState(
  candidateUser: User | null,
  setters: {
    setUser: (u: User | null) => void
    setIsAdmin: (v: boolean) => void
    setAdminRole: (r: AdminRole | null) => void
    setCustomerProfile: (p: CustomerResponse | null) => void
  },
) {
  const nextUser = await dropIfAccountRemoved(candidateUser)
  setters.setUser(nextUser)
  const access = await resolveAdminAccess(nextUser)
  setters.setIsAdmin(access.isAdmin)
  setters.setAdminRole(access.adminRole)
  setters.setCustomerProfile(await loadCustomerProfile(nextUser))
}

function RedirectNavigator({ user }: { user: User | null }) {
  const navigate = useNavigate()

  useEffect(() => {
    if (!user) return
    const returnPath = consumeGoogleRedirectReturnPath()
    if (returnPath && returnPath !== window.location.pathname) {
      navigate(returnPath, { replace: true })
    }
  }, [user, navigate])

  return null
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(null)
  const [customerProfile, setCustomerProfile] = useState<CustomerResponse | null>(null)
  const [isAdmin, setIsAdmin] = useState(false)
  const [adminRole, setAdminRole] = useState<AdminRole | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [isRedirectProcessing, setIsRedirectProcessing] = useState(
    () => wasGoogleRedirectPending() || isRedirectReturnUrl(),
  )
  const [redirectError, setRedirectError] = useState<string | null>(null)
  const isConfigured = isFirebaseConfigured()

  useEffect(() => {
    setAuthTokenProvider(getIdToken)
  }, [])

  useEffect(() => {
    let unsubscribe = () => {}
    let cancelled = false

    const init = async () => {
      const pendingRedirect = wasGoogleRedirectPending() || isRedirectReturnUrl()
      if (pendingRedirect) setIsRedirectProcessing(true)

      if (pendingRedirect) {
        const auth = getFirebaseAuth()
        if (auth) {
          try {
            const { credential, user: redirectUser } = await completeRedirectSignIn(
              completeGoogleRedirectSignIn,
              auth,
            )
            if (cancelled) return

            const signedInUser = credential?.user ?? redirectUser
            if (signedInUser) {
              await applyUserState(signedInUser, {
                setUser,
                setIsAdmin,
                setAdminRole,
                setCustomerProfile,
              })
              setRedirectError(null)
              clearGoogleRedirectPending()
            } else {
              clearGoogleRedirectPending()
              setRedirectError(
                'Google chưa hoàn tất đăng nhập trên Chrome. Thử lại hoặc dùng email/mật khẩu bên dưới.',
              )
            }
          } catch (err) {
            if (!cancelled) {
              clearGoogleRedirectPending()
              setRedirectError(getAuthErrorMessage(err))
            }
          } finally {
            if (!cancelled) setIsRedirectProcessing(false)
          }
        }
      }

      unsubscribe = subscribeAuth(async (nextUser) => {
        if (cancelled) return
        await applyUserState(nextUser, { setUser, setIsAdmin, setAdminRole, setCustomerProfile })
        setIsLoading(false)
        if (nextUser) {
          setRedirectError(null)
          clearGoogleRedirectPending()
        }
      })
    }

    void init()
    return () => {
      cancelled = true
      unsubscribe()
    }
  }, [])

  const clearRedirectError = useCallback(() => {
    setRedirectError(null)
    clearGoogleRedirectPending()
  }, [])

  const refreshProfile = useCallback(async () => {
    if (!user) {
      setCustomerProfile(null)
      return
    }
    setCustomerProfile(await loadCustomerProfile(user))
  }, [user])

  const applyCustomerProfile = useCallback((profile: CustomerResponse) => {
    setCustomerProfile(profile)
  }, [])

  const login = useCallback(async (email: string, password: string) => {
    const credential = await loginWithEmail(email, password)
    await applyUserState(credential.user, { setUser, setIsAdmin, setAdminRole, setCustomerProfile })
    setRedirectError(null)
  }, [])

  const loginWithGoogle = useCallback(async () => {
    setRedirectError(null)
    const credential = await loginWithGoogleFirebase()
    if (!credential) return
    await applyUserState(credential.user, { setUser, setIsAdmin, setAdminRole, setCustomerProfile })
  }, [])

  const register = useCallback(async (email: string, password: string, name: string, phone: string) => {
    const credential = await registerWithEmail(email, password)
    setUser(credential.user)
    const profile = await syncCustomer({ name, phone, email })
    setIsAdmin(false)
    setCustomerProfile(profile)
  }, [])

  const logout = useCallback(async () => {
    await logoutUser()
    setUser(null)
    setIsAdmin(false)
    setAdminRole(null)
    setCustomerProfile(null)
    setRedirectError(null)
  }, [])

  const value = useMemo(
    () => ({
      user,
      customerProfile,
      isConfigured,
      isLoading,
      isRedirectProcessing,
      redirectError,
      isAdmin,
      adminRole,
      login,
      loginWithGoogle,
      register,
      logout,
      refreshProfile,
      applyCustomerProfile,
      clearRedirectError,
    }),
    [
      user,
      customerProfile,
      isConfigured,
      isLoading,
      isRedirectProcessing,
      redirectError,
      isAdmin,
      adminRole,
      login,
      loginWithGoogle,
      register,
      logout,
      refreshProfile,
      applyCustomerProfile,
      clearRedirectError,
    ],
  )

  return (
    <AuthContext.Provider value={value}>
      <RedirectNavigator user={user} />
      {children}
    </AuthContext.Provider>
  )
}

export function useAuth() {
  return useContext(AuthContext)
}

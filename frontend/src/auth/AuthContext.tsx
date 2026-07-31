import { createContext, useContext, useEffect, useMemo, useState, type ReactNode } from 'react'
import type { User } from 'oidc-client-ts'
import { CALLBACK_PATH, userManager } from './oidcConfig'
import { setAccessTokenProvider } from '../api/httpClient'

interface AuthContextValue {
  isInitializing: boolean
  isAuthenticated: boolean
  displayName: string | null
  login: () => Promise<void>
  logout: () => Promise<void>
}

const AuthContext = createContext<AuthContextValue | undefined>(undefined)

setAccessTokenProvider(async () => {
  const user = await userManager.getUser()
  return user && !user.expired ? user.access_token : null
})

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(null)
  const [isInitializing, setIsInitializing] = useState(true)

  useEffect(() => {
    async function initialize() {
      try {
        if (window.location.pathname === CALLBACK_PATH) {
          const signedInUser = await userManager.signinRedirectCallback()
          setUser(signedInUser)
          window.history.replaceState({}, document.title, '/')
        } else {
          setUser(await userManager.getUser())
        }
      } catch (error) {
        console.error('Authentication initialization failed.', error)
        window.history.replaceState({}, document.title, '/')
      } finally {
        setIsInitializing(false)
      }
    }

    void initialize()

    const handleUserLoaded = (loadedUser: User) => setUser(loadedUser)
    const handleUserUnloaded = () => setUser(null)

    userManager.events.addUserLoaded(handleUserLoaded)
    userManager.events.addUserUnloaded(handleUserUnloaded)

    return () => {
      userManager.events.removeUserLoaded(handleUserLoaded)
      userManager.events.removeUserUnloaded(handleUserUnloaded)
    }
  }, [])

  const value = useMemo<AuthContextValue>(() => {
    const profileName = user?.profile.name ?? user?.profile.email ?? null

    return {
      isInitializing,
      isAuthenticated: Boolean(user) && !user!.expired,
      displayName: profileName,
      login: () => userManager.signinRedirect(),
      logout: () => userManager.signoutRedirect(),
    }
  }, [user, isInitializing])

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext)
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider.')
  }
  return context
}

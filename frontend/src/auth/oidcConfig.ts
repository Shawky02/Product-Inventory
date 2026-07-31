import { UserManager, WebStorageStateStore, type UserManagerSettings } from 'oidc-client-ts'

const settings: UserManagerSettings = {
  authority: import.meta.env.VITE_OIDC_AUTHORITY ?? 'http://localhost:5099/',
  client_id: import.meta.env.VITE_OIDC_CLIENT_ID ?? 'luftborn-spa',
  redirect_uri: `${window.location.origin}/callback`,
  post_logout_redirect_uri: `${window.location.origin}/`,
  response_type: 'code',
  scope: import.meta.env.VITE_OIDC_SCOPE ?? 'openid profile email offline_access products.access',
  loadUserInfo: false,
  userStore: new WebStorageStateStore({ store: window.localStorage }),
}

export const userManager = new UserManager(settings)

export const CALLBACK_PATH = '/callback'

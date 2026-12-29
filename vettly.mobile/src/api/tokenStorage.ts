import * as SecureStore from 'expo-secure-store';
import { Platform } from 'react-native';

export interface StoredTokens {
  token: string;
  refreshToken: string;
}

const TOKEN_KEY = 'vettly.accessToken';
const REFRESH_TOKEN_KEY = 'vettly.refreshToken';

// expo-secure-store has no web implementation; the web build falls back to localStorage.
// Exported for the few other small secrets the app persists (e.g. a pending payment).
export const secureStorage =
  Platform.OS === 'web'
    ? {
        getItemAsync: async (key: string) => globalThis.localStorage?.getItem(key) ?? null,
        setItemAsync: async (key: string, value: string) =>
          globalThis.localStorage?.setItem(key, value),
        deleteItemAsync: async (key: string) => globalThis.localStorage?.removeItem(key),
      }
    : SecureStore;

// In-memory copy so request headers can be built synchronously.
let current: StoredTokens | null = null;

export const tokenStorage = {
  getAccessToken: () => current?.token ?? null,
  getRefreshToken: () => current?.refreshToken ?? null,

  /** Loads persisted tokens into memory. Call once at startup. */
  load: async (): Promise<StoredTokens | null> => {
    const [token, refreshToken] = await Promise.all([
      secureStorage.getItemAsync(TOKEN_KEY),
      secureStorage.getItemAsync(REFRESH_TOKEN_KEY),
    ]);
    current = token && refreshToken ? { token, refreshToken } : null;
    return current;
  },

  save: async (tokens: StoredTokens) => {
    current = { token: tokens.token, refreshToken: tokens.refreshToken };
    await Promise.all([
      secureStorage.setItemAsync(TOKEN_KEY, tokens.token),
      secureStorage.setItemAsync(REFRESH_TOKEN_KEY, tokens.refreshToken),
    ]);
  },

  clear: async () => {
    current = null;
    await Promise.all([
      secureStorage.deleteItemAsync(TOKEN_KEY),
      secureStorage.deleteItemAsync(REFRESH_TOKEN_KEY),
    ]);
  },
};

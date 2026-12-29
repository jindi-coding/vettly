import Constants from 'expo-constants';
import { Platform } from 'react-native';

// EXPO_PUBLIC_* vars are inlined at build time; they must be read as
// `process.env.EXPO_PUBLIC_X` literally (no destructuring) for Expo to replace them.
const apiUrl = process.env.EXPO_PUBLIC_API_URL;

if (!apiUrl && __DEV__) {
  console.warn('EXPO_PUBLIC_API_URL is not set. Copy .env.example to .env.');
}

const LOCALHOST = /^(https?:\/\/)(localhost|127\.0\.0\.1)(?=[:/]|$)/i;

/**
 * On a phone or emulator `localhost` is the device itself. In development, point it at
 * the machine running Metro instead (the host in Expo's hostUri, e.g. 192.168.1.20:8081),
 * which is where a local API runs too. Web and release builds use the URL unchanged.
 */
const resolveDevHost = (url: string) => {
  if (!__DEV__ || Platform.OS === 'web') return url;
  const devHost = Constants.expoConfig?.hostUri?.split(':')[0];
  if (!devHost || devHost === 'localhost' || devHost === '127.0.0.1') return url;
  return url.replace(LOCALHOST, `$1${devHost}`);
};

export const API_URL = resolveDevHost((apiUrl ?? '').replace(/\/+$/, ''));

if (__DEV__) console.info(`Vettly API: ${API_URL}`);

/** Every backend controller is routed under `api/v1/` (RouteConstants.ApiBase). */
export const API_BASE_URL = `${API_URL}/api/v1/`;

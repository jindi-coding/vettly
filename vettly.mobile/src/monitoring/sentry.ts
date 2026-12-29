import * as Sentry from '@sentry/react-native';
import * as Updates from 'expo-updates';

// Read literally so Expo inlines it at build time (see src/api/config.ts).
const dsn = process.env.EXPO_PUBLIC_SENTRY_DSN;

/**
 * Crash and error reporting for release builds. Development stays local; without a DSN the
 * SDK is a no-op. Events are tagged with the EAS Update channel and update id so a crash can
 * be traced to the OTA bundle that caused it.
 */
export function initSentry() {
  Sentry.init({
    dsn,
    enabled: !!dsn && !__DEV__,
    environment: Updates.channel || (__DEV__ ? 'development' : 'production'),
    // Screen names and navigation timings, with route params templated out.
    integrations: [Sentry.expoRouterIntegration()],
    tracesSampleRate: 0.2,
    // No IPs, cookies or request bodies: identity numbers, documents and selfies are personal data.
    sendDefaultPii: false,
  });

  if (Updates.updateId) {
    Sentry.setTag('expo-update-id', Updates.updateId);
    Sentry.setTag('expo-runtime-version', Updates.runtimeVersion ?? 'unknown');
  }
}

export { Sentry };

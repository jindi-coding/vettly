import { DarkTheme, DefaultTheme, Stack, ThemeProvider } from 'expo-router';
import { StatusBar } from 'expo-status-bar';
import { useEffect } from 'react';
import { useColorScheme } from 'react-native';
import { PaperProvider } from 'react-native-paper';
import { Provider } from 'react-redux';

import { restoreSession } from '@/api';
import { setupConnectivityListeners } from '@/api/connectivity';
import { ApiErrorSnackbar } from '@/components/ApiErrorSnackbar';
import { OfflineBanner } from '@/components/OfflineBanner';
import { initSentry, Sentry } from '@/monitoring/sentry';
import { store } from '@/store';
import { darkTheme, lightTheme, type AppTheme } from '@/theme';

// Keep React Navigation chrome (headers, screen background) in sync with Paper.
const toNavigationTheme = (base: typeof DefaultTheme, theme: AppTheme): typeof DefaultTheme => ({
  ...base,
  dark: theme.dark,
  colors: {
    ...base.colors,
    primary: theme.colors.primary,
    background: theme.colors.background,
    card: theme.colors.surface,
    text: theme.colors.onSurface,
    border: theme.colors.outline,
    notification: theme.colors.error,
  },
});

// Before anything renders, so errors during startup are reported too.
initSentry();

const navLight = toNavigationTheme(DefaultTheme, lightTheme);
const navDark = toNavigationTheme(DarkTheme, darkTheme);

function RootLayout() {
  const isDark = useColorScheme() === 'dark';

  useEffect(() => {
    void restoreSession(store.dispatch);
  }, []);

  useEffect(() => setupConnectivityListeners(store.dispatch), []);

  return (
    <Provider store={store}>
      <PaperProvider theme={isDark ? darkTheme : lightTheme}>
        <ThemeProvider value={isDark ? navDark : navLight}>
          {/* Everything past sign-in lives in (worker), whose layout requires an account. */}
          <Stack screenOptions={{ headerShown: false }}>
            <Stack.Screen name="index" />
            <Stack.Screen name="welcome" />
            <Stack.Screen name="login" />
            <Stack.Screen name="register" />
            <Stack.Screen name="(worker)" />
          </Stack>
          <OfflineBanner />
          <ApiErrorSnackbar />
          <StatusBar style="auto" />
        </ThemeProvider>
      </PaperProvider>
    </Provider>
  );
}

// Captures render crashes and records app start and navigation for Sentry.
export default Sentry.wrap(RootLayout);

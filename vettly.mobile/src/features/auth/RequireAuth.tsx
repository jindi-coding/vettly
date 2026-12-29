import { Redirect } from 'expo-router';
import type { ReactNode } from 'react';
import { StyleSheet, View } from 'react-native';
import { ActivityIndicator } from 'react-native-paper';

import { useAppSelector } from '@/store';
import { useAppTheme } from '@/theme';

import { selectAuthStatus, selectCurrentUser } from './authSlice';
import { isWorker } from './decodeUser';
import { loginHref, useCurrentHref } from './returnTo';
import { WebAppOnlyScreen } from './WebAppOnlyScreen';

/**
 * Renders `children` only for a signed-in worker. Anyone signed out is sent to /login, which
 * reopens this screen afterwards (so a payment deep link survives sign-in); an employer or admin
 * account gets the "use the web app" screen instead. Every screen past sign-in needs a worker
 * account, so the worker route group's _layout wraps itself in this.
 */
export function RequireAuth({ children }: { children: ReactNode }) {
  const status = useAppSelector(selectAuthStatus);
  const user = useAppSelector(selectCurrentUser);
  const currentHref = useCurrentHref();
  const theme = useAppTheme();

  if (status === 'authenticated' && user) {
    return isWorker(user) ? children : <WebAppOnlyScreen />;
  }
  if (status === 'anonymous') return <Redirect href={loginHref(currentHref)} />;

  return (
    <View style={[styles.container, { backgroundColor: theme.colors.background }]}>
      <ActivityIndicator accessibilityLabel="Loading" />
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, alignItems: 'center', justifyContent: 'center' },
});

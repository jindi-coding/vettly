import { useState } from 'react';
import { Linking, StyleSheet, View } from 'react-native';
import { Button, Text } from 'react-native-paper';
import { SafeAreaView } from 'react-native-safe-area-context';

import { signOut } from '@/api';
import { useAppDispatch, useAppSelector } from '@/store';
import { spacing, useAppTheme } from '@/theme';

import { useCurrentUserQuery } from './authApi';
import { selectCurrentUser } from './authSlice';

// Optional; without it the screen only explains and offers sign-out.
const webUrl = process.env.EXPO_PUBLIC_WEB_URL;

/**
 * Shown in place of worker onboarding to an employer or admin account, which can sign in here
 * (the API has one login for every user type) but has nothing to do in this app.
 */
export function WebAppOnlyScreen() {
  const theme = useAppTheme();
  const dispatch = useAppDispatch();
  const tokenUser = useAppSelector(selectCurrentUser);
  // The token only carries the email; /auth/me adds the display name.
  const { data: me } = useCurrentUserQuery();
  const [signingOut, setSigningOut] = useState(false);

  const email = me?.email || tokenUser?.email;
  const signedInAs = me?.name && me.name !== email ? `${me.name} (${email})` : email;

  return (
    <SafeAreaView style={[styles.flex, { backgroundColor: theme.colors.background }]}>
      <View style={styles.content}>
        <View style={styles.intro}>
          <Text variant="displaySmall" style={{ color: theme.colors.primary }}>
            Vettly
          </Text>
          <Text variant="headlineMedium" accessibilityRole="header">
            Use the Vettly web app
          </Text>
          <Text variant="bodyLarge" style={{ color: theme.colors.onSurfaceVariant }}>
            This app is for workers getting verified. Employer and admin accounts are managed on the
            Vettly website.
          </Text>
          {signedInAs ? (
            <Text variant="bodyMedium" style={{ color: theme.colors.onSurfaceVariant }}>
              Signed in as {signedInAs}
            </Text>
          ) : null}
        </View>

        <View style={styles.actions}>
          {webUrl ? (
            <Button
              mode="contained"
              icon="open-in-new"
              onPress={() => void Linking.openURL(webUrl).catch(() => undefined)}
              contentStyle={styles.buttonContent}
            >
              Open the Vettly website
            </Button>
          ) : null}
          <Button
            mode={webUrl ? 'outlined' : 'contained'}
            onPress={() => {
              setSigningOut(true);
              void signOut(dispatch);
            }}
            loading={signingOut}
            disabled={signingOut}
            contentStyle={styles.buttonContent}
          >
            Sign out
          </Button>
        </View>
      </View>
    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  flex: { flex: 1 },
  content: {
    flex: 1,
    justifyContent: 'space-between',
    padding: spacing(3),
    width: '100%',
    maxWidth: 480,
    alignSelf: 'center',
  },
  intro: { flex: 1, justifyContent: 'center', gap: spacing(2) },
  actions: { gap: spacing(1.5) },
  buttonContent: { minHeight: 48 },
});

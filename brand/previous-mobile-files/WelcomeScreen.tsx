import { Redirect, router } from 'expo-router';
import { StyleSheet, View } from 'react-native';
import { Button, Text } from 'react-native-paper';
import { SafeAreaView } from 'react-native-safe-area-context';

import { useAppSelector } from '@/store';
import { spacing, useAppTheme } from '@/theme';

import { selectAuthStatus } from './authSlice';

/** First screen for a signed-out user. Copy follows Vettly-fe's register page, worker variant. */
export function WelcomeScreen() {
  const theme = useAppTheme();
  const status = useAppSelector(selectAuthStatus);

  if (status === 'authenticated') return <Redirect href="/onboarding" />;

  return (
    <SafeAreaView style={[styles.flex, { backgroundColor: theme.colors.background }]}>
      <View style={styles.content}>
        <View style={styles.intro}>
          <Text variant="displaySmall" style={{ color: theme.colors.primary }}>
            Vettly
          </Text>
          <Text variant="headlineMedium" accessibilityRole="header">
            Get verified once, get hired faster
          </Text>
          <Text variant="bodyLarge" style={{ color: theme.colors.onSurfaceVariant }}>
            Start a trusted profile as a worker and let employers find you.
          </Text>
        </View>

        <View style={styles.actions}>
          <Button
            mode="contained"
            onPress={() => router.push('/register')}
            contentStyle={styles.buttonContent}
          >
            Create account
          </Button>
          <Button
            mode="outlined"
            onPress={() => router.push('/login')}
            contentStyle={styles.buttonContent}
          >
            I already have an account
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

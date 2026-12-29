import type { ReactNode } from 'react';
import { KeyboardAvoidingView, Platform, ScrollView, StyleSheet } from 'react-native';

import { spacing, useAppTheme } from '@/theme';

/** The scrolling, keyboard-aware body every onboarding step screen sits in. */
export function FormScroll({ children }: { children: ReactNode }) {
  const theme = useAppTheme();

  return (
    <KeyboardAvoidingView
      style={[styles.flex, { backgroundColor: theme.colors.background }]}
      behavior={Platform.OS === 'ios' ? 'padding' : undefined}
    >
      <ScrollView
        contentContainerStyle={styles.content}
        keyboardShouldPersistTaps="handled"
        contentInsetAdjustmentBehavior="automatic"
      >
        {children}
      </ScrollView>
    </KeyboardAvoidingView>
  );
}

const styles = StyleSheet.create({
  flex: { flex: 1 },
  content: {
    padding: spacing(2),
    gap: spacing(2),
    width: '100%',
    maxWidth: 720,
    alignSelf: 'center',
  },
});

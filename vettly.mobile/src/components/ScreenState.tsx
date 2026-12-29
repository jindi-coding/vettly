import type { ReactNode } from 'react';
import { StyleSheet, View } from 'react-native';
import { ActivityIndicator, Button, Text } from 'react-native-paper';

import { spacing, useAppTheme } from '@/theme';

type Props =
  | { kind: 'loading'; label: string }
  | { kind: 'error'; title: string; onRetry: () => void }
  | { kind: 'empty'; title: string; description: string; action?: ReactNode };

/** A full-screen loading, error or empty state, like the web's LoadingState/ErrorState/EmptyState. */
export function ScreenState(props: Props) {
  const theme = useAppTheme();

  return (
    <View style={[styles.container, { backgroundColor: theme.colors.background }]}>
      {props.kind === 'loading' ? (
        <ActivityIndicator accessibilityLabel={props.label} />
      ) : (
        <>
          <Text variant="titleMedium" style={styles.centered}>
            {props.title}
          </Text>
          {props.kind === 'empty' ? (
            <Text
              variant="bodyMedium"
              style={[styles.centered, { color: theme.colors.onSurfaceVariant }]}
            >
              {props.description}
            </Text>
          ) : null}
          {props.kind === 'error' ? (
            <Button mode="contained" onPress={props.onRetry}>
              Try again
            </Button>
          ) : (
            props.action
          )}
        </>
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    alignItems: 'center',
    justifyContent: 'center',
    padding: spacing(3),
    gap: spacing(1.5),
  },
  centered: { textAlign: 'center' },
});

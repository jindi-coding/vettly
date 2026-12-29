import { StyleSheet, View } from 'react-native';
import { Text } from 'react-native-paper';

import { spacing, useAppTheme, type AppTheme } from '@/theme';
import { alpha } from '@/theme/palettes';

export type StatusTone = 'success' | 'warning' | 'error' | 'info' | 'neutral';

const toneColor = (theme: AppTheme, tone: StatusTone) =>
  ({
    success: theme.colors.success,
    warning: theme.colors.warning,
    error: theme.colors.error,
    info: theme.colors.primary,
    neutral: theme.colors.onSurfaceVariant,
  })[tone];

/** A small coloured status label, like the web's status badges. */
export function StatusChip({ label, tone }: { label: string; tone: StatusTone }) {
  const theme = useAppTheme();
  const color = toneColor(theme, tone);

  return (
    <View style={[styles.chip, { backgroundColor: alpha(color, theme.dark ? 0.2 : 0.1) }]}>
      <Text variant="labelMedium" style={{ color }}>
        {label}
      </Text>
    </View>
  );
}

const styles = StyleSheet.create({
  chip: {
    alignSelf: 'flex-start',
    borderRadius: 6,
    paddingHorizontal: spacing(1),
    paddingVertical: spacing(0.25),
  },
});

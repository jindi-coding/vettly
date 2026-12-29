import type { ViewStyle } from 'react-native';

import type { AppTheme } from '.';
import { alpha } from './palettes';

/** The standard grouped surface: solid, with a subtle outline instead of a shadow. */
export const cardSurface = (theme: AppTheme): ViewStyle => ({
  backgroundColor: theme.colors.surface,
  borderColor: theme.colors.outlineVariant,
  borderWidth: 1,
  borderRadius: 14,
});

export const insetSurface = (theme: AppTheme): ViewStyle => ({
  backgroundColor: theme.colors.surfaceVariant,
  borderColor: theme.colors.outlineVariant,
  borderWidth: 1,
  borderRadius: 12,
});

/** Headers share one tint with the rest of the chrome. */
export const barBackground = (theme: AppTheme) =>
  alpha(theme.colors.surface, theme.dark ? 0.92 : 0.86);

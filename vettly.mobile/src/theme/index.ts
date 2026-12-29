import { MD3DarkTheme, MD3LightTheme, useTheme, type MD3Theme } from 'react-native-paper';

import { alpha, neutralColors, statusColors, themePalettes, type ThemeName } from './palettes';
import { fonts } from './typography';

export { themePalettes, type ThemeName } from './palettes';

/** 8px grid, like theme.spacing(n) on the web. */
export const spacing = (n: number) => n * 8;

export type AppTheme = MD3Theme & {
  colors: MD3Theme['colors'] & {
    success: string;
    onSuccess: string;
    warning: string;
    onWarning: string;
  };
};

export function createVettlyTheme(name: ThemeName = 'vettly-light'): AppTheme {
  const palette = themePalettes[name];
  const dark = name === 'vettly-dark';
  const base = dark ? MD3DarkTheme : MD3LightTheme;
  const neutral = dark ? neutralColors.dark : neutralColors.light;
  const surface = palette.background.paper;
  const raisedSurface = dark ? '#172033' : '#FFFFFF';

  return {
    ...base,
    dark,
    roundness: 3,
    fonts,
    colors: {
      ...base.colors,
      primary: palette.primary.main,
      onPrimary: palette.primary.contrastText,
      primaryContainer: palette.primary.light,
      onPrimaryContainer: palette.primary.dark,
      secondary: palette.secondary.main,
      onSecondary: palette.secondary.contrastText,
      secondaryContainer: palette.secondary.light,
      onSecondaryContainer: palette.secondary.contrastText,
      background: palette.background.default,
      onBackground: neutral.text,
      surface,
      onSurface: neutral.text,
      surfaceVariant: dark ? '#202A3D' : '#F1F5F9',
      onSurfaceVariant: neutral.muted,
      outline: neutral.border,
      outlineVariant: neutral.border,
      error: statusColors.error,
      onError: '#FFFFFF',
      surfaceDisabled: dark ? alpha('#FFFFFF', 0.12) : alpha('#0F172A', 0.12),
      backdrop: alpha('#0F172A', 0.4),
      success: statusColors.success,
      onSuccess: '#FFFFFF',
      warning: statusColors.warning,
      onWarning: '#FFFFFF',
      elevation: {
        ...base.colors.elevation,
        level0: 'transparent',
        level1: surface,
        level2: raisedSurface,
        level3: raisedSurface,
        level4: raisedSurface,
        level5: raisedSurface,
      },
    },
  };
}

export const lightTheme = createVettlyTheme('vettly-light');
export const darkTheme = createVettlyTheme('vettly-dark');

export const useAppTheme = () => useTheme<AppTheme>();

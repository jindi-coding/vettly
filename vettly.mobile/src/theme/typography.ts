import { configureFonts } from 'react-native-paper';
import type { MD3Type } from 'react-native-paper/lib/typescript/types';

// The type scale shared with the Koya app (koya.mobile/src/theme/typography.ts).
// rem → px at 16px, em letter-spacing → px, unitless line-height → px.
// The platform system font is used; no custom font is bundled.

const REM = 16;

function variant(
  rem: number,
  lineHeight: number,
  fontWeight: MD3Type['fontWeight'],
  letterSpacingEm = 0,
): Partial<MD3Type> {
  const fontSize = rem * REM;
  return {
    fontSize,
    lineHeight: Math.round(fontSize * lineHeight),
    fontWeight,
    letterSpacing: +(fontSize * letterSpacingEm).toFixed(2),
  };
}

const h1 = variant(2, 1.2, '600', -0.035);
const h2 = variant(1.75, 1.25, '600', -0.03);
const h3 = variant(1.5, 1.3, '600', -0.025);
const h4 = variant(1.375, 1.35, '600', -0.02);
const h5 = variant(1.125, 1.4, '600', -0.015);
const h6 = variant(1, 1.45, '600');
const subtitle2 = variant(0.875, 1.5, '600');
const body1 = variant(0.9375, 1.6, '400');
const body2 = variant(0.875, 1.55, '400');
const caption = variant(0.75, 1.45, '400');
const button = variant(0.875, 1.4, '600');

export const fonts = configureFonts({
  config: {
    displayLarge: h1,
    displayMedium: h2,
    displaySmall: h3,
    headlineLarge: h3,
    headlineMedium: h4,
    headlineSmall: h5,
    titleLarge: h5,
    titleMedium: h6,
    titleSmall: subtitle2,
    labelLarge: button,
    labelMedium: { ...caption, fontWeight: '600' },
    labelSmall: { ...variant(0.6875, 1.45, '600') },
    bodyLarge: body1,
    bodyMedium: body2,
    bodySmall: caption,
  },
});

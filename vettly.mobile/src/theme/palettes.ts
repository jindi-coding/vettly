// Derived from the Vettly web tokens in Vettly-fe/src/styles/globals.css.

export const themePalettes = {
  'vettly-light': {
    // The web's primary hsl(173 80% 32%) (#109384) is 3.8:1 on white, short of WCAG AA (4.5:1)
    // for text and white button labels; teal-700 #0F766E passes on white and the background.
    primary: { main: '#0F766E', dark: '#115E59', light: '#E6F5F3', contrastText: '#FFFFFF' },
    secondary: { main: '#0F172A', dark: '#020617', light: '#1E293B', contrastText: '#FFFFFF' },
    background: { default: '#F8FAFC', paper: '#FFFFFF' },
  },
  'vettly-dark': {
    primary: { main: '#2DD4BF', dark: '#14B8A6', light: '#123B37', contrastText: '#042F2E' },
    secondary: { main: '#111827', dark: '#090E18', light: '#273247', contrastText: '#FFFFFF' },
    background: { default: '#0B1220', paper: '#111827' },
  },
};

export type ThemeName = keyof typeof themePalettes;

export const statusColors = {
  error: '#C63832',
  warning: '#B65E00',
  success: '#267A4A',
};

export const neutralColors = {
  // --foreground, --muted-foreground and --border from the web.
  light: { text: '#0F172A', muted: '#64748B', border: '#E2E8F0' },
  dark: { text: '#F8FAFC', muted: '#AAB3C2', border: 'rgba(255, 255, 255, 0.12)' },
};

/** Applies opacity to the hex/rgb colours used by the theme. */
export function alpha(color: string, opacity: number): string {
  const channels = color.match(/^rgba?\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)/i);
  if (channels) return `rgba(${channels[1]}, ${channels[2]}, ${channels[3]}, ${opacity})`;
  const hex = color.replace('#', '');
  const expanded = hex.length === 3 ? [...hex].map((value) => value + value).join('') : hex;
  const value = parseInt(expanded, 16);
  return `rgba(${(value >> 16) & 255}, ${(value >> 8) & 255}, ${value & 255}, ${opacity})`;
}

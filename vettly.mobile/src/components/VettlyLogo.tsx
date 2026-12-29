import { Image } from 'expo-image';
import { StyleSheet } from 'react-native';

import { useAppTheme } from '@/theme';

const logoLight = require('../../assets/logo-light.png');
const logoDark = require('../../assets/logo-dark.png');

/** The Vettly wordmark, whose "e" is a fingerprint. Files come from brand/build-logo.js. */
export function VettlyLogo() {
  const theme = useAppTheme();

  return (
    <Image
      source={theme.dark ? logoDark : logoLight}
      style={styles.logo}
      contentFit="contain"
      accessibilityLabel="Vettly"
      accessibilityRole="image"
    />
  );
}

// The artwork is 562 x 230.
const styles = StyleSheet.create({
  logo: { width: 176, height: 72 },
});

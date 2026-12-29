import MaterialCommunityIcons from '@expo/vector-icons/MaterialCommunityIcons';
import { useNetInfo } from '@react-native-community/netinfo';
import { AccessibilityInfo, StyleSheet, View } from 'react-native';
import { Text } from 'react-native-paper';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { useEffect } from 'react';

import { spacing, useAppTheme } from '@/theme';

/**
 * A strip across the top while the device has no connection. `isInternetReachable` is null
 * until the first reachability check, so only an explicit `false` counts; that keeps the
 * banner from flashing at launch. Requests keep failing through the API error toast as usual;
 * this explains why. Mount once, inside PaperProvider.
 */
export function OfflineBanner() {
  const theme = useAppTheme();
  const insets = useSafeAreaInsets();
  const { isConnected, isInternetReachable } = useNetInfo();
  const offline = isConnected === false || isInternetReachable === false;

  useEffect(() => {
    if (offline) AccessibilityInfo.announceForAccessibility('You’re offline.');
  }, [offline]);

  if (!offline) return null;

  return (
    <View
      pointerEvents="none"
      accessibilityRole="alert"
      accessibilityLiveRegion="polite"
      style={[
        styles.banner,
        {
          paddingTop: insets.top + spacing(0.5),
          backgroundColor: theme.colors.inverseSurface,
        },
      ]}
    >
      <MaterialCommunityIcons
        name="wifi-off"
        size={16}
        color={theme.colors.inverseOnSurface}
        accessibilityElementsHidden
        importantForAccessibility="no"
      />
      <Text variant="labelLarge" style={{ color: theme.colors.inverseOnSurface }}>
        You’re offline. Showing what was last loaded.
      </Text>
    </View>
  );
}

const styles = StyleSheet.create({
  banner: {
    position: 'absolute',
    top: 0,
    left: 0,
    right: 0,
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'center',
    gap: spacing(1),
    paddingBottom: spacing(0.75),
    paddingHorizontal: spacing(2),
  },
});

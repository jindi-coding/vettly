import type { ReactNode } from 'react';
import { StyleSheet, View, type StyleProp, type ViewStyle } from 'react-native';
import { Text } from 'react-native-paper';

import { spacing, useAppTheme } from '@/theme';
import { cardSurface } from '@/theme/surfaces';

type Props = {
  title?: string;
  description?: string;
  /** Shown on the title row's right, e.g. a status chip. */
  aside?: ReactNode;
  children?: ReactNode;
  style?: StyleProp<ViewStyle>;
};

/** A titled card grouping related content on a screen. */
export function SectionCard({ title, description, aside, children, style }: Props) {
  const theme = useAppTheme();

  return (
    <View style={[cardSurface(theme), styles.card, style]}>
      {title || aside ? (
        <View style={styles.header}>
          <View style={styles.titles}>
            {title ? (
              <Text variant="titleMedium" accessibilityRole="header">
                {title}
              </Text>
            ) : null}
            {description ? (
              <Text variant="bodyMedium" style={{ color: theme.colors.onSurfaceVariant }}>
                {description}
              </Text>
            ) : null}
          </View>
          {aside}
        </View>
      ) : null}
      {children}
    </View>
  );
}

const styles = StyleSheet.create({
  card: { padding: spacing(2), gap: spacing(1.5) },
  header: { flexDirection: 'row', alignItems: 'flex-start', gap: spacing(1) },
  titles: { flex: 1, gap: spacing(0.5) },
});

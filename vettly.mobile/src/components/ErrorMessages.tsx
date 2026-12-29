import { StyleSheet, View } from 'react-native';
import { Text } from 'react-native-paper';

import { spacing, useAppTheme } from '@/theme';
import { alpha } from '@/theme/palettes';

/** An inline alert listing what went wrong, like the web's form error box. Renders nothing when empty. */
export function ErrorMessages({ messages }: { messages: string[] }) {
  const theme = useAppTheme();
  if (!messages.length) return null;

  return (
    <View
      accessibilityRole="alert"
      style={[styles.alert, { backgroundColor: alpha(theme.colors.error, 0.1) }]}
    >
      {messages.map((message) => (
        <Text key={message} variant="bodyMedium" style={{ color: theme.colors.error }}>
          {message}
        </Text>
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  alert: { borderRadius: 8, padding: spacing(1.5), gap: spacing(0.5) },
});

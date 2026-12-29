import { useEffect } from 'react';
import { StyleSheet, View } from 'react-native';
import { ActivityIndicator } from 'react-native-paper';

import type { CheckoutWebViewProps } from './CheckoutWebView';

/**
 * react-native-webview has no web build. Like the web app, hand the whole tab to the provider;
 * it returns to `callbackUrl`, which is this app's /payments/callback route.
 */
export function CheckoutWebView({ url }: CheckoutWebViewProps) {
  useEffect(() => {
    window.location.assign(url);
  }, [url]);

  return (
    <View style={styles.loading}>
      <ActivityIndicator size="large" accessibilityLabel="Opening secure checkout" />
    </View>
  );
}

const styles = StyleSheet.create({
  loading: { flex: 1, alignItems: 'center', justifyContent: 'center' },
});

import { router, useLocalSearchParams } from 'expo-router';
import { useCallback } from 'react';
import { Alert, StyleSheet, View } from 'react-native';
import { Appbar } from 'react-native-paper';
import { SafeAreaView } from 'react-native-safe-area-context';

import { ScreenState } from '@/components/ScreenState';
import { useAppTheme } from '@/theme';

import { paymentCallbackUrl } from './checkout';
import { CheckoutWebView } from './components/CheckoutWebView';

/** Paystack's hosted checkout, full screen. Ends on the callback route, which verifies the payment. */
export function CheckoutScreen() {
  const theme = useAppTheme();
  const { url } = useLocalSearchParams<{ url?: string }>();
  const callbackUrl = paymentCallbackUrl();

  const finish = useCallback((reference: string | null) => {
    router.replace(
      reference ? { pathname: '/payments/callback', params: { reference } } : '/payments/callback',
    );
  }, []);

  // Closing still checks the payment: the payer may have paid and closed before the redirect.
  const close = useCallback(() => {
    Alert.alert('Leave checkout?', 'If you already paid, we’ll check the payment when you leave.', [
      { text: 'Stay', style: 'cancel' },
      { text: 'Leave', style: 'destructive', onPress: () => finish(null) },
    ]);
  }, [finish]);

  if (!url || !/^https:\/\//i.test(url)) {
    return (
      <ScreenState
        kind="error"
        title="The checkout link is missing"
        onRetry={() => router.back()}
      />
    );
  }

  return (
    <SafeAreaView style={[styles.flex, { backgroundColor: theme.colors.background }]}>
      <Appbar.Header statusBarHeight={0}>
        <Appbar.Action icon="close" onPress={close} accessibilityLabel="Close checkout" />
        <Appbar.Content title="Secure payment" />
      </Appbar.Header>
      <View style={styles.flex}>
        <CheckoutWebView
          url={url}
          callbackUrl={callbackUrl}
          onCallback={finish}
          onRequestClose={close}
        />
      </View>
    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  flex: { flex: 1 },
});

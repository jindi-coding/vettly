import { useEffect, useRef } from 'react';
import { BackHandler, Linking, StyleSheet, View } from 'react-native';
import { ActivityIndicator } from 'react-native-paper';
import { WebView, type WebViewNavigation } from 'react-native-webview';
import type { ShouldStartLoadRequest } from 'react-native-webview/lib/WebViewTypes';

import { useAppTheme } from '@/theme';

import { matchCheckoutReturn } from '../checkout';

const CHECKOUT_COMPLETED_MESSAGE = 'vettly:paystack-payment-completed';

// Paystack normally redirects to callbackUrl, but its hosted checkout can leave the success
// receipt on screen instead (notably when the callback is an app scheme). Detect only that
// terminal receipt and let our result screen verify the known reference with the API.
const COMPLETION_OBSERVER = `
  (function () {
    var sent = false;
    var timer;
    function check() {
      clearTimeout(timer);
      timer = setTimeout(function () {
        if (sent || !document.body) return;
        var text = document.body.innerText || document.body.textContent || '';
        if (/payment\\s+successful/i.test(text)) {
          sent = true;
          window.ReactNativeWebView.postMessage('${CHECKOUT_COMPLETED_MESSAGE}');
        }
      }, 100);
    }
    check();
    new MutationObserver(check).observe(document.documentElement, {
      childList: true,
      subtree: true,
      characterData: true
    });
  })();
  true;
`;

export type CheckoutWebViewProps = {
  url: string;
  callbackUrl: string;
  /** The provider redirected to `callbackUrl`; `reference` is null when it sent none. */
  onCallback: (reference: string | null) => void;
  /** Android back at the first checkout page. */
  onRequestClose: () => void;
};

// Pages the checkout itself may load; any other scheme is a banking or wallet app hand-off.
const WEB_SCHEMES = /^(https?|about|data|blob|javascript):/i;

/** The provider's hosted checkout, stopped at the callback before the app link is loaded. */
export function CheckoutWebView({
  url,
  callbackUrl,
  onCallback,
  onRequestClose,
}: CheckoutWebViewProps) {
  const theme = useAppTheme();
  // The package typings default P to undefined, which intersects the props to never.
  const webView = useRef<WebView<object>>(null);
  const canGoBack = useRef(false);
  const returned = useRef(false);

  useEffect(() => {
    const subscription = BackHandler.addEventListener('hardwareBackPress', () => {
      if (canGoBack.current) webView.current?.goBack();
      else onRequestClose();
      return true;
    });
    return () => subscription.remove();
  }, [onRequestClose]);

  const handleReturn = (nextUrl: string) => {
    const callback = matchCheckoutReturn(nextUrl, callbackUrl);
    if (callback) {
      // Providers can redirect more than once (e.g. a meta refresh after a JS redirect).
      if (!returned.current) {
        returned.current = true;
        onCallback(callback.reference);
      }
      return true;
    }
    return false;
  };

  const shouldStart = (request: ShouldStartLoadRequest) => {
    if (handleReturn(request.url)) return false;
    if (!WEB_SCHEMES.test(request.url)) {
      void Linking.openURL(request.url).catch(() => undefined);
      return false;
    }
    return true;
  };

  return (
    <WebView
      ref={webView}
      source={{ uri: url }}
      originWhitelist={['*']}
      onShouldStartLoadWithRequest={shouldStart}
      // onShouldStartLoadWithRequest is not reliable for every Android redirect. These
      // navigation callbacks provide a fallback so a completed checkout always reaches the
      // in-app verification screen.
      onLoadStart={(event) => {
        handleReturn(event.nativeEvent.url);
      }}
      onNavigationStateChange={(state: WebViewNavigation) => {
        canGoBack.current = state.canGoBack;
        handleReturn(state.url);
      }}
      injectedJavaScript={COMPLETION_OBSERVER}
      onMessage={(event) => {
        if (event.nativeEvent.data === CHECKOUT_COMPLETED_MESSAGE && !returned.current) {
          returned.current = true;
          onCallback(null);
        }
      }}
      startInLoadingState
      renderLoading={() => (
        <View
          style={[
            StyleSheet.absoluteFill,
            styles.loading,
            { backgroundColor: theme.colors.background },
          ]}
        >
          <ActivityIndicator size="large" accessibilityLabel="Loading secure checkout" />
        </View>
      )}
      // Card 3-D Secure pages open popups; keep them in this view so the callback is still caught.
      setSupportMultipleWindows={false}
      javaScriptCanOpenWindowsAutomatically={false}
      sharedCookiesEnabled
      style={{ backgroundColor: theme.colors.background }}
    />
  );
}

const styles = StyleSheet.create({
  loading: { alignItems: 'center', justifyContent: 'center' },
});

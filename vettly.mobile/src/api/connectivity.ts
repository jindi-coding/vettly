import NetInfo from '@react-native-community/netinfo';
import { setupListeners } from '@reduxjs/toolkit/query';

import type { AppDispatch } from '@/store';

/**
 * RTK Query's default listeners watch the browser's online/offline events, which React Native
 * lacks; NetInfo reports the same thing on every platform. Returns the unsubscribe.
 */
export const setupConnectivityListeners = (dispatch: AppDispatch) =>
  setupListeners(dispatch, (dispatchAction, { onOnline, onOffline }) => {
    let wasOnline: boolean | null = null;
    return NetInfo.addEventListener(({ isConnected, isInternetReachable }) => {
      const online = isConnected !== false && isInternetReachable !== false;
      if (online === wasOnline) return;
      wasOnline = online;
      dispatchAction(online ? onOnline() : onOffline());
    });
  });

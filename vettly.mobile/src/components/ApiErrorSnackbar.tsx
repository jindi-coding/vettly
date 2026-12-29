import { Snackbar } from 'react-native-paper';

import { selectCurrentToast, toastDismissed } from '@/features/feedback/toastSlice';
import { useAppDispatch, useAppSelector } from '@/store';
import { useAppTheme } from '@/theme';

/** Shows API failures raised by the base query. Mount once, inside PaperProvider. */
export function ApiErrorSnackbar() {
  const toast = useAppSelector(selectCurrentToast);
  const dispatch = useAppDispatch();
  const theme = useAppTheme();

  const isError = toast?.severity !== 'info';
  const dismiss = () => {
    if (toast) dispatch(toastDismissed(toast.id));
  };

  return (
    <Snackbar
      visible={toast !== null}
      onDismiss={dismiss}
      duration={6000}
      action={{ label: 'Dismiss', onPress: dismiss, textColor: theme.colors.onError }}
      style={isError ? { backgroundColor: theme.colors.error } : undefined}
      theme={isError ? { colors: { inverseOnSurface: theme.colors.onError } } : undefined}
    >
      {toast?.messages.join('\n') ?? ''}
    </Snackbar>
  );
}

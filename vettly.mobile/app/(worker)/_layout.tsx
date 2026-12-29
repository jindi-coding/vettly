import { Stack } from 'expo-router';

import { RequireAuth } from '@/features/auth/RequireAuth';
import { SignOutButton } from '@/features/auth/SignOutButton';
import { useAppTheme } from '@/theme';
import { barBackground } from '@/theme/surfaces';

export const unstable_settings = { initialRouteName: 'onboarding' };

/** The signed-in worker's screens: the checklist and one screen per onboarding step. */
export default function WorkerLayout() {
  const theme = useAppTheme();

  return (
    <RequireAuth>
      <Stack
        screenOptions={{
          headerShadowVisible: false,
          headerBackTitle: 'Back',
          headerStyle: { backgroundColor: barBackground(theme) },
          contentStyle: { backgroundColor: theme.colors.background },
        }}
      >
        <Stack.Screen
          name="onboarding"
          options={{
            title: 'Worker onboarding',
            headerLargeTitle: true,
            headerRight: () => <SignOutButton />,
          }}
        />
        <Stack.Screen name="profile" options={{ title: 'Profile information' }} />
        <Stack.Screen name="address" options={{ title: 'Address' }} />
        <Stack.Screen name="occupations" options={{ title: 'Occupations' }} />
        <Stack.Screen name="documents" options={{ title: 'Documents' }} />
        <Stack.Screen name="capability" options={{ title: 'Capability profile' }} />
        <Stack.Screen name="certifications" options={{ title: 'Certifications' }} />
        <Stack.Screen name="payment" options={{ title: 'Verification payment' }} />
        <Stack.Screen name="verification-submit" options={{ title: 'Submit verification' }} />
        <Stack.Screen name="verification-status" options={{ title: 'Verification status' }} />
        {/* Hosted checkout in a WebView. No swipe-to-dismiss: closing goes through the
          screen's confirm so a payment in progress is still verified. */}
        <Stack.Screen
          name="checkout"
          options={{
            presentation: 'fullScreenModal',
            headerShown: false,
            gestureEnabled: false,
          }}
        />
        {/* Checkout's result: the WebView's return, Paystack's web redirect, or the deep link. */}
        <Stack.Screen
          name="payments/callback"
          options={{ title: 'Payment', headerBackVisible: false, gestureEnabled: false }}
        />
      </Stack>
    </RequireAuth>
  );
}

import { Redirect } from 'expo-router';

import { ScreenState } from '@/components/ScreenState';
import { selectAuthStatus } from '@/features/auth/authSlice';
import { useAppSelector } from '@/store';

/** Sends a signed-in worker to their checklist and everyone else to the welcome screen. */
export default function Index() {
  const status = useAppSelector(selectAuthStatus);

  if (status === 'restoring') return <ScreenState kind="loading" label="Loading" />;
  return <Redirect href={status === 'authenticated' ? '/onboarding' : '/welcome'} />;
}

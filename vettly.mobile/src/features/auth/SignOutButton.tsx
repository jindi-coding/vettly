import { Alert } from 'react-native';
import { IconButton } from 'react-native-paper';

import { signOut } from '@/api';
import { useAppDispatch } from '@/store';

/** Header action that asks, then revokes the session and returns to sign-in. */
export function SignOutButton() {
  const dispatch = useAppDispatch();

  return (
    <IconButton
      icon="logout"
      accessibilityLabel="Sign out"
      onPress={() =>
        Alert.alert('Sign out?', 'You can sign in again to continue where you left off.', [
          { text: 'Cancel', style: 'cancel' },
          {
            text: 'Sign out',
            style: 'destructive',
            onPress: () => void signOut(dispatch),
          },
        ])
      }
    />
  );
}

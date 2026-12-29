import type * as GoogleSignInModule from '@react-native-google-signin/google-signin';
import { Platform, TurboModuleRegistry } from 'react-native';

// Ported from koya.mobile. Must be the WEB client id: the backend's GoogleAuthenticationService
// checks the idToken audience against Values:Google:ClientId, and without webClientId the native
// SDKs return no idToken at all. See docs/google-sign-in.md for the OAuth clients.
const webClientId = process.env.EXPO_PUBLIC_GOOGLE_WEB_CLIENT_ID;
const iosClientId = process.env.EXPO_PUBLIC_GOOGLE_IOS_CLIENT_ID || undefined;

// The package throws on import when the binary lacks its native module (Expo Go, or a
// dev build made before it was added), so it is only loaded when the module exists.
// The free library has no web implementation either.
const google: typeof GoogleSignInModule | null =
  Platform.OS !== 'web' && TurboModuleRegistry.get('RNGoogleSignin')
    ? // eslint-disable-next-line @typescript-eslint/no-require-imports
      require('@react-native-google-signin/google-signin')
    : null;

if (__DEV__ && Platform.OS !== 'web' && !google) {
  console.warn(
    'Google sign-in is hidden: this binary has no RNGoogleSignin native module. ' +
      'Rebuild the development client (eas build --profile development, or npx expo run:android|ios).',
  );
}

/** Native module present, and the client ids it needs are configured. */
export const isGoogleSignInAvailable =
  !!google && !!webClientId && (Platform.OS !== 'ios' || !!iosClientId);

let configured = false;
const getGoogle = () => {
  if (!google) throw new Error('Google sign-in is not available in this build.');
  if (!configured) {
    google.GoogleSignin.configure({ webClientId, iosClientId });
    configured = true;
  }
  return google;
};

/** Shows the Google account picker. Resolves to the ID token, or null if the user backed out. */
export async function requestGoogleIdToken(): Promise<string | null> {
  const { GoogleSignin, isErrorWithCode, isSuccessResponse, statusCodes } = getGoogle();
  try {
    await GoogleSignin.hasPlayServices({ showPlayServicesUpdateDialog: true });
    const response = await GoogleSignin.signIn();
    if (!isSuccessResponse(response)) return null;
    if (!response.data.idToken) throw new Error('Google returned no ID token.');
    return response.data.idToken;
  } catch (error) {
    if (
      isErrorWithCode(error) &&
      (error.code === statusCodes.SIGN_IN_CANCELLED || error.code === statusCodes.IN_PROGRESS)
    ) {
      return null;
    }
    throw error;
  }
}

/** Forgets the Google account so the next sign-in shows the picker again. Best effort. */
export async function signOutOfGoogle() {
  if (!isGoogleSignInAvailable) return;
  await getGoogle()
    .GoogleSignin.signOut()
    .catch(() => undefined);
}

import type { ConfigContext, ExpoConfig } from 'expo/config';

// Static config lives in app.json; this only adds what depends on the environment.

const GOOGLE_CLIENT_SUFFIX = '.apps.googleusercontent.com';

/** Google Sign-In on iOS redirects back through the reversed iOS client id. */
const googleIosUrlScheme = (iosClientId: string | undefined) =>
  iosClientId?.endsWith(GOOGLE_CLIENT_SUFFIX)
    ? `com.googleusercontent.apps.${iosClientId.slice(0, -GOOGLE_CLIENT_SUFFIX.length)}`
    : undefined;

/**
 * iOS has one camera usage string, NSCameraUsageDescription, and both expo-camera (the selfie)
 * and expo-image-picker (document photos) write it, so they share this text.
 */
const CAMERA_PERMISSION =
  'Vettly uses your camera to take a selfie that is matched to your ID photo for identity verification, and to photograph your documents.';

export default ({ config }: ConfigContext): ExpoConfig => {
  const iosUrlScheme = googleIosUrlScheme(process.env.EXPO_PUBLIC_GOOGLE_IOS_CLIENT_ID);

  return {
    ...config,
    name: config.name ?? 'Vettly',
    slug: config.slug ?? 'vettly',
    plugins: [
      ...(config.plugins ?? []),
      [
        'expo-image-picker',
        {
          cameraPermission: CAMERA_PERMISSION,
          photosPermission:
            'Vettly uses your photos when you upload a verification document or certificate.',
          // Photos only; no video, so no microphone prompt or store disclosure.
          microphonePermission: false,
        },
      ],
      [
        'expo-camera',
        {
          cameraPermission: CAMERA_PERMISSION,
          // The selfie is a still photo: no video, so no microphone or RECORD_AUDIO.
          microphonePermission: false,
          recordAudioAndroid: false,
          barcodeScannerEnabled: false,
        },
      ],
      // Uploads source maps during EAS Build when SENTRY_AUTH_TOKEN is set.
      [
        '@sentry/react-native',
        { organization: process.env.SENTRY_ORG, project: process.env.SENTRY_PROJECT },
      ],
      // The plugin throws without an iOS URL scheme, so it is only added once the iOS client
      // id is set. Android needs no plugin config: Google matches the package and signing SHA-1.
      ...(iosUrlScheme
        ? [['@react-native-google-signin/google-signin', { iosUrlScheme }] as [string, object]]
        : []),
    ],
  };
};

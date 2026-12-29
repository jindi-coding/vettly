import { CameraView, useCameraPermissions } from 'expo-camera';
import { useRef, useState } from 'react';
import { Linking, Modal, Platform, StyleSheet, useWindowDimensions, View } from 'react-native';
import { ActivityIndicator, Button, IconButton, Text } from 'react-native-paper';
import { SafeAreaView } from 'react-native-safe-area-context';

import { spacing, useAppTheme } from '@/theme';

import { base64Bytes, MAX_SELFIE_BYTES, prepareSelfie, type Selfie } from '../selfie';

type Props = {
  visible: boolean;
  onClose: () => void;
  onCaptured: (selfie: Selfie) => void;
};

/** Dims everything outside the face guide; wide enough to cover any screen. */
const SHADE = 2000;
const SHADE_COLOR = 'rgba(0, 0, 0, 0.55)';

/**
 * Full-screen front camera with a face guide
 * (replaces Vettly-fe's SelfieCaptureModal, which used the browser webcam).
 */
export function SelfieCameraModal({ visible, onClose, onCaptured }: Props) {
  return (
    <Modal
      visible={visible}
      animationType="slide"
      presentationStyle="fullScreen"
      statusBarTranslucent
      onRequestClose={onClose}
    >
      {/* Only one camera preview can run at a time, so the camera exists only while open. */}
      {visible ? <SelfieCamera onClose={onClose} onCaptured={onCaptured} /> : null}
    </Modal>
  );
}

function SelfieCamera({ onClose, onCaptured }: Omit<Props, 'visible'>) {
  const theme = useAppTheme();
  const { width, height } = useWindowDimensions();
  const [permission, requestPermission] = useCameraPermissions();
  const camera = useRef<CameraView>(null);
  const [ready, setReady] = useState(false);
  const [capturing, setCapturing] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const guideWidth = Math.min(width * 0.68, 300);
  const guideHeight = Math.min(guideWidth * 1.35, height * 0.5);

  const capture = async () => {
    if (!camera.current || !ready || capturing) return;
    setCapturing(true);
    setError(null);
    try {
      const isWeb = Platform.OS === 'web';
      // On web the picture's uri is already a base64 data URI.
      const picture = await camera.current.takePictureAsync({
        quality: isWeb ? 0.9 : 1,
        base64: isWeb,
        shutterSound: false,
      });
      if (isWeb) {
        if (!picture.base64 || base64Bytes(picture.base64) > MAX_SELFIE_BYTES) {
          throw new Error('Failed to capture photo. Please try again.');
        }
        onCaptured({ uri: picture.uri, dataUri: picture.uri });
      } else {
        onCaptured(await prepareSelfie(picture.uri));
      }
    } catch (captureError) {
      setError(
        captureError instanceof Error && captureError.message
          ? captureError.message
          : 'Failed to capture photo. Please try again.',
      );
    } finally {
      setCapturing(false);
    }
  };

  const header = (
    <View style={styles.header}>
      <Text variant="titleMedium" style={styles.light}>
        Take a selfie
      </Text>
      <IconButton
        icon="close"
        iconColor="#FFFFFF"
        onPress={onClose}
        accessibilityLabel="Close"
        disabled={capturing}
      />
    </View>
  );

  if (!permission) {
    return (
      <SafeAreaView style={styles.screen}>
        {header}
        <View style={styles.centered}>
          <ActivityIndicator color="#FFFFFF" accessibilityLabel="Checking camera access" />
        </View>
      </SafeAreaView>
    );
  }

  if (!permission.granted) {
    return (
      <SafeAreaView style={styles.screen}>
        {header}
        <View style={styles.centered}>
          <Text variant="bodyLarge" style={[styles.light, styles.text]}>
            Vettly needs your camera to take a selfie that is matched to your ID photo.
          </Text>
          {permission.canAskAgain ? (
            <Button mode="contained" icon="camera-outline" onPress={requestPermission}>
              Allow camera
            </Button>
          ) : (
            <>
              <Text variant="bodyMedium" style={[styles.muted, styles.text]}>
                Camera access is turned off for Vettly. Turn it on in Settings, then try again.
              </Text>
              <Button mode="contained" icon="cog-outline" onPress={() => Linking.openSettings()}>
                Open Settings
              </Button>
            </>
          )}
        </View>
      </SafeAreaView>
    );
  }

  return (
    <View style={styles.screen}>
      <CameraView
        ref={camera}
        style={StyleSheet.absoluteFill}
        facing="front"
        mode="picture"
        animateShutter
        onCameraReady={() => setReady(true)}
        onMountError={() =>
          setError('The camera could not start. Close this screen and try again.')
        }
      />

      {/* Face guide: an oval cut-out in a dimmed overlay. */}
      <View pointerEvents="none" style={[StyleSheet.absoluteFill, styles.centered]}>
        <View
          style={{
            width: guideWidth + SHADE * 2,
            height: guideHeight + SHADE * 2,
            borderWidth: SHADE,
            borderRadius: guideWidth / 2 + SHADE,
            borderColor: SHADE_COLOR,
            position: 'absolute',
          }}
        />
        <View
          accessibilityElementsHidden
          importantForAccessibility="no-hide-descendants"
          style={{
            width: guideWidth,
            height: guideHeight,
            borderRadius: guideWidth / 2,
            borderWidth: 3,
            borderColor: ready ? '#FFFFFF' : 'rgba(255, 255, 255, 0.5)',
          }}
        />
      </View>

      <SafeAreaView style={styles.overlay} pointerEvents="box-none">
        {header}
        <View style={styles.footer}>
          {error ? (
            <Text
              variant="bodyMedium"
              accessibilityLiveRegion="polite"
              style={[styles.text, { color: theme.colors.errorContainer }]}
            >
              {error}
            </Text>
          ) : null}
          <Text variant="bodyMedium" style={[styles.light, styles.text]}>
            Position your face clearly in the centre of the frame, then capture.
          </Text>
          <Button
            mode="contained"
            icon="camera"
            onPress={capture}
            loading={capturing}
            disabled={!ready || capturing}
            contentStyle={styles.captureContent}
            style={styles.capture}
          >
            {ready ? 'Capture' : 'Starting…'}
          </Button>
        </View>
      </SafeAreaView>
    </View>
  );
}

const styles = StyleSheet.create({
  screen: { flex: 1, backgroundColor: '#000000' },
  overlay: { flex: 1, justifyContent: 'space-between' },
  header: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    paddingLeft: spacing(2),
  },
  centered: {
    flex: 1,
    alignItems: 'center',
    justifyContent: 'center',
    padding: spacing(3),
    gap: spacing(2),
  },
  footer: { padding: spacing(3), gap: spacing(2), alignItems: 'center' },
  light: { color: '#FFFFFF' },
  muted: { color: 'rgba(255, 255, 255, 0.75)' },
  text: { textAlign: 'center' },
  capture: { alignSelf: 'stretch' },
  captureContent: { paddingVertical: spacing(1) },
});

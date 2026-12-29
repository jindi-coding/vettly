import { useState, type ReactNode } from 'react';
import { StyleSheet, View } from 'react-native';
import { Button, HelperText, ProgressBar, Text } from 'react-native-paper';

import { spacing, useAppTheme } from '@/theme';
import { insetSurface } from '@/theme/surfaces';

import {
  choosePhoto,
  DEFAULT_ALLOWED_TYPES,
  DEFAULT_MAX_BYTES,
  describeTypes,
  formatFileSize,
  photographDocument,
  PickerPermissionError,
  pickDocument,
  validateFile,
  type PickedFile,
} from './blobUpload';
import { compressImage } from './compressImage';

type Props = {
  label: string;
  allowedTypes?: string[];
  maxBytes?: number;
  /** Extra inputs sent with the upload, e.g. an expiry date. */
  children?: ReactNode;
  /** Runs the three-step upload; rejects with an Error whose message is shown. */
  upload: (file: PickedFile, onProgress: (percent: number) => void) => Promise<void>;
};

/**
 * Choose a file, pick a photo or take one, then upload it with progress (the web's drop zone).
 * Photos are compressed before they are checked against the size limit.
 */
export function UploadPanel({
  label,
  allowedTypes = DEFAULT_ALLOWED_TYPES,
  maxBytes = DEFAULT_MAX_BYTES,
  children,
  upload,
}: Props) {
  const theme = useAppTheme();
  const [file, setFile] = useState<PickedFile | null>(null);
  const [error, setError] = useState('');
  const [progress, setProgress] = useState<number | null>(null);
  const [preparing, setPreparing] = useState(false);
  const uploading = progress !== null;
  const busy = uploading || preparing;
  const acceptsImages = allowedTypes.some((type) => type.startsWith('image/'));

  const choose = async (source: () => Promise<PickedFile | null>) => {
    setError('');
    try {
      const picked = await source();
      if (!picked) return;
      setPreparing(true);
      const prepared = await compressImage(picked, allowedTypes);
      setFile(prepared);
      setError(validateFile(prepared, allowedTypes, maxBytes) ?? '');
    } catch (failure) {
      setError(
        failure instanceof PickerPermissionError
          ? failure.message
          : 'That file could not be opened. Try another one.',
      );
    } finally {
      setPreparing(false);
    }
  };

  const start = async () => {
    if (!file) return;
    const problem = validateFile(file, allowedTypes, maxBytes);
    if (problem) {
      setError(problem);
      return;
    }
    setError('');
    setProgress(0);
    try {
      await upload(file, setProgress);
      setFile(null);
    } catch (failure) {
      setError(failure instanceof Error ? failure.message : 'Upload failed. Please try again.');
    } finally {
      setProgress(null);
    }
  };

  return (
    <View style={[insetSurface(theme), styles.panel]}>
      <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
        {file
          ? `${file.name} · ${formatFileSize(file.size)}`
          : `${describeTypes(allowedTypes)}, up to ${formatFileSize(maxBytes)}`}
      </Text>
      <View style={styles.row}>
        <Button
          mode="outlined"
          icon="file-upload-outline"
          compact
          onPress={() => choose(() => pickDocument(allowedTypes))}
          disabled={busy}
          accessibilityLabel={`Choose a file for ${label}`}
        >
          {file ? 'Change file' : 'Choose file'}
        </Button>
        {acceptsImages ? (
          <>
            <Button
              mode="outlined"
              icon="image-outline"
              compact
              onPress={() => choose(choosePhoto)}
              disabled={busy}
              accessibilityLabel={`Choose a photo for ${label}`}
            >
              Choose photo
            </Button>
            <Button
              mode="outlined"
              icon="camera-outline"
              compact
              onPress={() => choose(photographDocument)}
              disabled={busy}
              accessibilityLabel={`Take a photo for ${label}`}
            >
              Take photo
            </Button>
          </>
        ) : null}
      </View>
      {children}
      <Button
        mode="contained"
        icon={error ? 'restore' : 'cloud-upload-outline'}
        onPress={start}
        loading={busy}
        disabled={!file || busy}
      >
        {preparing ? 'Preparing photo' : error && file ? 'Retry upload' : 'Upload'}
      </Button>
      {uploading ? (
        <View>
          <ProgressBar progress={(progress ?? 0) / 100} />
          <HelperText type="info">{progress}% uploaded</HelperText>
        </View>
      ) : null}
      {error ? <HelperText type="error">{error}</HelperText> : null}
    </View>
  );
}

const styles = StyleSheet.create({
  panel: { padding: spacing(1.5), gap: spacing(1) },
  row: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing(1) },
});

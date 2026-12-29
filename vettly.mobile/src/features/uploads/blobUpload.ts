import * as DocumentPicker from 'expo-document-picker';
import { File, UploadType } from 'expo-file-system';
import * as ImagePicker from 'expo-image-picker';
import { Platform } from 'react-native';

/** A file the worker chose, ready to upload. */
export interface PickedFile {
  uri: string;
  name: string;
  mimeType: string;
  size: number;
}

/** The API's DocumentUploadPolicy: PDF, JPEG and PNG, up to 10 MB. */
export const DEFAULT_ALLOWED_TYPES = ['application/pdf', 'image/jpeg', 'image/png'];
export const DEFAULT_MAX_BYTES = 10 * 1024 * 1024;

const sizeOf = (uri: string, reported?: number | null) => {
  if (reported) return reported;
  if (Platform.OS === 'web') return 0;
  return new File(uri).size;
};

/** Opens the system file picker. Resolves to null when the worker backs out. */
export async function pickDocument(allowedTypes: string[]): Promise<PickedFile | null> {
  const result = await DocumentPicker.getDocumentAsync({
    type: allowedTypes.length ? allowedTypes : DEFAULT_ALLOWED_TYPES,
    copyToCacheDirectory: true,
  });
  if (result.canceled) return null;
  const asset = result.assets[0];
  return {
    uri: asset.uri,
    name: asset.name,
    mimeType: asset.mimeType ?? 'application/octet-stream',
    size: sizeOf(asset.uri, asset.size),
  };
}

/** A picker the worker has blocked; its message says how to allow it. */
export class PickerPermissionError extends Error {}

const fromImageAsset = (asset: ImagePicker.ImagePickerAsset): PickedFile => ({
  uri: asset.uri,
  name: asset.fileName ?? `photo-${Date.now()}.jpg`,
  mimeType: asset.mimeType ?? 'image/jpeg',
  size: sizeOf(asset.uri, asset.fileSize),
});

// Full quality here: compressImage resizes and re-encodes once, rather than compressing twice.

/** Takes a photo of a document with the camera. Resolves to null if cancelled. */
export async function photographDocument(): Promise<PickedFile | null> {
  const permission = await ImagePicker.requestCameraPermissionsAsync();
  if (!permission.granted) {
    throw new PickerPermissionError(
      'Camera access is off for Vettly. Allow it in Settings, or choose a photo instead.',
    );
  }
  const result = await ImagePicker.launchCameraAsync({ mediaTypes: ['images'], quality: 1 });
  return result.canceled ? null : fromImageAsset(result.assets[0]);
}

/**
 * Picks a photo from the gallery. The system photo picker needs no permission prompt; the
 * worker only shares the photo they pick.
 */
export async function choosePhoto(): Promise<PickedFile | null> {
  const result = await ImagePicker.launchImageLibraryAsync({ mediaTypes: ['images'], quality: 1 });
  return result.canceled ? null : fromImageAsset(result.assets[0]);
}

/** The reason a file can't be uploaded, or null. Mirrors the API's own checks. */
export function validateFile(
  file: Pick<PickedFile, 'mimeType' | 'size'>,
  allowedTypes: string[] = DEFAULT_ALLOWED_TYPES,
  maxBytes: number = DEFAULT_MAX_BYTES,
): string | null {
  if (allowedTypes.length && !allowedTypes.includes(file.mimeType)) {
    return `Upload a ${describeTypes(allowedTypes)} file.`;
  }
  if (file.size <= 0) return 'That file is empty or could not be read.';
  if (file.size > maxBytes) return `The file must be ${formatFileSize(maxBytes)} or smaller.`;
  return null;
}

/** "application/pdf, image/jpeg" → "PDF or JPEG". */
export function describeTypes(types: string[]) {
  const names = Array.from(
    new Set(types.map((type) => (type.split('/')[1] ?? type).replace('jpg', 'jpeg').toUpperCase())),
  );
  return names.length > 1 ? `${names.slice(0, -1).join(', ')} or ${names.at(-1)}` : names[0];
}

export function formatFileSize(bytes: number) {
  if (bytes < 1024 * 1024) return `${Math.max(1, Math.round(bytes / 1024))} KB`;
  const megabytes = bytes / (1024 * 1024);
  return `${Number.isInteger(megabytes) ? megabytes : megabytes.toFixed(1)} MB`;
}

/**
 * Step 2 of the SAS upload flow: PUTs the bytes straight to Azure Blob Storage. The SAS token in
 * the URL is the credential, so no Authorization header is sent.
 */
export async function putFileToBlob(
  file: PickedFile,
  uploadUrl: string,
  onProgress: (percent: number) => void,
) {
  const headers = { 'x-ms-blob-type': 'BlockBlob', 'Content-Type': file.mimeType };

  if (Platform.OS === 'web') {
    const body = await (await fetch(file.uri)).blob();
    const response = await fetch(uploadUrl, { method: 'PUT', headers, body });
    if (!response.ok) throw new Error('Upload to storage failed. Please try again.');
    onProgress(100);
    return;
  }

  const task = new File(file.uri).createUploadTask(uploadUrl, {
    httpMethod: 'PUT',
    uploadType: UploadType.BINARY_CONTENT,
    mimeType: file.mimeType,
    headers,
    onProgress: ({ bytesSent, totalBytes }) => {
      if (totalBytes > 0) onProgress(Math.round((bytesSent / totalBytes) * 100));
    },
  });
  // Non-2xx responses resolve; only read or network failures reject.
  const result = await task.uploadAsync().catch(() => {
    throw new Error('Upload failed. Check your connection and try again.');
  });
  if (!result || result.status < 200 || result.status >= 300) {
    throw new Error('Upload to storage failed. Please try again.');
  }
}

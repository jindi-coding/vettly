import { File } from 'expo-file-system';
import { ImageManipulator, SaveFormat } from 'expo-image-manipulator';
import { Platform } from 'react-native';

import { DEFAULT_ALLOWED_TYPES, type PickedFile } from './blobUpload';

/** Longest edge after compression; enough to read the fine print on an ID or certificate. */
export const MAX_IMAGE_EDGE = 2048;
export const IMAGE_QUALITY = 0.7;

const COMPRESSIBLE_TYPES = ['image/jpeg', 'image/png'];

/** "scan.PNG" → "scan.jpg" */
export const toJpegName = (name: string) => `${name.replace(/\.[^./]*$/, '') || 'photo'}.jpg`;

/** Photos are re-encoded as JPEG, so only when the requirement accepts JPEG. */
export const canCompress = (mimeType: string, allowedTypes: string[]) =>
  Platform.OS !== 'web' &&
  COMPRESSIBLE_TYPES.includes(mimeType) &&
  (allowedTypes.length ? allowedTypes : DEFAULT_ALLOWED_TYPES).includes('image/jpeg');

/**
 * Downscales a photo to fit MAX_IMAGE_EDGE and re-encodes it as JPEG, keeping whichever of the
 * two files is smaller. Any failure falls back to the original, which is still validated.
 */
export async function compressImage(file: PickedFile, allowedTypes: string[]): Promise<PickedFile> {
  if (!canCompress(file.mimeType, allowedTypes)) return file;

  // Bounding the decode keeps a 50 MP camera photo from being loaded into memory at full size.
  const context = ImageManipulator.manipulate(file.uri, {
    maxWidth: MAX_IMAGE_EDGE,
    maxHeight: MAX_IMAGE_EDGE,
  });
  try {
    const image = await context.renderAsync();
    try {
      const result = await image.saveAsync({ compress: IMAGE_QUALITY, format: SaveFormat.JPEG });
      const size = new File(result.uri).size;
      if (!size || (file.size > 0 && size >= file.size)) return file;
      return { uri: result.uri, name: toJpegName(file.name), mimeType: 'image/jpeg', size };
    } finally {
      image.release();
    }
  } catch {
    return file;
  } finally {
    context.release();
  }
}

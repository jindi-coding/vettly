import { ImageManipulator, SaveFormat } from 'expo-image-manipulator';

/** WorkerIdentityVerificationService rejects selfies over 5 MB decoded. */
export const MAX_SELFIE_BYTES = 5 * 1024 * 1024;

/** Longest edge sent for face matching; the web's webcam capture asks for 640×480. */
export const SELFIE_MAX_EDGE = 1280;
export const SELFIE_QUALITY = 0.8;

export interface Selfie {
  /** A local file for the preview. */
  uri: string;
  /** What POST worker-verifications/selfie takes: the API reads the content type from it. */
  dataUri: string;
}

/** Decoded size of base64 data, ignoring padding. */
export const base64Bytes = (base64: string) =>
  Math.floor((base64.length * 3) / 4) - (base64.endsWith('==') ? 2 : base64.endsWith('=') ? 1 : 0);

export const toJpegDataUri = (base64: string) => `data:image/jpeg;base64,${base64}`;

/**
 * Downscales a camera photo to SELFIE_MAX_EDGE and re-encodes it as base64 JPEG. Throws when the
 * result is still over MAX_SELFIE_BYTES.
 */
export async function prepareSelfie(uri: string): Promise<Selfie> {
  const context = ImageManipulator.manipulate(uri, {
    maxWidth: SELFIE_MAX_EDGE,
    maxHeight: SELFIE_MAX_EDGE,
  });
  try {
    const image = await context.renderAsync();
    try {
      const result = await image.saveAsync({
        compress: SELFIE_QUALITY,
        format: SaveFormat.JPEG,
        base64: true,
      });
      if (!result.base64) throw new Error('The selfie could not be read. Please try again.');
      if (base64Bytes(result.base64) > MAX_SELFIE_BYTES) {
        throw new Error('That photo is too large. Please take it again.');
      }
      return { uri: result.uri, dataUri: toJpegDataUri(result.base64) };
    } finally {
      image.release();
    }
  } finally {
    context.release();
  }
}

import { File } from 'expo-file-system';
import { ImageManipulator, SaveFormat } from 'expo-image-manipulator';

import type { PickedFile } from '../blobUpload';
import {
  canCompress,
  compressImage,
  IMAGE_QUALITY,
  MAX_IMAGE_EDGE,
  toJpegName,
} from '../compressImage';

jest.mock('expo-image-manipulator', () => ({
  ImageManipulator: { manipulate: jest.fn() },
  SaveFormat: { JPEG: 'jpeg' },
}));
jest.mock('expo-file-system', () => ({ File: jest.fn() }));

const manipulate = ImageManipulator.manipulate as jest.Mock;
const MockFile = File as unknown as jest.Mock;

const photo: PickedFile = {
  uri: 'file:///camera/IMG_0001.PNG',
  name: 'IMG_0001.PNG',
  mimeType: 'image/png',
  size: 8_000_000,
};
const allTypes = ['application/pdf', 'image/jpeg', 'image/png'];

/** Wires the manipulator to "save" a JPEG of the given size. */
function compressesTo(size: number) {
  const image = {
    saveAsync: jest
      .fn()
      .mockResolvedValue({ uri: 'file:///cache/out.jpg', width: 2048, height: 1536 }),
    release: jest.fn(),
  };
  const context = { renderAsync: jest.fn().mockResolvedValue(image), release: jest.fn() };
  manipulate.mockReturnValue(context);
  MockFile.mockImplementation(() => ({ size }));
  return { image, context };
}

beforeEach(() => jest.clearAllMocks());

describe('toJpegName', () => {
  it.each([
    ['IMG_0001.PNG', 'IMG_0001.jpg'],
    ['id.front.jpeg', 'id.front.jpg'],
    ['scan', 'scan.jpg'],
    ['.png', 'photo.jpg'],
  ])('%s → %s', (name, expected) => {
    expect(toJpegName(name)).toBe(expected);
  });
});

describe('canCompress', () => {
  it('compresses JPEG and PNG when JPEG is accepted', () => {
    expect(canCompress('image/png', allTypes)).toBe(true);
    expect(canCompress('image/jpeg', ['image/jpeg'])).toBe(true);
  });

  it('falls back to the default types when a requirement lists none', () => {
    expect(canCompress('image/png', [])).toBe(true);
  });

  it('leaves PDFs alone', () => {
    expect(canCompress('application/pdf', allTypes)).toBe(false);
  });

  it('keeps a PNG when only PNG is accepted', () => {
    expect(canCompress('image/png', ['application/pdf', 'image/png'])).toBe(false);
  });
});

describe('compressImage', () => {
  it('downscales and re-encodes as JPEG', async () => {
    const { image, context } = compressesTo(900_000);

    await expect(compressImage(photo, allTypes)).resolves.toEqual({
      uri: 'file:///cache/out.jpg',
      name: 'IMG_0001.jpg',
      mimeType: 'image/jpeg',
      size: 900_000,
    });
    expect(manipulate).toHaveBeenCalledWith(photo.uri, {
      maxWidth: MAX_IMAGE_EDGE,
      maxHeight: MAX_IMAGE_EDGE,
    });
    expect(image.saveAsync).toHaveBeenCalledWith({
      compress: IMAGE_QUALITY,
      format: SaveFormat.JPEG,
    });
    expect(image.release).toHaveBeenCalled();
    expect(context.release).toHaveBeenCalled();
  });

  it('keeps the original when compressing would not make it smaller', async () => {
    compressesTo(photo.size + 1);
    await expect(compressImage(photo, allTypes)).resolves.toBe(photo);
  });

  it('keeps the original when the manipulator fails', async () => {
    const { context } = compressesTo(1);
    context.renderAsync.mockRejectedValue(new Error('decode failed'));

    await expect(compressImage(photo, allTypes)).resolves.toBe(photo);
    expect(context.release).toHaveBeenCalled();
  });

  it('does not touch files it cannot compress', async () => {
    const pdf = { ...photo, name: 'id.pdf', mimeType: 'application/pdf' };
    await expect(compressImage(pdf, allTypes)).resolves.toBe(pdf);
    expect(manipulate).not.toHaveBeenCalled();
  });
});

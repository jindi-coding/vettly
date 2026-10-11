import Image from "next/image";

import type { Photo as PhotoData } from "@/features/marketing/data/photos";
import { cn } from "@/lib/utils";

export type PhotoProps = {
  photo: PhotoData;
  /** The `sizes` attribute. Say how wide the placement really is. */
  sizes: string;
  /** Loads eagerly and with priority. Only for the first screen. */
  priority?: boolean;
  /** Skip the page's green-grey unifying tone. */
  raw?: boolean;
  className?: string;
  imageClassName?: string;
};

/**
 * A photograph placed on the page. Always `next/image`, always with a real
 * `sizes`, so a 1800px source never gets sent whole to a phone.
 */
export function Photo({ photo, sizes, priority, raw, className, imageClassName }: PhotoProps) {
  return (
    <span className={cn("vt-photo relative", !raw && "vt-photo--tone", className)}>
      <Image
        alt={photo.alt}
        className={imageClassName}
        height={photo.height}
        priority={priority}
        sizes={sizes}
        src={photo.src}
        width={photo.width}
      />
    </span>
  );
}

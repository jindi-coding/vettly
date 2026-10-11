import { useState } from "react";
import { Download, FileText, Maximize2, Minimize2, X } from "lucide-react";
import { Button } from "@/components/ui/button";
import { cn } from "@/lib/utils";

type FileViewerProps = {
  /** Base64-encoded file content (with or without a data: URL prefix). Ignored when `url` is provided. */
  base64?: string;
  /**
   * A plain, already-fetchable URL for the file (e.g. a short-lived SAS download URL). Takes priority over
   * `base64` — use this for documents stored outside the database (Azure Blob Storage) whose bytes are never
   * inlined into the API response.
   */
  url?: string;
  contentType: string;
  fileName?: string;
  className?: string;
};

function buildDataUrl(base64: string, contentType: string) {
  if (base64.startsWith("data:")) return base64;
  return `data:${contentType};base64,${base64}`;
}

function isImage(contentType: string) {
  return contentType.startsWith("image/");
}

function isPdf(contentType: string) {
  return contentType === "application/pdf";
}

export function FileViewer({ base64, url, contentType, fileName, className }: FileViewerProps) {
  const [isFullscreen, setIsFullscreen] = useState(false);
  const dataUrl = url ?? buildDataUrl(base64 ?? "", contentType);

  const handleDownload = () => {
    const link = document.createElement("a");
    link.href = dataUrl;
    link.download = fileName ?? "document";
    link.click();
  };

  const toolbar = (
    <div className="flex items-center justify-between gap-2 border-b bg-muted/30 px-3 py-2">
      <span className="truncate text-xs text-muted-foreground">{fileName ?? contentType}</span>
      <div className="flex shrink-0 gap-1">
        <Button
          onClick={handleDownload}
          size="sm"
          type="button"
          variant="ghost"
          className="h-7 px-2 text-xs"
        >
          <Download className="h-3.5 w-3.5" aria-hidden="true" />
          Download
        </Button>
        <Button
          onClick={() => setIsFullscreen((v) => !v)}
          size="sm"
          type="button"
          variant="ghost"
          className="h-7 px-2"
          aria-label={isFullscreen ? "Exit fullscreen" : "Fullscreen"}
        >
          {isFullscreen ? (
            <Minimize2 className="h-3.5 w-3.5" aria-hidden="true" />
          ) : (
            <Maximize2 className="h-3.5 w-3.5" aria-hidden="true" />
          )}
        </Button>
      </div>
    </div>
  );

  const viewer = (() => {
    if (isImage(contentType)) {
      return (
        <div className="bg-checkerboard flex flex-1 items-center justify-center overflow-auto p-2">
          {/* eslint-disable-next-line @next/next/no-img-element */}
          <img
            alt={fileName ?? "Uploaded file"}
            className="max-h-full max-w-full rounded object-contain"
            src={dataUrl}
          />
        </div>
      );
    }

    if (isPdf(contentType)) {
      return (
        <iframe
          className="w-full flex-1 border-0"
          src={dataUrl}
          title={fileName ?? "PDF document"}
        />
      );
    }

    return (
      <div className="flex flex-1 flex-col items-center justify-center gap-3 p-8 text-center text-sm text-muted-foreground">
        <FileText className="h-10 w-10" aria-hidden="true" />
        <p>Preview is not available for this file type ({contentType}).</p>
        <Button onClick={handleDownload} size="sm" type="button" variant="outline">
          <Download className="h-4 w-4" aria-hidden="true" />
          Download to view
        </Button>
      </div>
    );
  })();

  if (isFullscreen) {
    return (
      <div className="fixed inset-0 z-50 flex flex-col bg-background">
        <div className="flex items-center justify-between gap-2 border-b bg-muted/30 px-3 py-2">
          <span className="truncate text-xs text-muted-foreground">{fileName ?? contentType}</span>
          <div className="flex shrink-0 gap-1">
            <Button
              onClick={handleDownload}
              size="sm"
              type="button"
              variant="ghost"
              className="h-7 px-2 text-xs"
            >
              <Download className="h-3.5 w-3.5" aria-hidden="true" />
              Download
            </Button>
            <Button
              onClick={() => setIsFullscreen(false)}
              size="sm"
              type="button"
              variant="ghost"
              className="h-7 px-2"
              aria-label="Close fullscreen"
            >
              <X className="h-3.5 w-3.5" aria-hidden="true" />
            </Button>
          </div>
        </div>
        {viewer}
      </div>
    );
  }

  return (
    <div className={cn("flex flex-col overflow-hidden rounded-md border", className)}>
      {toolbar}
      <div className="flex min-h-72 flex-col">{viewer}</div>
    </div>
  );
}

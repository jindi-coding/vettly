import { AlertCircle, Camera, X } from "lucide-react";
import { useCallback, useEffect, useRef, useState } from "react";

import { Button } from "@/components/ui/button";

type Props = {
  open: boolean;
  onClose: () => void;
  onCaptured: (previewDataUrl: string) => void;
};

export function SelfieCaptureModal({ open, onClose, onCaptured }: Props) {
  const videoRef = useRef<HTMLVideoElement>(null);
  const canvasRef = useRef<HTMLCanvasElement>(null);
  const streamRef = useRef<MediaStream | null>(null);
  const [cameraError, setCameraError] = useState<string | null>(null);
  const [isVideoReady, setIsVideoReady] = useState(false);

  const stopCamera = useCallback(() => {
    if (streamRef.current) {
      for (const track of streamRef.current.getTracks()) {
        track.stop();
      }
      streamRef.current = null;
    }
  }, []);

  const startCamera = useCallback(async () => {
    try {
      const stream = await navigator.mediaDevices.getUserMedia({
        video: { facingMode: "user", width: { ideal: 640 }, height: { ideal: 480 } },
        audio: false
      });
      setCameraError(null);
      setIsVideoReady(false);
      streamRef.current = stream;
      if (videoRef.current) {
        videoRef.current.srcObject = stream;
        void videoRef.current.play().catch(() => undefined);
      }
    } catch {
      setCameraError(
        "Camera access was denied or unavailable. Please allow camera access in your browser settings and try again."
      );
    }
  }, []);

  useEffect(() => {
    if (!open) {
      stopCamera();
      return;
    }
    const cameraStartTimer = window.setTimeout(() => {
      void startCamera();
    }, 0);
    return () => {
      window.clearTimeout(cameraStartTimer);
      stopCamera();
    };
  }, [open, startCamera, stopCamera]);

  const handleCapture = () => {
    const video = videoRef.current;
    const canvas = canvasRef.current;
    if (!video || !canvas || !isVideoReady) return;
    try {
      canvas.width = video.videoWidth || 640;
      canvas.height = video.videoHeight || 480;
      const ctx = canvas.getContext("2d");
      if (!ctx) {
        setCameraError("Failed to capture photo. Please try again.");
        return;
      }
      ctx.drawImage(video, 0, 0);
      const dataUrl = canvas.toDataURL("image/jpeg", 0.9);
      if (!dataUrl || dataUrl === "data:,") {
        setCameraError("Failed to capture photo. Please try again.");
        return;
      }
      stopCamera();
      setIsVideoReady(false);
      onCaptured(dataUrl);
    } catch {
      setCameraError("Failed to capture photo. Please try again.");
    }
  };

  const handleClose = () => {
    stopCamera();
    setIsVideoReady(false);
    onClose();
  };

  if (!open) return null;

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/70 p-4">
      <div className="w-full max-w-md rounded-xl bg-card shadow-xl">
        <div className="flex items-center justify-between border-b px-5 py-4">
          <div className="flex items-center gap-2">
            <Camera className="h-4 w-4 text-primary" aria-hidden="true" />
            <h3 className="font-semibold">Take a selfie</h3>
          </div>
          <button
            onClick={handleClose}
            className="rounded-md p-1 text-muted-foreground hover:bg-muted/50"
            aria-label="Close"
          >
            <X className="h-4 w-4" aria-hidden="true" />
          </button>
        </div>

        <div className="space-y-4 p-5">
          <canvas ref={canvasRef} className="hidden" />

          {cameraError ? (
            <div className="flex items-start gap-2 rounded-md border border-destructive/30 bg-destructive/5 p-3 text-sm text-destructive">
              <AlertCircle className="mt-0.5 h-4 w-4 shrink-0" aria-hidden="true" />
              <p>{cameraError}</p>
            </div>
          ) : (
            <div className="relative aspect-[4/3] overflow-hidden rounded-lg bg-black">
              <video
                ref={videoRef}
                autoPlay
                playsInline
                muted
                onCanPlay={() => setIsVideoReady(true)}
                className="h-full w-full object-cover [transform:scaleX(-1)]"
              />
              {!isVideoReady && (
                <div className="absolute inset-0 flex items-center justify-center bg-black/60">
                  <p className="text-sm text-white/80">Starting camera…</p>
                </div>
              )}
            </div>
          )}

          <p className="text-center text-sm text-muted-foreground">
            Position your face clearly in the centre of the frame, then capture.
          </p>
          <div className="flex justify-end gap-2">
            <Button variant="outline" onClick={handleClose}>
              Cancel
            </Button>
            <Button onClick={handleCapture} disabled={Boolean(cameraError) || !isVideoReady}>
              <Camera className="h-4 w-4" aria-hidden="true" />
              {isVideoReady ? "Capture" : "Starting…"}
            </Button>
          </div>
        </div>
      </div>
    </div>
  );
}

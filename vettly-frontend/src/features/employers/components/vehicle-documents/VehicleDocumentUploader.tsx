import { useRef, useState } from "react";
import { Upload } from "lucide-react";

import { Button } from "@/components/ui/button";
import { env } from "@/config/env";
import type {
  VehicleDocumentConfig,
  UploadProgress
} from "@/features/employers/types/vehicleDocument.types";
import { baseApi } from "@/services/api/baseApi";
import { useAppDispatch, useAppSelector } from "@/store/hooks";
import type { ApiResponse } from "@/types/api";

interface Props {
  vehicleId: number;
  config: VehicleDocumentConfig;
  onSuccess: () => void;
}

function parseErrorMessage(responseText: string): string {
  try {
    const body = JSON.parse(responseText) as Record<string, unknown>;
    return String(
      body.message ?? body.Message ?? body.title ?? body.Title ?? "Upload failed. Please try again."
    );
  } catch {
    return "Upload failed. Please try again.";
  }
}

function requestJson<TData = void>(
  method: "GET" | "POST",
  url: string,
  accessToken: string,
  body?: unknown
) {
  return new Promise<TData>((resolve, reject) => {
    const request = new XMLHttpRequest();
    request.open(method, url);
    request.setRequestHeader("authorization", `Bearer ${accessToken}`);
    request.setRequestHeader("accept", "application/json");

    if (body !== undefined) {
      request.setRequestHeader("content-type", "application/json");
    }

    request.onload = () => {
      if (request.status >= 200 && request.status < 300) {
        const response = request.responseText
          ? (JSON.parse(request.responseText) as ApiResponse<TData>)
          : undefined;
        resolve(response ? response.data : (undefined as TData));
        return;
      }

      reject(new Error(parseErrorMessage(request.responseText)));
    };

    request.onerror = () => reject(new Error("Network error. Please try again."));
    request.send(body === undefined ? undefined : JSON.stringify(body));
  });
}

function putFileToBlob({
  file,
  uploadUrl,
  onProgress
}: {
  file: File;
  uploadUrl: string;
  onProgress: (percent: number) => void;
}) {
  return new Promise<void>((resolve, reject) => {
    const request = new XMLHttpRequest();
    request.open("PUT", uploadUrl);
    request.setRequestHeader("x-ms-blob-type", "BlockBlob");
    request.setRequestHeader("Content-Type", file.type);

    request.upload.onprogress = (event) => {
      if (event.lengthComputable) {
        onProgress(Math.round((event.loaded / event.total) * 100));
      }
    };

    request.onload = () => {
      if (request.status >= 200 && request.status < 300) {
        resolve();
        return;
      }

      reject(new Error("Upload to storage failed. Please try again."));
    };

    request.onerror = () => reject(new Error("Network error. Please try again."));
    request.send(file);
  });
}

export function VehicleDocumentUploader({ vehicleId, config, onSuccess }: Props) {
  const dispatch = useAppDispatch();
  const accessToken = useAppSelector((state) => state.auth.accessToken);
  const inputRef = useRef<HTMLInputElement>(null);
  const lastFileRef = useRef<File | null>(null);
  const [progress, setProgress] = useState<UploadProgress>({
    documentType: config.apiValue,
    percent: 0,
    status: "idle"
  });
  const [isDragOver, setIsDragOver] = useState(false);

  const uploadFile = async (file: File) => {
    lastFileRef.current = file;
    setProgress({ documentType: config.apiValue, percent: 0, status: "uploading" });

    try {
      if (!accessToken) {
        throw new Error("You must be signed in to upload a document.");
      }

      // Step 1: ask the API for a short-lived SAS URL and create the pending document record.
      const uploadUrlResponse = await requestJson<{
        documentId: number;
        blobName: string;
        uploadUrl: string;
        expiresAt: string;
      }>(
        "POST",
        `${env.NEXT_PUBLIC_API_BASE_URL}/vehicle/${vehicleId}/documents/upload-url`,
        accessToken,
        {
          documentType: config.apiValue,
          fileName: file.name,
          contentType: file.type,
          fileSize: file.size
        }
      );

      // Step 2: PUT the file bytes straight to Azure Blob Storage using the SAS URL (no auth header).
      await putFileToBlob({
        file,
        uploadUrl: uploadUrlResponse.uploadUrl,
        onProgress: (percent) => setProgress((p) => ({ ...p, percent }))
      });

      // Step 3: tell the API the upload finished so it can verify the blob and mark it uploaded.
      await requestJson(
        "POST",
        `${env.NEXT_PUBLIC_API_BASE_URL}/vehicle/${vehicleId}/documents/${uploadUrlResponse.documentId}/complete`,
        accessToken
      );

      if (inputRef.current) inputRef.current.value = "";
      setProgress((p) => ({ ...p, percent: 100, status: "success" }));
      dispatch(baseApi.util.invalidateTags([{ type: "VehicleDoc", id: vehicleId }, "Vehicle"]));
      setTimeout(() => {
        setProgress({ documentType: config.apiValue, percent: 0, status: "idle" });
        onSuccess();
      }, 1200);
    } catch (error) {
      if (inputRef.current) inputRef.current.value = "";
      const errorMessage =
        error instanceof Error ? error.message : "Upload failed. Please try again.";
      setProgress((p) => ({ ...p, status: "error", errorMessage }));
    }
  };

  const handleFiles = (files: FileList | null) => {
    if (!files || files.length === 0) return;
    const file = files[0];
    if (file) void uploadFile(file);
  };

  const handleDrop = (event: React.DragEvent<HTMLDivElement>) => {
    event.preventDefault();
    setIsDragOver(false);
    handleFiles(event.dataTransfer.files);
  };

  const isUploading = progress.status === "uploading";

  return (
    <div className="space-y-2">
      <div
        className={[
          "rounded-md border-2 border-dashed p-4 text-center transition-colors",
          isDragOver
            ? "border-primary bg-primary/5"
            : "border-muted-foreground/20 hover:border-muted-foreground/40",
          isUploading ? "pointer-events-none opacity-60" : "cursor-pointer"
        ].join(" ")}
        role="button"
        tabIndex={0}
        aria-label={`Upload ${config.label}`}
        onClick={() => inputRef.current?.click()}
        onKeyDown={(e) => {
          if (e.key === "Enter" || e.key === " ") inputRef.current?.click();
        }}
        onDrop={handleDrop}
        onDragOver={(e) => {
          e.preventDefault();
          setIsDragOver(true);
        }}
        onDragLeave={() => setIsDragOver(false)}
      >
        <Upload className="mx-auto mb-2 h-5 w-5 text-muted-foreground" aria-hidden="true" />
        <p className="text-sm text-muted-foreground">
          Drop a file here or{" "}
          <button
            type="button"
            className="font-medium text-primary underline-offset-2 hover:underline disabled:opacity-50"
            onClick={(e) => {
              e.stopPropagation();
              inputRef.current?.click();
            }}
            disabled={isUploading}
          >
            browse
          </button>
        </p>
        <p className="mt-1 text-xs text-muted-foreground/70">
          {config.acceptedTypes
            .map((t) => t.split("/")[1])
            .join(", ")
            .toUpperCase()}
        </p>
      </div>

      <input
        ref={inputRef}
        type="file"
        accept={config.acceptedTypes.join(",")}
        multiple={config.allowMultiple}
        className="hidden"
        onChange={(e) => handleFiles(e.target.files)}
      />

      {progress.status === "uploading" ? (
        <div className="space-y-1">
          <div className="h-1.5 w-full overflow-hidden rounded-full bg-muted">
            <div
              className="h-full rounded-full bg-primary transition-all"
              style={{ width: `${progress.percent}%` }}
            />
          </div>
          <p className="text-xs text-muted-foreground">{progress.percent}% uploaded</p>
        </div>
      ) : null}

      {progress.status === "success" ? (
        <p className="text-xs font-medium text-teal-600">Uploaded successfully</p>
      ) : null}

      {progress.status === "error" ? (
        <div className="flex items-center gap-2">
          <p className="text-xs text-destructive">{progress.errorMessage}</p>
          <Button
            type="button"
            size="sm"
            variant="outline"
            className="h-6 px-2 text-xs"
            onClick={() => {
              if (lastFileRef.current) {
                void uploadFile(lastFileRef.current);
              } else {
                inputRef.current?.click();
              }
            }}
          >
            Retry
          </Button>
        </div>
      ) : null}
    </div>
  );
}

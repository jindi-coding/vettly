import { useRef, useState } from "react";
import { Upload } from "lucide-react";

import { uploadCertification } from "@/features/workers/api/technicalCapabilityApi";
import { useAppSelector } from "@/store/hooks";

export interface UploaderConfig {
  key: string;
  occupationSlug: string;
  label: string;
  acceptedTypes: string[];
}

interface Props {
  config: UploaderConfig;
  onSuccess: () => void;
}

type UploadState = "idle" | "uploading" | "success" | "error";

export function CertificationUploader({ config, onSuccess }: Props) {
  const accessToken = useAppSelector((s) => s.auth.accessToken);
  const inputRef = useRef<HTMLInputElement>(null);
  const [state, setState] = useState<UploadState>("idle");
  const [percent, setPercent] = useState(0);
  const [errorMsg, setErrorMsg] = useState("");
  const [isDragOver, setIsDragOver] = useState(false);

  const startUpload = async (file: File) => {
    setState("uploading");
    setPercent(0);
    setErrorMsg("");
    try {
      await uploadCertification(config.key, config.occupationSlug, file, accessToken, setPercent);
      setState("success");
      onSuccess();
    } catch (err) {
      setState("error");
      setErrorMsg(err instanceof Error ? err.message : "Upload failed.");
    }
  };

  const handleFiles = (files: FileList | null) => {
    const file = files?.[0];
    if (file) void startUpload(file);
  };

  const isUploading = state === "uploading";

  if (state === "success") {
    return (
      <div className="rounded-md border border-emerald-100 bg-emerald-50 p-4 text-sm text-emerald-700">
        <p className="font-medium">Uploaded — pending review</p>
      </div>
    );
  }

  return (
    <div className="space-y-2">
      <div
        role="button"
        tabIndex={0}
        aria-label={`Upload ${config.label}`}
        className={[
          "rounded-md border-2 border-dashed p-4 text-center transition-colors",
          isDragOver
            ? "border-primary bg-primary/5"
            : "border-muted-foreground/20 hover:border-muted-foreground/40",
          isUploading ? "pointer-events-none opacity-60" : "cursor-pointer"
        ].join(" ")}
        onClick={() => inputRef.current?.click()}
        onKeyDown={(e) => {
          if (e.key === "Enter" || e.key === " ") inputRef.current?.click();
        }}
        onDrop={(e) => {
          e.preventDefault();
          setIsDragOver(false);
          handleFiles(e.dataTransfer.files);
        }}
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
            disabled={isUploading}
            onClick={(e) => {
              e.stopPropagation();
              inputRef.current?.click();
            }}
          >
            browse
          </button>
        </p>
        <p className="mt-1 text-xs text-muted-foreground/60">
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
        className="hidden"
        onChange={(e) => handleFiles(e.target.files)}
      />

      {state === "uploading" ? (
        <div className="space-y-1">
          <div className="h-1.5 w-full overflow-hidden rounded-full bg-muted">
            <div
              className="h-full rounded-full bg-primary transition-all"
              style={{ width: `${percent}%` }}
            />
          </div>
          <p className="text-xs text-muted-foreground">{percent}% uploaded</p>
        </div>
      ) : null}
      {state === "error" ? <p className="text-xs text-destructive">{errorMsg}</p> : null}
    </div>
  );
}

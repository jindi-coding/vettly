import { useMemo, useRef, useState } from "react";
import Link from "next/link";
import { Eye, FileText, Trash2, Upload } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import { env } from "@/config/env";
import {
  useDeleteEmployerDocumentMutation,
  useGetEmployerDocumentsQuery,
  useLazyGetEmployerDocumentDownloadUrlQuery
} from "@/features/employers/api/employerDocumentsApi";
import type {
  EmployerDocument,
  EmployerDocumentConfig
} from "@/features/employers/types/employerDocument.types";
import {
  getVerificationStatusMeta,
  VerificationStatusBadge
} from "@/features/verification/components/verificationUi";
import { baseApi } from "@/services/api/baseApi";
import { useAppDispatch, useAppSelector } from "@/store/hooks";
import { cn } from "@/lib/utils";
import type { ApiResponse } from "@/types/api";

type UploadUrlResponse = {
  documentId: number;
  blobName: string;
  uploadUrl: string;
  expiresAt: string;
};

function requestJson<TData>(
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
        const response = JSON.parse(request.responseText) as ApiResponse<TData>;
        resolve(response.data);
        return;
      }

      reject(getUploadErrorMessage(request.responseText));
    };

    request.onerror = () => reject("Network error. Please try again.");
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
  onProgress: (progress: number) => void;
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

      reject("Upload to storage failed. Please try again.");
    };

    request.onerror = () => reject("Upload failed. Check your connection and try again.");
    request.send(file);
  });
}

async function uploadEmployerDocument({
  accessToken,
  documentType,
  file,
  onProgress
}: {
  accessToken: string;
  documentType: string;
  file: File;
  onProgress: (progress: number) => void;
}) {
  const uploadUrlResponse = await requestJson<UploadUrlResponse>(
    "POST",
    `${env.NEXT_PUBLIC_API_BASE_URL}/employers/documents/upload-url`,
    accessToken,
    {
      documentType: Number(documentType),
      fileName: file.name,
      contentType: file.type,
      fileSize: file.size
    }
  );

  await putFileToBlob({ file, uploadUrl: uploadUrlResponse.uploadUrl, onProgress });

  return requestJson<EmployerDocument>(
    "POST",
    `${env.NEXT_PUBLIC_API_BASE_URL}/employers/documents/${uploadUrlResponse.documentId}/complete`,
    accessToken
  );
}

const DOCUMENT_CONFIGS: EmployerDocumentConfig[] = [
  {
    key: "company-registration",
    apiValue: "0",
    label: "Company registration certificate",
    description: "Upload the CIPC registration document for the company.",
    required: true
  },
  {
    key: "proof-of-address",
    apiValue: "1",
    label: "Proof of address",
    description: "Upload a recent company operating or registered address document.",
    required: true
  },
  {
    key: "tax-clearance",
    apiValue: "2",
    label: "Tax clearance",
    description: "Upload a tax clearance certificate if available.",
    required: false
  }
];

type UploadState = {
  documentType: string;
  percent: number;
  status: "idle" | "uploading" | "success" | "error";
  errorMessage?: string;
};

export default function EmployerDocumentsPage() {
  return (
    <RequireAuth roles={["employer"]}>
      <EmployerDocumentsContent />
    </RequireAuth>
  );
}

function EmployerDocumentsContent() {
  const documentsQuery = useGetEmployerDocumentsQuery();
  const documentsByType = useMemo(
    () => buildLatestDocumentMap(documentsQuery.data ?? []),
    [documentsQuery.data]
  );

  if (documentsQuery.isLoading) {
    return (
      <DashboardLayout
        title="Company documents"
        description="Upload company documents for employer verification."
      >
        <LoadingState label="Loading company documents" />
      </DashboardLayout>
    );
  }

  if (documentsQuery.isError) {
    return (
      <DashboardLayout
        title="Company documents"
        description="Upload company documents for employer verification."
      >
        <ErrorState
          description="Unable to load company documents."
          onRetry={() => void documentsQuery.refetch()}
        />
      </DashboardLayout>
    );
  }

  const uploadedRequiredCount = DOCUMENT_CONFIGS.filter(
    (config) => config.required && documentsByType[config.apiValue]
  ).length;
  const requiredCount = DOCUMENT_CONFIGS.filter((config) => config.required).length;

  return (
    <DashboardLayout
      title="Company documents"
      description="Upload company documents for employer verification."
    >
      <div className="space-y-5">
        <section className="rounded-md border bg-card p-5">
          <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
            <div>
              <h2 className="text-base font-semibold">Business verification documents</h2>
              <p className="mt-1 text-sm text-muted-foreground">
                Upload PDF, JPEG, or PNG files. Submitted documents move into review automatically.
              </p>
            </div>
            <div className="flex flex-wrap items-center gap-2">
              <span className="rounded-md bg-primary/10 px-3 py-1 text-xs font-medium text-primary">
                {uploadedRequiredCount}/{requiredCount} required uploaded
              </span>
              <Button asChild size="sm" variant="outline">
                <Link href="/employer/verification">Back to verification</Link>
              </Button>
            </div>
          </div>
        </section>

        <div className="grid gap-4">
          {DOCUMENT_CONFIGS.map((config) => (
            <EmployerDocumentUploadCard
              config={config}
              document={documentsByType[config.apiValue]}
              key={config.key}
              onUploaded={() => void documentsQuery.refetch()}
            />
          ))}
        </div>
      </div>
    </DashboardLayout>
  );
}

function EmployerDocumentUploadCard({
  config,
  document,
  onUploaded
}: {
  config: EmployerDocumentConfig;
  document?: EmployerDocument;
  onUploaded: () => void;
}) {
  const dispatch = useAppDispatch();
  const accessToken = useAppSelector((state) => state.auth.accessToken);
  const { showToast } = useToast();
  const inputRef = useRef<HTMLInputElement>(null);
  const lastFileRef = useRef<File | null>(null);
  const [deleteDocument, deleteState] = useDeleteEmployerDocumentMutation();
  const [fetchDownloadUrl, downloadUrlState] = useLazyGetEmployerDocumentDownloadUrlQuery();
  const [uploadState, setUploadState] = useState<UploadState>({
    documentType: config.apiValue,
    percent: 0,
    status: "idle"
  });
  const [isDragOver, setIsDragOver] = useState(false);
  const statusMeta = getVerificationStatusMeta(document?.status);
  const isUploading = uploadState.status === "uploading";
  const isViewable = Boolean(document) && document?.uploadStatus === "Uploaded";

  const uploadFile = async (file: File) => {
    lastFileRef.current = file;
    setUploadState({ documentType: config.apiValue, percent: 0, status: "uploading" });

    if (!accessToken) {
      setUploadState({
        documentType: config.apiValue,
        percent: 0,
        status: "error",
        errorMessage: "Sign in again before uploading."
      });
      return;
    }

    try {
      await uploadEmployerDocument({
        accessToken,
        documentType: config.apiValue,
        file,
        onProgress: (percent) => setUploadState((state) => ({ ...state, percent }))
      });

      if (inputRef.current) inputRef.current.value = "";
      setUploadState((state) => ({ ...state, percent: 100, status: "success" }));
      dispatch(baseApi.util.invalidateTags(["Document", "Verification"]));
      showToast({
        title: "Document uploaded",
        description: `${config.label} was submitted for review.`,
        variant: "success"
      });
      setTimeout(() => {
        setUploadState({ documentType: config.apiValue, percent: 0, status: "idle" });
        onUploaded();
      }, 900);
    } catch (error) {
      if (inputRef.current) inputRef.current.value = "";
      const errorMessage = typeof error === "string" ? error : "Upload failed. Please try again.";
      setUploadState((state) => ({ ...state, status: "error", errorMessage }));
    }
  };

  const handleFiles = (files: FileList | null) => {
    const file = files?.[0];
    if (file) void uploadFile(file);
  };

  const handleDelete = async () => {
    if (!document) return;

    try {
      await deleteDocument(document.id).unwrap();
      showToast({
        title: "Document removed",
        description: `${config.label} was removed.`,
        variant: "success"
      });
    } catch {
      showToast({
        title: "Delete failed",
        description: "Unable to remove this document.",
        variant: "error"
      });
    }
  };

  const handleView = async () => {
    if (!document) return;

    try {
      const result = await fetchDownloadUrl(document.id).unwrap();
      window.open(result.downloadUrl, "_blank", "noopener,noreferrer");
    } catch {
      showToast({
        title: "Unable to open document",
        description: "Please try again in a moment.",
        variant: "error"
      });
    }
  };

  return (
    <section className="rounded-md border bg-card p-5">
      <div className="grid gap-4 lg:grid-cols-[minmax(0,1fr)_360px]">
        <div className="min-w-0">
          <div className="flex flex-wrap items-center gap-2">
            <h3 className="text-sm font-semibold">{config.label}</h3>
            <span
              className={cn(
                "rounded-md px-2 py-0.5 text-xs font-medium",
                config.required ? "bg-primary/10 text-primary" : "bg-muted text-muted-foreground"
              )}
            >
              {config.required ? "Required" : "Optional"}
            </span>
          </div>
          <p className="mt-1 text-sm text-muted-foreground">{config.description}</p>

          {document ? (
            <div className="mt-4 rounded-md border bg-background p-3">
              <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
                <div className="min-w-0">
                  <div className="flex items-center gap-2">
                    <FileText className="h-4 w-4 shrink-0 text-primary" aria-hidden="true" />
                    <p className="truncate text-sm font-medium">{document.fileName}</p>
                  </div>
                  <p className="mt-1 text-xs text-muted-foreground">
                    Uploaded {formatDate(document.uploadedAt)}
                    {document.size ? ` - ${formatSize(document.size)}` : ""}
                  </p>
                  {document.rejectionReason ? (
                    <p className="mt-2 text-xs text-destructive">{document.rejectionReason}</p>
                  ) : null}
                </div>
                <div className="flex shrink-0 items-center gap-2">
                  <VerificationStatusBadge status={document.status} label={statusMeta.label} />
                  {isViewable ? (
                    <Button
                      aria-label={`View ${config.label}`}
                      disabled={downloadUrlState.isFetching}
                      onClick={() => void handleView()}
                      size="sm"
                      type="button"
                      variant="outline"
                    >
                      <Eye className="h-4 w-4" aria-hidden="true" />
                    </Button>
                  ) : null}
                  <Button
                    aria-label={`Remove ${config.label}`}
                    disabled={deleteState.isLoading}
                    onClick={() => void handleDelete()}
                    size="sm"
                    type="button"
                    variant="outline"
                  >
                    <Trash2 className="h-4 w-4" aria-hidden="true" />
                  </Button>
                </div>
              </div>
            </div>
          ) : null}
        </div>

        <div className="space-y-2">
          <div
            aria-label={`Upload ${config.label}`}
            className={cn(
              "rounded-md border-2 border-dashed p-4 text-center transition-colors",
              isDragOver
                ? "border-primary bg-primary/5"
                : "border-muted-foreground/20 hover:border-muted-foreground/40",
              isUploading ? "pointer-events-none opacity-60" : "cursor-pointer"
            )}
            onClick={() => inputRef.current?.click()}
            onDragLeave={() => setIsDragOver(false)}
            onDragOver={(event) => {
              event.preventDefault();
              setIsDragOver(true);
            }}
            onDrop={(event) => {
              event.preventDefault();
              setIsDragOver(false);
              handleFiles(event.dataTransfer.files);
            }}
            onKeyDown={(event) => {
              if (event.key === "Enter" || event.key === " ") inputRef.current?.click();
            }}
            role="button"
            tabIndex={0}
          >
            <Upload className="mx-auto mb-2 h-5 w-5 text-muted-foreground" aria-hidden="true" />
            <p className="text-sm text-muted-foreground">
              Drop a file here or <span className="font-medium text-primary">browse</span>
            </p>
            <p className="mt-1 text-xs text-muted-foreground/70">PDF, JPG, PNG</p>
          </div>

          <input
            accept="application/pdf,image/jpeg,image/png"
            className="hidden"
            onChange={(event) => handleFiles(event.target.files)}
            ref={inputRef}
            type="file"
          />

          {uploadState.status === "uploading" ? (
            <div className="space-y-1">
              <div className="h-1.5 overflow-hidden rounded-full bg-muted">
                <div
                  className="h-full rounded-full bg-primary transition-all"
                  style={{ width: `${uploadState.percent}%` }}
                />
              </div>
              <p className="text-xs text-muted-foreground">{uploadState.percent}% uploaded</p>
            </div>
          ) : null}

          {uploadState.status === "success" ? (
            <p className="text-xs font-medium text-teal-600">Uploaded successfully</p>
          ) : null}

          {uploadState.status === "error" ? (
            <div className="flex items-center gap-2">
              <p className="text-xs text-destructive">{uploadState.errorMessage}</p>
              <Button
                className="h-7 px-2 text-xs"
                onClick={() => {
                  if (lastFileRef.current) void uploadFile(lastFileRef.current);
                  else inputRef.current?.click();
                }}
                size="sm"
                type="button"
                variant="outline"
              >
                Retry
              </Button>
            </div>
          ) : null}
        </div>
      </div>
    </section>
  );
}

function buildLatestDocumentMap(documents: EmployerDocument[]) {
  return documents.reduce<Record<string, EmployerDocument>>((map, document) => {
    const current = map[document.documentType];
    if (
      !current ||
      new Date(document.uploadedAt).getTime() > new Date(current.uploadedAt).getTime()
    ) {
      map[document.documentType] = document;
    }
    return map;
  }, {});
}

function getUploadErrorMessage(responseText: string) {
  try {
    const body = JSON.parse(responseText) as Record<string, unknown>;
    const messages =
      body.validation && typeof body.validation === "object" && "messages" in body.validation
        ? (body.validation as { messages?: unknown }).messages
        : undefined;
    if (Array.isArray(messages) && messages.length) return messages.map(String).join(" ");
    return String(
      body.message ?? body.Message ?? body.title ?? body.Title ?? "Upload failed. Please try again."
    );
  } catch {
    return "Upload failed. Please try again.";
  }
}

function formatDate(value?: string | null) {
  if (!value) return "Not set";
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return value;
  return new Intl.DateTimeFormat("en-ZA", {
    day: "2-digit",
    month: "short",
    year: "numeric"
  }).format(date);
}

function formatSize(bytes: number) {
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${Math.round(bytes / 1024)} KB`;
  return `${(bytes / 1024 / 1024).toFixed(1)} MB`;
}

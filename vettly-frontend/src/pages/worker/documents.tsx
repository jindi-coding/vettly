import { useMemo, useRef, useState } from "react";
import type { ChangeEvent } from "react";
import Link from "next/link";
import {
  AlertTriangle,
  CheckCircle2,
  Clock3,
  Eye,
  EyeOff,
  RotateCcw,
  ShieldCheck,
  Trash2,
  UploadCloud,
  XCircle
} from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import { FileViewer } from "@/components/ui/FileViewer";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { env } from "@/config/env";
import { useAuth } from "@/features/auth/hooks/useAuth";
import {
  useDeleteWorkerDocumentMutation,
  useGetDocumentRequirementsQuery,
  useGetWorkerDocumentsQuery,
  workersApi
} from "@/features/workers/api/workersApi";
import { WorkerOnboardingBackLink } from "@/features/workers/components/WorkerOnboardingBackLink";
import type {
  DocumentRequirementLookup,
  DocumentTypeValue,
  WorkerDocument
} from "@/features/workers/types/worker.types";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { requiresReplacement } from "@/features/workers/utils/reviewStatus";
import { cn } from "@/lib/utils";
import { useAppDispatch } from "@/store/hooks";
import type { ApiResponse } from "@/types/api";

const maxFileSizeBytes = 10 * 1024 * 1024;
const allowedFileTypes = ["application/pdf", "image/jpeg", "image/png", "image/webp"];

const fallbackRequirements: DocumentRequirementLookup[] = [
  { documentType: 0, name: "Identity document", isRequired: true },
  { documentType: 4, name: "Proof of address", isRequired: true },
  { documentType: 3, name: "Police clearance", isRequired: true }
];

function getDefaultExpiryDate() {
  const date = new Date();
  date.setMonth(date.getMonth() + 6);
  return date.toISOString().slice(0, 10);
}
const defaultExpiryDate = getDefaultExpiryDate();

const documentTypeLabels: Record<string, string> = {
  "0": "Identity document",
  Identity: "Identity document",
  "1": "Passport",
  Passport: "Passport",
  "2": "Driver license",
  DriverLicense: "Driver license",
  "3": "Police clearance",
  PoliceClearance: "Police clearance",
  "4": "Proof of address",
  ProofOfAddress: "Proof of address",
  "5": "Qualification",
  Qualification: "Qualification",
  "6": "Vehicle registration",
  VehicleRegistration: "Vehicle registration",
  "7": "Operating license",
  OperatingLicense: "Operating license"
};

type UploadState = {
  progress: number;
  isUploading: boolean;
  error?: string;
};

const documentTypeNameToNumeric: Record<string, string> = {
  Identity: "0",
  Passport: "1",
  DriverLicense: "2",
  PoliceClearance: "3",
  ProofOfAddress: "4",
  Qualification: "5",
  VehicleRegistration: "6",
  OperatingLicense: "7"
};

function normalizeDocumentType(documentType: DocumentTypeValue) {
  const str = String(documentType);
  return documentTypeNameToNumeric[str] ?? str;
}

function getDocumentLabel(documentType: DocumentTypeValue, fallback?: string) {
  return (
    fallback || documentTypeLabels[normalizeDocumentType(documentType)] || String(documentType)
  );
}

function getStatus(document?: WorkerDocument) {
  if (!document) {
    return {
      label: "Missing",
      tone: "missing",
      icon: AlertTriangle
    };
  }

  const status = String(document.status);

  if (status === "2" || status === "Approved") {
    return { label: "Approved", tone: "approved", icon: CheckCircle2 };
  }

  if (status === "3" || status === "Rejected") {
    return { label: "Rejected", tone: "rejected", icon: XCircle };
  }

  if (status === "4" || status === "Expired") {
    return { label: "Expired", tone: "expired", icon: AlertTriangle };
  }

  if (status === "1" || status === "UnderReview" || status === "InReview") {
    return { label: "Pending Review", tone: "pending", icon: Clock3 };
  }

  return { label: "Uploaded", tone: "uploaded", icon: UploadCloud };
}

function getStatusClassName(tone: string) {
  return cn(
    "inline-flex shrink-0 items-center gap-1.5 rounded-md border px-2.5 py-1 text-xs font-medium",
    tone === "approved" && "border-emerald-200 bg-emerald-50 text-emerald-700",
    tone === "pending" && "border-amber-200 bg-amber-50 text-amber-700",
    tone === "uploaded" && "border-cyan-200 bg-cyan-50 text-cyan-700",
    (tone === "rejected" || tone === "expired") && "border-red-200 bg-red-50 text-red-700",
    tone === "missing" && "border-slate-200 bg-slate-50 text-slate-600"
  );
}

function formatDate(value?: string | null) {
  if (!value) {
    return "Not set";
  }

  return new Intl.DateTimeFormat("en-ZA", {
    year: "numeric",
    month: "short",
    day: "numeric"
  }).format(new Date(value));
}

function formatFileSize(size: number) {
  if (size < 1024 * 1024) {
    return `${Math.max(1, Math.round(size / 1024))} KB`;
  }

  return `${(size / (1024 * 1024)).toFixed(1)} MB`;
}

function buildLatestDocumentMap(documents: WorkerDocument[]) {
  const buckets = buildDocumentBuckets(documents);

  return Object.fromEntries(
    Object.entries(buckets).map(([key, documentsForType]) => [
      key,
      documentsForType.find((document) => document.isLatestAttempt !== false) ?? documentsForType[0]
    ])
  );
}

function buildDocumentBuckets(documents: WorkerDocument[]) {
  return documents.reduce<Record<string, WorkerDocument[]>>((map, document) => {
    const key = normalizeDocumentType(document.documentType);
    const current = map[key] ?? [];

    map[key] = [...current, document].sort(
      (left, right) => new Date(right.submittedAt).getTime() - new Date(left.submittedAt).getTime()
    );

    return map;
  }, {});
}

function validateFile(file: File) {
  if (!allowedFileTypes.includes(file.type)) {
    return "Upload a PDF, JPG, PNG, or WEBP file.";
  }

  if (file.size > maxFileSizeBytes) {
    return "File must be 10 MB or smaller.";
  }

  return null;
}

function parseUploadError(responseText: string) {
  try {
    return getApiErrorMessages({ data: JSON.parse(responseText) });
  } catch {
    return ["Upload failed. Please try again."];
  }
}

function normalizeUploadedDocument(document: WorkerDocument) {
  const rawDocument = document as WorkerDocument & Record<string, unknown>;

  return {
    ...document,
    id: (rawDocument.id ?? rawDocument.Id) as number,
    documentType: (rawDocument.documentType ??
      rawDocument.DocumentType) as WorkerDocument["documentType"],
    status: (rawDocument.status ?? rawDocument.Status) as WorkerDocument["status"],
    fileName: (rawDocument.fileName ?? rawDocument.FileName) as string,
    contentType: (rawDocument.contentType ?? rawDocument.ContentType) as string,
    size: (rawDocument.size ?? rawDocument.Size) as number,
    submittedAt: (rawDocument.submittedAt ?? rawDocument.SubmittedAt) as string,
    expiresAt: (rawDocument.expiresAt ?? rawDocument.ExpiresAt) as string | null | undefined,
    reviewedAt: (rawDocument.reviewedAt ?? rawDocument.ReviewedAt) as string | null | undefined,
    reviewedByAdminId: (rawDocument.reviewedByAdminId ?? rawDocument.ReviewedByAdminId) as
      | string
      | null
      | undefined,
    rejectionReason: (rawDocument.rejectionReason ?? rawDocument.RejectionReason) as
      | string
      | null
      | undefined,
    expiryNote: (rawDocument.expiryNote ?? rawDocument.ExpiryNote) as string | null | undefined,
    replacementRequired: Boolean(
      rawDocument.replacementRequired ?? rawDocument.ReplacementRequired ?? false
    ),
    isLatestAttempt: Boolean(rawDocument.isLatestAttempt ?? rawDocument.IsLatestAttempt ?? true),
    fileBase64: (rawDocument.fileBase64 ?? rawDocument.FileBase64) as string | null | undefined
  };
}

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

      reject(parseUploadError(request.responseText));
    };

    request.onerror = () => reject(["Upload failed. Check your connection and try again."]);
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

      reject(["Upload to storage failed. Please try again."]);
    };

    request.onerror = () => reject(["Upload failed. Check your connection and try again."]);
    request.send(file);
  });
}

async function uploadWorkerDocument({
  accessToken,
  documentType,
  expiresAt,
  file,
  onProgress
}: {
  accessToken: string;
  documentType: DocumentTypeValue;
  expiresAt?: string;
  file: File;
  onProgress: (progress: number) => void;
}) {
  const uploadUrlResponse = await requestJson<{
    documentId: number;
    blobName: string;
    uploadUrl: string;
    expiresAt: string;
  }>("POST", `${env.NEXT_PUBLIC_API_BASE_URL}/workers/documents/upload-url`, accessToken, {
    documentType,
    expiresAt,
    fileName: file.name,
    contentType: file.type,
    fileSize: file.size
  });

  await putFileToBlob({ file, uploadUrl: uploadUrlResponse.uploadUrl, onProgress });

  const completedDocument = await requestJson<WorkerDocument>(
    "POST",
    `${env.NEXT_PUBLIC_API_BASE_URL}/workers/documents/${uploadUrlResponse.documentId}/complete`,
    accessToken
  );

  return normalizeUploadedDocument(completedDocument);
}

export default function WorkerDocumentsPage() {
  return (
    <RequireAuth roles={["worker"]}>
      <WorkerDocumentsContent />
    </RequireAuth>
  );
}

function WorkerDocumentsContent() {
  const dispatch = useAppDispatch();
  const { showToast } = useToast();
  const { accessToken } = useAuth();
  const documentsQuery = useGetWorkerDocumentsQuery();
  const requirementsQuery = useGetDocumentRequirementsQuery();
  const [deleteDocument, { isLoading: isDeleting }] = useDeleteWorkerDocumentMutation();
  const [deletingId, setDeletingId] = useState<number | null>(null);
  const [selectedFiles, setSelectedFiles] = useState<Record<string, File | undefined>>({});
  const [expiryDates, setExpiryDates] = useState<Record<string, string>>({});
  const [uploadStates, setUploadStates] = useState<Record<string, UploadState>>({});
  const [previewDocumentIds, setPreviewDocumentIds] = useState<Set<number>>(() => new Set());
  const [dragOverKey, setDragOverKey] = useState<string | null>(null);
  const fileInputRefs = useRef<Record<string, HTMLInputElement | null>>({});

  const requirements = requirementsQuery.data?.length
    ? requirementsQuery.data
    : fallbackRequirements;
  const documentsByType = useMemo(
    () => buildDocumentBuckets(documentsQuery.data ?? []),
    [documentsQuery.data]
  );
  const latestDocumentByType = useMemo(
    () => buildLatestDocumentMap(documentsQuery.data ?? []),
    [documentsQuery.data]
  );
  const uploadedDocuments = documentsQuery.data ?? [];
  const isLoading = documentsQuery.isLoading || requirementsQuery.isLoading;
  const requiredRequirements = requirements.filter(
    (requirement) => requirement.isRequired !== false
  );
  const requiredCount = requiredRequirements.length;
  const approvedCount = uploadedDocuments.filter(
    (document) => getStatus(document).label === "Approved"
  ).length;
  const completedRequiredCount = requiredRequirements.filter((requirement) =>
    Boolean(
      latestDocumentByType[normalizeDocumentType(requirement.documentType)] &&
      !requiresReplacement(latestDocumentByType[normalizeDocumentType(requirement.documentType)])
    )
  ).length;
  const completionPercent =
    requiredCount > 0 ? Math.round((completedRequiredCount / requiredCount) * 100) : 100;
  const missingRequiredCount = Math.max(requiredCount - completedRequiredCount, 0);
  const requiredDocumentsComplete = requirements
    .filter((requirement) => requirement.isRequired !== false)
    .every((requirement) => {
      const latestDocument = latestDocumentByType[normalizeDocumentType(requirement.documentType)];
      return Boolean(latestDocument && !requiresReplacement(latestDocument));
    });

  const setUploadState = (key: string, uploadState: UploadState) => {
    setUploadStates((current) => ({
      ...current,
      [key]: uploadState
    }));
  };

  const handleSelectedFile = (documentType: DocumentTypeValue, file?: File) => {
    const key = normalizeDocumentType(documentType);

    setSelectedFiles((current) => ({ ...current, [key]: file }));

    if (!file) {
      setUploadState(key, { progress: 0, isUploading: false });
      return;
    }

    const validationError = validateFile(file);
    setUploadState(key, {
      progress: 0,
      isUploading: false,
      error: validationError ?? undefined
    });
  };

  const handleFileChange = (
    documentType: DocumentTypeValue,
    event: ChangeEvent<HTMLInputElement>
  ) => {
    handleSelectedFile(documentType, event.target.files?.[0]);
  };

  const handleUpload = async (requirement: DocumentRequirementLookup) => {
    const key = normalizeDocumentType(requirement.documentType);
    const file = selectedFiles[key];

    if (!accessToken) {
      setUploadState(key, {
        progress: 0,
        isUploading: false,
        error: "Sign in again before uploading."
      });
      return;
    }

    if (!file) {
      setUploadState(key, {
        progress: 0,
        isUploading: false,
        error: "Choose a file before uploading."
      });
      return;
    }

    const validationError = validateFile(file);

    if (validationError) {
      setUploadState(key, { progress: 0, isUploading: false, error: validationError });
      return;
    }

    try {
      setUploadState(key, { progress: 1, isUploading: true });
      await uploadWorkerDocument({
        accessToken,
        documentType: requirement.documentType,
        expiresAt: expiryDates[key] ?? defaultExpiryDate,
        file,
        onProgress: (progress) => setUploadState(key, { progress, isUploading: true })
      });
      setUploadState(key, { progress: 100, isUploading: false });
      setSelectedFiles((current) => ({ ...current, [key]: undefined }));
      dispatch(workersApi.util.invalidateTags(["Document", "Worker"]));
      showToast({
        title: "Document uploaded",
        description: `${getDocumentLabel(requirement.documentType, requirement.name ?? requirement.label)} was submitted for review.`,
        variant: "success"
      });
    } catch (error) {
      const messages = Array.isArray(error) ? error : getApiErrorMessages(error);
      setUploadState(key, { progress: 0, isUploading: false, error: messages.join(" ") });
    }
  };

  const handleDelete = async (document: WorkerDocument, label: string) => {
    if (!window.confirm(`Delete "${label}"? This cannot be undone.`)) {
      return;
    }

    try {
      setDeletingId(document.id);
      await deleteDocument(document.id).unwrap();
      dispatch(workersApi.util.invalidateTags(["Document", "Worker"]));
      showToast({
        title: "Document deleted",
        description: `${label} was removed.`,
        variant: "success"
      });
    } catch {
      showToast({
        title: "Delete failed",
        description: "Unable to delete the document. Please try again.",
        variant: "error"
      });
    } finally {
      setDeletingId(null);
    }
  };

  const toggleDocumentPreview = (documentId: number) => {
    setPreviewDocumentIds((current) => {
      const next = new Set(current);

      if (next.has(documentId)) {
        next.delete(documentId);
      } else {
        next.add(documentId);
      }

      return next;
    });
  };

  if (isLoading) {
    return (
      <DashboardLayout
        title="Worker documents"
        description="Upload documents required for verification."
      >
        <LoadingState label="Loading documents" />
      </DashboardLayout>
    );
  }

  if (requirementsQuery.isError) {
    return (
      <DashboardLayout
        title="Worker documents"
        description="Upload documents required for verification."
      >
        <ErrorState
          description="Unable to load document requirements."
          onRetry={() => void requirementsQuery.refetch()}
        />
      </DashboardLayout>
    );
  }

  if (documentsQuery.isError) {
    return (
      <DashboardLayout
        title="Worker documents"
        description="Upload documents required for verification."
      >
        <ErrorState
          description="Unable to load uploaded documents."
          onRetry={() => void documentsQuery.refetch()}
        />
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout
      title="Worker documents"
      description="Upload documents required for verification."
    >
      <div className="mx-auto max-w-2xl space-y-5 py-4">
        <WorkerOnboardingBackLink />

        <div className="flex flex-wrap items-center justify-between gap-3">
          <div className="flex items-center gap-2">
            <ShieldCheck className="h-5 w-5 shrink-0 text-primary" aria-hidden="true" />
            <div>
              <h2 className="text-base font-semibold">Your documents</h2>
              <p className="text-sm text-muted-foreground">
                Upload clear copies of each required verification document.
              </p>
            </div>
          </div>
          <Button asChild size="sm" variant="outline">
            <Link href="/worker/onboarding">View onboarding</Link>
          </Button>
        </div>

        <section className="rounded-md border bg-muted/30 px-4 py-3">
          <div className="flex flex-wrap items-center gap-x-4 gap-y-2 text-xs text-muted-foreground">
            <span>
              <strong className="font-medium text-foreground">{completionPercent}%</strong> complete
            </span>
            <span>{completedRequiredCount} uploaded</span>
            <span>{requiredCount} required</span>
            <span>{approvedCount} approved</span>
          </div>
          <div className="mt-3 h-1.5 overflow-hidden rounded-full bg-background">
            <div
              className="h-full rounded-full bg-primary transition-[width] duration-300 ease-[cubic-bezier(0.22,1,0.36,1)]"
              style={{ width: `${completionPercent}%` }}
            />
          </div>
          <p className="mt-2 text-xs text-muted-foreground">
            {missingRequiredCount > 0
              ? `${missingRequiredCount} required document${missingRequiredCount === 1 ? "" : "s"} still missing.`
              : "All required documents have been uploaded."}
          </p>
        </section>

        <section className="space-y-3">
          <div className="rounded-lg border bg-card shadow-sm">
            <div className="flex w-full items-center justify-between px-5 py-4 text-left">
              <div>
                <h3 className="text-sm font-semibold">Required documents</h3>
                <p className="mt-0.5 text-xs text-muted-foreground">
                  {completedRequiredCount} uploaded - {requiredCount} required
                </p>
              </div>
            </div>

            <div className="space-y-5 border-t px-5 pb-5 pt-4">
              {requirements.map((requirement) => {
                const key = normalizeDocumentType(requirement.documentType);
                const document = latestDocumentByType[key];
                const status = getStatus(document);
                const StatusIcon = status.icon;
                const uploadState = uploadStates[key];
                const selectedFile = selectedFiles[key];
                const canUpload = Boolean(selectedFile) && !uploadState?.isUploading;
                const title = getDocumentLabel(
                  requirement.documentType,
                  requirement.name ?? requirement.label
                );
                const isPreviewOpen = document ? previewDocumentIds.has(document.id) : false;
                const replacementRequired = requiresReplacement(document);
                const documentHistory = (documentsByType[key] ?? []).filter(
                  (item) => item.id !== document?.id
                );
                const showUploader = !document || replacementRequired;

                return (
                  <article
                    className="space-y-3"
                    key={`${key}-${requirement.occupationId ?? "global"}`}
                  >
                    <div className="flex items-start justify-between gap-4">
                      <div className="min-w-0">
                        <div className="flex items-center gap-2">
                          <p className="text-sm font-medium">{title}</p>
                          <span
                            className={cn(
                              "rounded border px-1.5 py-0.5 text-xs",
                              requirement.isRequired === false
                                ? "border-muted bg-muted/40 text-muted-foreground"
                                : "border-red-200 bg-red-50 text-red-700"
                            )}
                          >
                            {requirement.isRequired === false ? "Optional" : "Required"}
                          </span>
                        </div>
                        <p className="text-xs text-muted-foreground">
                          {requirement.description ??
                            (requirement.isRequired === false
                              ? "Optional supporting document."
                              : "Required for verification.")}
                        </p>
                      </div>
                      <span
                        className={getStatusClassName(
                          replacementRequired ? "rejected" : status.tone
                        )}
                      >
                        <StatusIcon className="h-3.5 w-3.5" aria-hidden="true" />
                        {replacementRequired ? "Action required" : status.label}
                      </span>
                    </div>

                    {document ? (
                      <>
                        <div className="rounded-md border bg-muted/30 p-3 text-sm">
                          <div className="flex items-start justify-between gap-2">
                            <div className="min-w-0">
                              <p className="truncate font-medium">{document.fileName}</p>
                              <p className="mt-1 text-xs text-muted-foreground">
                                {formatFileSize(document.size)} - submitted{" "}
                                {formatDate(document.submittedAt)}
                              </p>
                              <p className="mt-1 text-xs text-muted-foreground">
                                Expires: {formatDate(document.expiresAt)}
                              </p>
                            </div>
                            <div className="flex shrink-0 items-center gap-1">
                              {document.fileBase64 && document.contentType ? (
                                <Button
                                  aria-expanded={isPreviewOpen}
                                  aria-label={
                                    isPreviewOpen ? `Hide ${title} preview` : `View ${title}`
                                  }
                                  onClick={() => toggleDocumentPreview(document.id)}
                                  size="icon"
                                  title={isPreviewOpen ? "Hide preview" : "View document"}
                                  type="button"
                                  variant="ghost"
                                >
                                  {isPreviewOpen ? (
                                    <EyeOff className="h-4 w-4" aria-hidden="true" />
                                  ) : (
                                    <Eye className="h-4 w-4" aria-hidden="true" />
                                  )}
                                </Button>
                              ) : null}
                              <Button
                                aria-label={`Delete ${title}`}
                                className="text-destructive hover:text-destructive"
                                disabled={deletingId === document.id || isDeleting}
                                onClick={() => void handleDelete(document, title)}
                                size="icon"
                                title="Delete document"
                                type="button"
                                variant="ghost"
                              >
                                <Trash2 className="h-4 w-4" aria-hidden="true" />
                              </Button>
                            </div>
                          </div>
                          {document.rejectionReason ? (
                            <p className="mt-2 rounded-md bg-red-50 p-2 text-red-700">
                              Rejected: {document.rejectionReason}
                            </p>
                          ) : null}
                          {document.expiryNote ? (
                            <p className="mt-2 rounded-md bg-amber-50 p-2 text-amber-800">
                              Expired: {document.expiryNote}
                            </p>
                          ) : null}
                          {replacementRequired ? (
                            <div className="mt-3 rounded-md border border-red-200 bg-red-50 p-3 text-sm text-red-800">
                              <p className="font-medium">Re-upload required</p>
                              <p className="mt-1">
                                Upload a replacement for this document so review can continue.
                              </p>
                            </div>
                          ) : null}
                        </div>

                        {isPreviewOpen && document.fileBase64 && document.contentType ? (
                          <FileViewer
                            base64={document.fileBase64}
                            contentType={document.contentType}
                            fileName={document.fileName}
                            className="mt-3"
                          />
                        ) : null}
                      </>
                    ) : null}

                    {showUploader ? (
                      <>
                        <div
                          role="button"
                          tabIndex={0}
                          aria-label={`Upload ${title}`}
                          className={cn(
                            "rounded-md border-2 border-dashed p-4 text-center transition-colors",
                            dragOverKey === key
                              ? "border-primary bg-primary/5"
                              : "border-muted-foreground/20 hover:border-muted-foreground/40",
                            uploadState?.isUploading
                              ? "pointer-events-none opacity-60"
                              : "cursor-pointer"
                          )}
                          onClick={() => fileInputRefs.current[key]?.click()}
                          onKeyDown={(event) => {
                            if (event.key === "Enter" || event.key === " ") {
                              fileInputRefs.current[key]?.click();
                            }
                          }}
                          onDrop={(event) => {
                            event.preventDefault();
                            setDragOverKey(null);
                            handleSelectedFile(
                              requirement.documentType,
                              event.dataTransfer.files?.[0]
                            );
                          }}
                          onDragOver={(event) => {
                            event.preventDefault();
                            setDragOverKey(key);
                          }}
                          onDragLeave={() => setDragOverKey(null)}
                        >
                          <UploadCloud
                            className="mx-auto mb-2 h-5 w-5 text-muted-foreground"
                            aria-hidden="true"
                          />
                          <p className="text-sm text-muted-foreground">
                            Drop a file here or{" "}
                            <button
                              type="button"
                              className="font-medium text-primary underline-offset-2 hover:underline disabled:opacity-50"
                              disabled={uploadState?.isUploading}
                              onClick={(event) => {
                                event.stopPropagation();
                                fileInputRefs.current[key]?.click();
                              }}
                            >
                              browse
                            </button>
                          </p>
                          <p className="mt-1 truncate text-xs text-muted-foreground/60">
                            {selectedFile ? selectedFile.name : "PDF, JPEG, PNG, WEBP"}
                          </p>
                        </div>

                        <input
                          ref={(element) => {
                            fileInputRefs.current[key] = element;
                          }}
                          type="file"
                          accept={allowedFileTypes.join(",")}
                          className="hidden"
                          onChange={(event) => handleFileChange(requirement.documentType, event)}
                        />

                        <div className="flex flex-col gap-3 sm:flex-row sm:items-end sm:justify-between">
                          <div className="space-y-2 sm:w-44">
                            <Label htmlFor={`expiry-${key}`}>Expiry date</Label>
                            <Input
                              id={`expiry-${key}`}
                              min={new Date().toISOString().slice(0, 10)}
                              onChange={(event) =>
                                setExpiryDates((current) => ({
                                  ...current,
                                  [key]: event.target.value
                                }))
                              }
                              type="date"
                              value={expiryDates[key] ?? defaultExpiryDate}
                            />
                          </div>
                          <Button
                            disabled={!canUpload}
                            onClick={() => void handleUpload(requirement)}
                            type="button"
                          >
                            {uploadState?.error ? (
                              <RotateCcw className="h-4 w-4" aria-hidden="true" />
                            ) : (
                              <UploadCloud className="h-4 w-4" aria-hidden="true" />
                            )}
                            {uploadState?.error ? "Retry upload" : "Upload"}
                          </Button>
                        </div>

                        {uploadState?.isUploading ? (
                          <div className="space-y-1">
                            <div className="h-1.5 w-full overflow-hidden rounded-full bg-muted">
                              <div
                                className="h-full rounded-full bg-primary transition-all"
                                style={{ width: `${uploadState.progress}%` }}
                              />
                            </div>
                            <p className="text-xs text-muted-foreground">
                              {uploadState.progress}% uploaded
                            </p>
                          </div>
                        ) : null}
                        {uploadState?.error ? (
                          <p className="text-xs text-destructive">{uploadState.error}</p>
                        ) : null}
                      </>
                    ) : null}

                    {documentHistory.length > 0 ? (
                      <div className="rounded-md border bg-muted/20 p-3">
                        <p className="text-xs font-medium uppercase text-muted-foreground">
                          Previous attempts
                        </p>
                        <div className="mt-2 space-y-2">
                          {documentHistory.map((historyItem) => {
                            const historyStatus = getStatus(historyItem);

                            return (
                              <div
                                className="flex flex-wrap items-center justify-between gap-2 text-xs"
                                key={historyItem.id}
                              >
                                <span className="min-w-0 truncate text-muted-foreground">
                                  {historyItem.fileName} - submitted{" "}
                                  {formatDate(historyItem.submittedAt)}
                                </span>
                                <span className={getStatusClassName(historyStatus.tone)}>
                                  {historyStatus.label}
                                </span>
                              </div>
                            );
                          })}
                        </div>
                      </div>
                    ) : null}
                  </article>
                );
              })}
            </div>
          </div>
        </section>

        <div className="flex flex-col-reverse gap-3 sm:flex-row sm:justify-end">
          <Button asChild variant="outline">
            <Link href="/worker/onboarding">Back to onboarding</Link>
          </Button>
          {requiredDocumentsComplete ? (
            <Button asChild>
              <Link href="/worker/capability">Continue to capability profile</Link>
            </Button>
          ) : (
            <Button disabled type="button">
              Continue to capability profile
            </Button>
          )}
        </div>
      </div>
    </DashboardLayout>
  );
}

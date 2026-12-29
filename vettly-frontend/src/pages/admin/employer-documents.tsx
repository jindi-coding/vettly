import { useMemo, useState, type ReactNode } from "react";
import { createPortal } from "react-dom";
import { Building2, CheckCircle2, Clock3, FileText, XCircle } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { FileViewer } from "@/components/ui/FileViewer";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  useGetAdminEmployerDocumentsQuery,
  useGetAdminEmployerDocumentQuery,
  useReviewAdminEmployerDocumentMutation
} from "@/features/admin/api/adminEmployerDocumentsApi";
import type { AdminEmployerDocumentListItem } from "@/features/admin/types/admin.types";
import { cn } from "@/lib/utils";

const PAGE_SIZE = 20;
const statusOptions = ["All", "Submitted", "Approved", "Rejected"];

type PendingAction = "Approve" | "Reject";

type EmployerGroup = {
  employerProfileId: number;
  employerName: string;
  documents: AdminEmployerDocumentListItem[];
};

function groupByEmployer(items: AdminEmployerDocumentListItem[]): EmployerGroup[] {
  const map = new Map<number, EmployerGroup>();

  for (const item of items) {
    const existing = map.get(item.employerProfileId) ?? {
      employerProfileId: item.employerProfileId,
      employerName: item.employerName,
      documents: []
    };
    existing.documents.push(item);
    map.set(item.employerProfileId, existing);
  }

  return Array.from(map.values());
}

function parseContentType(dataUrl: string): string {
  const match = /^data:([^;]+);/.exec(dataUrl);
  return match?.[1] ?? "application/pdf";
}

function formatDate(value?: string | null) {
  if (!value) {
    return "Not reviewed";
  }

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return value;
  }

  return new Intl.DateTimeFormat("en-ZA", {
    day: "2-digit",
    month: "short",
    year: "numeric"
  }).format(date);
}

function getStatusTone(status: string) {
  const normalizedStatus = status.toLowerCase();

  if (normalizedStatus === "approved") {
    return "border-primary/30 bg-primary/10 text-primary";
  }

  if (normalizedStatus === "rejected") {
    return "border-destructive/30 bg-destructive/10 text-destructive";
  }

  return "border-amber-300 bg-amber-50 text-amber-800";
}

function StatusIcon({ status }: { status: string }) {
  const normalizedStatus = status.toLowerCase();

  if (normalizedStatus === "approved") {
    return <CheckCircle2 className="h-4 w-4" aria-hidden="true" />;
  }

  if (normalizedStatus === "rejected") {
    return <XCircle className="h-4 w-4" aria-hidden="true" />;
  }

  return <Clock3 className="h-4 w-4" aria-hidden="true" />;
}

function StatusBadge({ status }: { status: string }) {
  return (
    <span
      className={cn(
        "inline-flex items-center gap-1 rounded-md border px-2.5 py-1 text-xs font-medium",
        getStatusTone(status)
      )}
    >
      <StatusIcon status={status} />
      {status}
    </span>
  );
}

function FullScreenModal({ children, isOpen }: { children: ReactNode; isOpen: boolean }) {
  if (!isOpen || typeof document === "undefined") {
    return null;
  }

  return createPortal(
    <div className="animate-overlay-in fixed inset-0 z-[9999] flex items-center justify-center bg-black/45 p-4 backdrop-blur-sm">
      <div className="animate-modal-in">{children}</div>
    </div>,
    document.body
  );
}

function DocumentQueueRow({
  item,
  isSelected,
  onSelect
}: {
  item: AdminEmployerDocumentListItem;
  isSelected: boolean;
  onSelect: () => void;
}) {
  return (
    <button
      className={cn(
        "w-full rounded-md border bg-card p-3 text-left transition-colors hover:border-primary/50 hover:bg-muted/30",
        isSelected ? "border-primary bg-primary/5" : ""
      )}
      onClick={onSelect}
      type="button"
    >
      <div className="flex items-start justify-between gap-2">
        <div className="min-w-0 flex-1">
          <p className="truncate text-xs font-medium text-muted-foreground">{item.documentType}</p>
        </div>
        <StatusBadge status={item.status} />
      </div>
      <p className="mt-2 truncate text-xs text-muted-foreground">
        Uploaded {formatDate(item.uploadedAt)}
      </p>
    </button>
  );
}

function EmployerGroupCard({
  group,
  isExpanded,
  onToggle,
  selectedDocId,
  onSelectDoc
}: {
  group: EmployerGroup;
  isExpanded: boolean;
  onToggle: () => void;
  selectedDocId: number | null;
  onSelectDoc: (id: number) => void;
}) {
  return (
    <div className="overflow-hidden rounded-md border bg-card">
      <button
        className="flex w-full items-start justify-between gap-3 border-b px-4 py-3 text-left transition-colors hover:bg-muted/30"
        onClick={onToggle}
        type="button"
      >
        <div>
          <h3 className="truncate text-sm font-semibold">{group.employerName}</h3>
          <p className="mt-1 text-xs text-muted-foreground">
            {group.documents.length} document{group.documents.length === 1 ? "" : "s"}
          </p>
        </div>
        <div className="flex flex-shrink-0 flex-wrap gap-1">
          {Object.entries(
            group.documents.reduce<Record<string, number>>((acc, doc) => {
              acc[doc.status] = (acc[doc.status] ?? 0) + 1;
              return acc;
            }, {})
          ).map(([status, count]) => (
            <span
              key={status}
              className={cn("rounded px-1.5 py-0.5 text-xs", getStatusTone(status))}
            >
              {count} {status}
            </span>
          ))}
        </div>
      </button>

      {isExpanded && (
        <div className="space-y-1 p-2">
          {group.documents.map((doc) => (
            <DocumentQueueRow
              isSelected={selectedDocId === doc.id}
              item={doc}
              key={doc.id}
              onSelect={() => onSelectDoc(doc.id)}
            />
          ))}
        </div>
      )}
    </div>
  );
}

function AdminEmployerDocumentsContent() {
  const { showToast } = useToast();
  const [page, setPage] = useState(1);
  const [status, setStatus] = useState("Submitted");
  const [selectedDocId, setSelectedDocId] = useState<number | null>(null);
  const [expandedEmployers, setExpandedEmployers] = useState<Set<number>>(new Set());
  const [pendingAction, setPendingAction] = useState<PendingAction | null>(null);
  const [actionReason, setActionReason] = useState("");
  const [actionError, setActionError] = useState("");

  const queryParams = useMemo(
    () => ({
      page,
      pageSize: PAGE_SIZE,
      status: status === "All" ? undefined : status
    }),
    [page, status]
  );

  const documentsQuery = useGetAdminEmployerDocumentsQuery(queryParams);
  const detailQuery = useGetAdminEmployerDocumentQuery(selectedDocId ?? 0, {
    skip: selectedDocId === null
  });
  const [reviewDocument, reviewState] = useReviewAdminEmployerDocumentMutation();

  const items = useMemo(() => documentsQuery.data?.data ?? [], [documentsQuery.data?.data]);
  const total = documentsQuery.data?.total ?? 0;
  const totalPages = Math.max(1, Math.ceil(total / PAGE_SIZE));
  const detail = detailQuery.data;
  const isSaving = reviewState.isLoading;

  const groupedItems = useMemo(() => groupByEmployer(items), [items]);

  const handleStatusChange = (nextStatus: string) => {
    setStatus(nextStatus);
    setPage(1);
    setSelectedDocId(null);
    setPendingAction(null);
  };

  const handleSelectDoc = (id: number) => {
    setSelectedDocId(id);
    setPendingAction(null);
    setActionReason("");
    setActionError("");
  };

  const handleToggleExpand = (employerProfileId: number) => {
    setExpandedEmployers((prev) => {
      const next = new Set(prev);
      if (next.has(employerProfileId)) {
        next.delete(employerProfileId);
      } else {
        next.add(employerProfileId);
      }
      return next;
    });
  };

  const startAction = (action: PendingAction) => {
    setPendingAction(action);
    setActionReason("");
    setActionError("");
  };

  const cancelAction = () => {
    setPendingAction(null);
    setActionReason("");
    setActionError("");
  };

  const confirmAction = async () => {
    if (!detail || !pendingAction) return;

    const trimmedReason = actionReason.trim();

    if (pendingAction === "Reject" && trimmedReason.length < 3) {
      setActionError("Add a reason before rejecting.");
      return;
    }

    try {
      setActionError("");
      await reviewDocument({
        documentId: detail.id,
        status: pendingAction === "Approve" ? "Approved" : "Rejected",
        rejectionReason: pendingAction === "Reject" ? trimmedReason : undefined
      }).unwrap();
      showToast({
        title: "Review saved",
        description: `Document ${pendingAction === "Approve" ? "approved" : "rejected"}.`,
        variant: "success"
      });
      setPendingAction(null);
      setActionReason("");
      setSelectedDocId(null);
    } catch {
      setActionError("Failed to save review. Please try again.");
    }
  };

  const isLoading = documentsQuery.isLoading || documentsQuery.isFetching;
  const hasError = documentsQuery.isError;
  const isEmpty = !isLoading && !hasError && groupedItems.length === 0;

  return (
    <DashboardLayout
      title="Employer document review"
      description="Review and approve employer-submitted documents."
    >
      <div className="grid gap-5 lg:grid-cols-[4fr_8fr]">
        <div className="space-y-3">
          <section className="rounded-md border bg-card p-4">
            <label className="text-sm font-medium" htmlFor="employer-doc-status">
              Document status
            </label>
            <select
              className="mt-2 h-11 w-full rounded-md border border-input bg-background px-3 text-sm"
              id="employer-doc-status"
              onChange={(event) => handleStatusChange(event.target.value)}
              value={status}
            >
              {statusOptions.map((option) => (
                <option key={option} value={option}>
                  {option}
                </option>
              ))}
            </select>
          </section>

          <section className="space-y-3">
            {isLoading ? <LoadingState label="Loading employer documents" /> : null}

            {!isLoading && hasError ? (
              <ErrorState
                description="Unable to load employer documents."
                onRetry={() => void documentsQuery.refetch()}
              />
            ) : null}

            {isEmpty ? (
              <div className="rounded-md border border-dashed bg-card p-10 text-center">
                <FileText className="mx-auto h-9 w-9 text-muted-foreground" aria-hidden="true" />
                <h2 className="mt-4 text-base font-semibold">No documents</h2>
                <p className="mt-2 text-sm text-muted-foreground">
                  There are no employer documents matching this filter.
                </p>
              </div>
            ) : null}

            {!isLoading && !hasError && groupedItems.length > 0 ? (
              <>
                {groupedItems.map((group) => (
                  <EmployerGroupCard
                    group={group}
                    isExpanded={expandedEmployers.has(group.employerProfileId)}
                    key={group.employerProfileId}
                    onToggle={() => handleToggleExpand(group.employerProfileId)}
                    selectedDocId={selectedDocId}
                    onSelectDoc={handleSelectDoc}
                  />
                ))}

                <div className="flex flex-col gap-3 rounded-md border bg-card p-4 sm:flex-row sm:items-center sm:justify-between">
                  <p className="text-sm text-muted-foreground">
                    Page {page} of {totalPages} · {total} document{total === 1 ? "" : "s"}
                  </p>
                  <div className="flex gap-2">
                    <Button
                      disabled={page <= 1}
                      onClick={() => setPage((p) => Math.max(1, p - 1))}
                      type="button"
                      variant="outline"
                    >
                      Previous
                    </Button>
                    <Button
                      disabled={page >= totalPages}
                      onClick={() => setPage((p) => Math.min(totalPages, p + 1))}
                      type="button"
                      variant="outline"
                    >
                      Next
                    </Button>
                  </div>
                </div>
              </>
            ) : null}
          </section>
        </div>

        <section className="sticky top-4 flex max-h-[calc(100vh-7rem)] flex-col overflow-hidden rounded-md border bg-card">
          {selectedDocId === null ? (
            <div className="flex flex-1 flex-col items-center justify-center p-8 text-center">
              <FileText className="h-9 w-9 text-muted-foreground" aria-hidden="true" />
              <h2 className="mt-4 text-base font-semibold">Select a document</h2>
              <p className="mt-2 max-w-md text-sm text-muted-foreground">
                Open an employer document to review it and approve or reject it.
              </p>
            </div>
          ) : null}

          {selectedDocId !== null ? (
            <div className="flex-1 overflow-y-auto p-4">
              {(detailQuery.isLoading || detailQuery.isFetching) && !detail ? (
                <LoadingState label="Loading document detail" />
              ) : null}

              {!detailQuery.isLoading && !detailQuery.isFetching && detailQuery.isError ? (
                <ErrorState
                  description="Unable to load document detail."
                  onRetry={() => void detailQuery.refetch()}
                />
              ) : null}

              {detail ? (
                <section className="space-y-5">
                  <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
                    <div>
                      <div className="flex items-center gap-2">
                        <Building2 className="h-5 w-5 text-primary" aria-hidden="true" />
                        <h2 className="text-lg font-semibold">{detail.documentType}</h2>
                      </div>
                      <p className="mt-1 text-sm text-muted-foreground">{detail.employerName}</p>
                    </div>
                    <StatusBadge status={detail.status} />
                  </div>

                  {detail.downloadUrl ? (
                    <FileViewer
                      base64={detail.downloadUrl}
                      contentType={parseContentType(detail.downloadUrl)}
                      fileName={detail.documentType}
                      className="min-h-96"
                    />
                  ) : (
                    <div className="flex min-h-40 flex-col items-center justify-center rounded-md border border-dashed p-6 text-center text-sm text-muted-foreground">
                      <FileText className="h-8 w-8" aria-hidden="true" />
                      <p className="mt-3">No document preview available.</p>
                    </div>
                  )}

                  <div className="flex flex-wrap items-center gap-x-5 gap-y-1.5 rounded-md border bg-muted/30 px-4 py-2.5 text-sm">
                    <div className="flex items-center gap-2">
                      <span className="text-xs text-muted-foreground">Uploaded</span>
                      <span className="font-semibold">{formatDate(detail.uploadedAt)}</span>
                    </div>
                    <div className="hidden h-3.5 w-px bg-border sm:block" />
                    <div className="flex items-center gap-2">
                      <span className="text-xs text-muted-foreground">Reviewed</span>
                      <span className="font-semibold">{formatDate(detail.reviewedAt)}</span>
                    </div>
                  </div>

                  {detail.rejectionReason ? (
                    <div className="rounded-md border border-destructive/20 bg-destructive/5 p-3 text-sm text-destructive">
                      Rejection reason: {detail.rejectionReason}
                    </div>
                  ) : null}

                  <FullScreenModal isOpen={!!pendingAction}>
                    <div
                      aria-labelledby="employer-doc-action-title"
                      aria-modal="true"
                      className="w-full max-w-2xl rounded-md border bg-card p-5 shadow-xl"
                      role="dialog"
                    >
                      <div className="flex items-start justify-between gap-4">
                        <div>
                          <h2 className="text-lg font-semibold" id="employer-doc-action-title">
                            {pendingAction === "Approve" ? "Approve document" : "Reject document"}
                          </h2>
                          <p className="mt-1 text-sm text-muted-foreground">
                            {detail.documentType} for {detail.employerName}.
                          </p>
                        </div>
                        <StatusBadge status={detail.status} />
                      </div>

                      <label
                        className="mt-5 block text-sm font-medium"
                        htmlFor="employer-doc-reason"
                      >
                        {pendingAction === "Reject" ? "Rejection reason" : "Notes (optional)"}
                      </label>
                      <textarea
                        className="mt-2 min-h-28 w-full rounded-md border border-input bg-background px-3 py-2 text-sm outline-none focus-visible:ring-2 focus-visible:ring-ring"
                        id="employer-doc-reason"
                        onChange={(event) => {
                          setActionReason(event.target.value);
                          setActionError("");
                        }}
                        placeholder={
                          pendingAction === "Reject"
                            ? "Explain why this document is being rejected."
                            : "Optional approval note."
                        }
                        value={actionReason}
                      />
                      {actionError ? (
                        <p className="mt-2 text-sm text-destructive">{actionError}</p>
                      ) : null}
                      <div className="mt-5 flex flex-col-reverse gap-2 sm:flex-row sm:justify-end">
                        <Button
                          disabled={isSaving}
                          onClick={cancelAction}
                          type="button"
                          variant="outline"
                        >
                          Cancel
                        </Button>
                        <Button
                          disabled={isSaving}
                          onClick={() => void confirmAction()}
                          type="button"
                          variant={pendingAction === "Reject" ? "destructive" : "default"}
                        >
                          {isSaving
                            ? "Saving…"
                            : pendingAction === "Approve"
                              ? "Approve document"
                              : "Reject document"}
                        </Button>
                      </div>
                    </div>
                  </FullScreenModal>

                  {!pendingAction && detail.status.toLowerCase() === "submitted" ? (
                    <div className="flex flex-wrap gap-2 border-t pt-4">
                      <Button onClick={() => startAction("Approve")} type="button">
                        <CheckCircle2 className="h-4 w-4" aria-hidden="true" />
                        Approve
                      </Button>
                      <Button onClick={() => startAction("Reject")} type="button" variant="outline">
                        Reject
                      </Button>
                    </div>
                  ) : null}
                </section>
              ) : null}
            </div>
          ) : null}
        </section>
      </div>
    </DashboardLayout>
  );
}

export default function AdminEmployerDocumentsPage() {
  return (
    <RequireAuth roles={["admin"]}>
      <AdminEmployerDocumentsContent />
    </RequireAuth>
  );
}

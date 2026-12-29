import { useEffect, useState } from "react";
import { ChevronDown, ChevronUp, Loader2 } from "lucide-react";

import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { useToast } from "@/components/feedback/ToastProvider";
import {
  useGetVehicleDocumentsQuery,
  useGetVehicleReadinessQuery,
  useDeleteVehicleDocumentMutation
} from "@/features/employers/api/vehicleDocumentsApi";
import { VEHICLE_DOCUMENT_CONFIG } from "@/features/employers/config/vehicleDocumentConfig";
import { getReadinessBadgeVariant } from "@/features/employers/config/vehicleDocumentConfig";
import { VehicleDocumentCard } from "./VehicleDocumentCard";
import { VehicleDocumentUploader } from "./VehicleDocumentUploader";
import { ReadinessBadge } from "./ReadinessBadge";
import { ReadinessScoreBar } from "./ReadinessScoreBar";

interface Props {
  vehicleId: number;
}

export function VehicleDocumentManager({ vehicleId }: Props) {
  const { showToast } = useToast();
  const {
    data: readiness,
    isLoading,
    isError,
    refetch: refetchReadiness
  } = useGetVehicleReadinessQuery(vehicleId);
  const {
    data: documents = [],
    isFetching: isDocumentsFetching,
    refetch: refetchDocuments
  } = useGetVehicleDocumentsQuery(vehicleId);
  const [deleteDocument, { isLoading: isDeleting }] = useDeleteVehicleDocumentMutation();
  const [expandedSections, setExpandedSections] = useState<Set<string>>(new Set());
  const [pendingKeys, setPendingKeys] = useState<Set<string>>(new Set());

  // Auto-expand sections that already have documents
  useEffect(() => {
    if (documents.length === 0) return;
    window.setTimeout(() => {
      setExpandedSections((prev) => {
        const next = new Set(prev);
        VEHICLE_DOCUMENT_CONFIG.forEach((cfg) => {
          if (documents.some((d) => d.documentType === cfg.apiValue)) {
            next.add(cfg.key);
          }
        });
        return next;
      });

      // Clear pending keys for doc types that now have documents
      setPendingKeys((prev) => {
        if (prev.size === 0) return prev;
        const next = new Set(prev);
        VEHICLE_DOCUMENT_CONFIG.forEach((cfg) => {
          if (documents.some((d) => d.documentType === cfg.apiValue)) {
            next.delete(cfg.key);
          }
        });
        return next.size === prev.size ? prev : next;
      });
    }, 0);
  }, [documents]);

  if (isLoading) {
    return <LoadingState label="Loading documents" />;
  }

  if (isError || !readiness) {
    return (
      <ErrorState
        description="Unable to load vehicle documents."
        onRetry={() => {
          void refetchReadiness();
          void refetchDocuments();
        }}
      />
    );
  }

  const toggleSection = (key: string) => {
    setExpandedSections((prev) => {
      const next = new Set(prev);
      if (next.has(key)) {
        next.delete(key);
      } else {
        next.add(key);
      }
      return next;
    });
  };

  const handleUploadSuccess = (cfgKey: string) => {
    setPendingKeys((prev) => new Set([...prev, cfgKey]));
    setExpandedSections((prev) => new Set([...prev, cfgKey]));
    void refetchDocuments();
    void refetchReadiness();
  };

  const handleDelete = async (documentId: number) => {
    try {
      await deleteDocument({ vehicleId, documentId }).unwrap();
      showToast({ title: "Document removed", variant: "success" });
    } catch {
      showToast({
        title: "Could not remove document",
        description: "Please try again.",
        variant: "error"
      });
    }
  };

  const uploadedByType = Object.fromEntries(
    VEHICLE_DOCUMENT_CONFIG.map((cfg) => [
      cfg.key,
      documents.filter((d) => d.documentType === cfg.apiValue)
    ])
  );

  const badgeVariant = getReadinessBadgeVariant(readiness.readinessScore);

  return (
    <div className="space-y-5">
      {/* Readiness summary */}
      <div className="rounded-lg border bg-card p-4 shadow-sm">
        <div className="flex flex-wrap items-center justify-between gap-3">
          <div>
            <p className="text-sm font-semibold">Fleet readiness score</p>
            <p className="mt-0.5 text-xs text-muted-foreground">
              Upload documents to improve how workers perceive this vehicle.
            </p>
          </div>
          <ReadinessBadge variant={badgeVariant} score={readiness.readinessScore} />
        </div>
        <ReadinessScoreBar score={readiness.readinessScore} className="mt-3" />
        {readiness.missingRecommendedTypes.length > 0 ? (
          <p className="mt-2 text-xs text-muted-foreground">
            Recommended to upload: {readiness.missingRecommendedTypes.join(", ")}
          </p>
        ) : null}
      </div>

      {/* Document sections */}
      <div className="space-y-3">
        {VEHICLE_DOCUMENT_CONFIG.map((cfg) => {
          const uploaded = uploadedByType[cfg.key] ?? [];
          const isExpanded = expandedSections.has(cfg.key);
          const hasUploads = uploaded.length > 0;

          const isPending = pendingKeys.has(cfg.key);
          const showUploader = (!hasUploads || cfg.allowMultiple) && !isPending;
          const showPendingSpinner = isPending && isDocumentsFetching && !hasUploads;

          return (
            <div key={cfg.key} className="rounded-md border bg-card shadow-sm">
              <button
                type="button"
                className="flex w-full items-center justify-between px-4 py-3 text-left"
                onClick={() => toggleSection(cfg.key)}
                aria-expanded={isExpanded}
              >
                <div className="flex min-w-0 items-center gap-3">
                  <div>
                    <div className="flex items-center gap-2">
                      <span className="text-sm font-medium">{cfg.label}</span>
                      {cfg.isRecommended ? (
                        <span className="rounded border border-teal-200 bg-teal-50 px-1.5 py-0.5 text-xs text-teal-700">
                          Recommended
                        </span>
                      ) : null}
                    </div>
                    <p className="mt-0.5 text-xs text-muted-foreground">
                      {hasUploads
                        ? `${uploaded.length} document${uploaded.length > 1 ? "s" : ""} uploaded`
                        : cfg.guidanceNote}
                    </p>
                  </div>
                </div>
                <div className="flex shrink-0 items-center gap-2">
                  <span className="text-xs text-muted-foreground">+{cfg.readinessWeightPct}%</span>
                  {isExpanded ? (
                    <ChevronUp className="h-4 w-4 text-muted-foreground" aria-hidden="true" />
                  ) : (
                    <ChevronDown className="h-4 w-4 text-muted-foreground" aria-hidden="true" />
                  )}
                </div>
              </button>

              {isExpanded ? (
                <div className="space-y-3 border-t px-4 pb-4 pt-3">
                  <p className="text-xs text-muted-foreground">{cfg.description}</p>

                  {uploaded.length > 0 ? (
                    <div className="space-y-2">
                      {uploaded.map((doc) => (
                        <VehicleDocumentCard
                          key={doc.id}
                          document={doc}
                          onDelete={handleDelete}
                          isDeleting={isDeleting}
                        />
                      ))}
                    </div>
                  ) : null}

                  {showPendingSpinner ? (
                    <div className="flex items-center gap-2 py-2 text-xs text-muted-foreground">
                      <Loader2 className="h-3.5 w-3.5 animate-spin" aria-hidden="true" />
                      <span>Processing upload…</span>
                    </div>
                  ) : null}

                  {showUploader ? (
                    <VehicleDocumentUploader
                      vehicleId={vehicleId}
                      config={cfg}
                      onSuccess={() => handleUploadSuccess(cfg.key)}
                    />
                  ) : null}
                </div>
              ) : null}
            </div>
          );
        })}
      </div>
    </div>
  );
}

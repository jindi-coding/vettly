import { useState } from "react";
import { ChevronDown, ChevronUp } from "lucide-react";

import { useToast } from "@/components/feedback/ToastProvider";
import {
  useDeleteWorkerCertificationMutation,
  technicalCapabilityApi
} from "@/features/workers/api/technicalCapabilityApi";
import { requirementsApi } from "@/features/workers/api/requirementsApi";
import { workersApi } from "@/features/workers/api/workersApi";
import type { OccupationCertificationType } from "@/features/workers/types/requirements.types";
import { useAppDispatch } from "@/store/hooks";
import type { UploaderConfig } from "./CertificationUploader";
import { CertificationUploader } from "./CertificationUploader";

interface Props {
  title: string;
  description?: string;
  certTypes: OccupationCertificationType[];
  getOccupationSlug: (certType: OccupationCertificationType) => string;
  defaultOpen?: boolean;
}

function toUploaderConfig(
  certType: OccupationCertificationType,
  occupationSlug: string
): UploaderConfig {
  return {
    key: certType.code,
    occupationSlug,
    label: certType.name,
    acceptedTypes: certType.acceptedFileTypes
      .split(",")
      .map((type) => type.trim())
      .filter(Boolean)
  };
}

function getLevelClasses(level: OccupationCertificationType["requirementLevel"]) {
  if (level === "Required") return "border-red-200 bg-red-50 text-red-700";
  if (level === "Recommended") return "border-blue-200 bg-blue-50 text-blue-700";
  return "border-muted bg-muted/40 text-muted-foreground";
}

function getStatusClasses(status?: string | null) {
  if (status === "Verified") return "border-teal-200 bg-teal-50 text-teal-700";
  if (status === "Rejected") return "border-red-200 bg-red-50 text-red-700";
  if (status === "Expired") return "border-amber-200 bg-amber-50 text-amber-700";
  return "border-blue-200 bg-blue-50 text-blue-700";
}

function formatUploadedDate(value?: string | null) {
  if (!value) return null;
  return new Date(value).toLocaleDateString("en-ZA");
}

export function GeneralCertificationSection({
  title,
  description,
  certTypes,
  getOccupationSlug,
  defaultOpen = false
}: Props) {
  const dispatch = useAppDispatch();
  const { showToast } = useToast();
  const [deleteDoc, { isLoading: isDeleting }] = useDeleteWorkerCertificationMutation();
  const [isOpen, setIsOpen] = useState(defaultOpen);

  const handleUploadSuccess = () => {
    dispatch(technicalCapabilityApi.util.invalidateTags(["Capability", "Certification"]));
    dispatch(workersApi.util.invalidateTags(["Worker"]));
    dispatch(requirementsApi.util.invalidateTags(["Requirement"]));
  };

  const handleDelete = async (id: number) => {
    try {
      await deleteDoc(id).unwrap();
      handleUploadSuccess();
      showToast({ title: "Certification removed", variant: "success" });
    } catch {
      showToast({ title: "Failed to remove", description: "Please try again.", variant: "error" });
    }
  };

  if (certTypes.length === 0) return null;

  const uploadedCount = certTypes.filter((certType) => certType.isUploaded).length;
  const requiredCount = certTypes.filter(
    (certType) => certType.requirementLevel === "Required"
  ).length;

  return (
    <div className="rounded-lg border bg-card shadow-sm">
      <button
        type="button"
        className="flex w-full items-center justify-between px-5 py-4 text-left"
        onClick={() => setIsOpen((value) => !value)}
        aria-expanded={isOpen}
      >
        <div>
          <h3 className="text-sm font-semibold">{title}</h3>
          <p className="mt-0.5 text-xs text-muted-foreground">
            {description ?? `${uploadedCount} uploaded · ${requiredCount} required`}
          </p>
        </div>
        {isOpen ? (
          <ChevronUp className="h-4 w-4 text-muted-foreground" aria-hidden="true" />
        ) : (
          <ChevronDown className="h-4 w-4 text-muted-foreground" aria-hidden="true" />
        )}
      </button>

      {isOpen ? (
        <div className="space-y-5 border-t px-5 pb-5 pt-4">
          {certTypes.map((certType) => {
            const uploaderConfig = toUploaderConfig(certType, getOccupationSlug(certType));
            const uploadedAt = formatUploadedDate(certType.uploadedAt);
            const uploadedStatus = certType.uploadedStatus ?? "Uploaded";

            return (
              <div key={certType.code} className="space-y-3">
                <div className="flex items-start justify-between gap-2">
                  <div>
                    <div className="flex flex-wrap items-center gap-2">
                      <p className="text-sm font-medium">{certType.name}</p>
                      <span
                        className={`rounded border px-1.5 py-0.5 text-xs ${getLevelClasses(certType.requirementLevel)}`}
                      >
                        {certType.requirementLevel}
                      </span>
                      {certType.isUploaded ? (
                        <span
                          className={`rounded border px-1.5 py-0.5 text-xs ${getStatusClasses(uploadedStatus)}`}
                        >
                          {uploadedStatus}
                        </span>
                      ) : null}
                    </div>
                    {certType.description ? (
                      <p className="mt-1 text-xs text-muted-foreground">{certType.description}</p>
                    ) : null}
                  </div>
                  <span className="shrink-0 text-xs text-muted-foreground">
                    +{certType.trustWeightPercent}%
                  </span>
                </div>

                {certType.isUploaded ? (
                  <div className="flex items-center justify-between gap-3 rounded-md border bg-muted/20 p-3 text-sm">
                    <span className="text-muted-foreground">
                      {uploadedAt ? `Uploaded ${uploadedAt}` : "Uploaded"}
                    </span>
                    {certType.uploadedCertificationId ? (
                      <button
                        type="button"
                        className="text-xs font-medium text-destructive disabled:opacity-50"
                        disabled={isDeleting}
                        onClick={() => handleDelete(certType.uploadedCertificationId as number)}
                      >
                        Remove
                      </button>
                    ) : null}
                  </div>
                ) : (
                  <CertificationUploader config={uploaderConfig} onSuccess={handleUploadSuccess} />
                )}
              </div>
            );
          })}
        </div>
      ) : null}
    </div>
  );
}

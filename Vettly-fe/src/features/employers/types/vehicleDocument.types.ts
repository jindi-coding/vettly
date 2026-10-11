export type VehicleDocumentTypeKey =
  | "insurance"
  | "licenseDisk"
  | "roadworthy"
  | "vehiclePhotos"
  | "ownershipDocument";

export type VehicleDocumentStatus =
  | "Submitted"
  | "UnderReview"
  | "Approved"
  | "Rejected"
  | "Expired"
  | "Revoked";

export interface VehicleDocument {
  id: number;
  vehicleId: number;
  documentType: string;
  documentTypeName: string;
  status: VehicleDocumentStatus;
  fileName: string;
  contentType: string;
  size?: number;
  uploadedAt: string;
  expiresAt?: string;
  isExpired: boolean;
  rejectionReason?: string;
}

export interface VehicleReadiness {
  vehicleId: number;
  readinessScore: number;
  readinessBadge: string;
  documents: VehicleDocument[];
  missingRecommendedTypes: string[];
}

export interface VehicleDocumentConfig {
  key: VehicleDocumentTypeKey;
  apiValue: string;
  label: string;
  description: string;
  guidanceNote: string;
  isRecommended: boolean;
  readinessWeightPct: number;
  acceptedTypes: string[];
  allowMultiple: boolean;
}

export interface UploadProgress {
  documentType: string;
  percent: number;
  status: "idle" | "uploading" | "success" | "error";
  errorMessage?: string;
}

export type ReadinessBadgeVariant =
  | "fleet-ready"
  | "mostly-ready"
  | "getting-started"
  | "docs-pending";

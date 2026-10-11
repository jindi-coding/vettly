export type EmployerDocumentStatus =
  | "Submitted"
  | "UnderReview"
  | "Approved"
  | "Rejected"
  | "Expired"
  | "Revoked"
  | string;

export type EmployerDocument = {
  id: number;
  employerProfileId: number;
  documentType: string;
  documentTypeName: string;
  status: EmployerDocumentStatus;
  fileName: string;
  contentType: string;
  size: number;
  uploadedAt: string;
  expiresAt?: string | null;
  isExpired: boolean;
  rejectionReason?: string | null;
  /** Physical upload lifecycle state (PendingUpload/Uploaded/Failed/Deleted) of the underlying blob. */
  uploadStatus: string;
};

export type EmployerDocumentUploadUrl = {
  documentId: number;
  blobName: string;
  uploadUrl: string;
  expiresAt: string;
};

export type EmployerDocumentDownloadUrl = {
  downloadUrl: string;
  expiresAt: string;
};

export type EmployerDocumentConfig = {
  key: string;
  apiValue: string;
  label: string;
  description: string;
  required: boolean;
};

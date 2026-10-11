import type {
  VehicleDocumentConfig,
  VehicleDocumentTypeKey,
  ReadinessBadgeVariant
} from "@/features/employers/types/vehicleDocument.types";

export const VEHICLE_DOCUMENT_CONFIG: VehicleDocumentConfig[] = [
  {
    key: "insurance",
    apiValue: "Insurance",
    label: "Insurance document",
    description: "Proof of comprehensive or third-party vehicle insurance.",
    guidanceNote: "Uploading insurance gives workers confidence the vehicle is covered.",
    isRecommended: true,
    readinessWeightPct: 30,
    acceptedTypes: ["application/pdf", "image/jpeg", "image/png"],
    allowMultiple: false
  },
  {
    key: "licenseDisk",
    apiValue: "LicenseDisk",
    label: "License disk",
    description: "Current motor vehicle license disk issued by the relevant authority.",
    guidanceNote: "An up-to-date license disk confirms the vehicle is legally licensed to operate.",
    isRecommended: true,
    readinessWeightPct: 25,
    acceptedTypes: ["application/pdf", "image/jpeg", "image/png"],
    allowMultiple: false
  },
  {
    key: "roadworthy",
    apiValue: "Roadworthy",
    label: "Roadworthy certificate",
    description: "Certificate confirming the vehicle has passed a roadworthy inspection.",
    guidanceNote: "Demonstrates the vehicle meets safety standards required for road use.",
    isRecommended: true,
    readinessWeightPct: 25,
    acceptedTypes: ["application/pdf", "image/jpeg", "image/png"],
    allowMultiple: false
  },
  {
    key: "vehiclePhotos",
    apiValue: "VehiclePhotos",
    label: "Vehicle photos",
    description: "Clear photos of the vehicle interior and exterior.",
    guidanceNote: "Photos help workers understand the condition and type of vehicle.",
    isRecommended: true,
    readinessWeightPct: 15,
    acceptedTypes: ["image/jpeg", "image/png", "image/webp"],
    allowMultiple: true
  },
  {
    key: "ownershipDocument",
    apiValue: "OwnershipDocument",
    label: "Ownership document",
    description: "Proof of ownership such as a registration certificate.",
    guidanceNote: "Ownership proof is optional but further establishes fleet legitimacy.",
    isRecommended: false,
    readinessWeightPct: 5,
    acceptedTypes: ["application/pdf", "image/jpeg", "image/png"],
    allowMultiple: false
  }
];

export const VEHICLE_DOCUMENT_CONFIG_MAP = Object.fromEntries(
  VEHICLE_DOCUMENT_CONFIG.map((c) => [c.key, c])
) as Record<VehicleDocumentTypeKey, VehicleDocumentConfig>;

export function getReadinessBadgeVariant(score: number): ReadinessBadgeVariant {
  if (score >= 80) return "fleet-ready";
  if (score >= 55) return "mostly-ready";
  if (score >= 30) return "getting-started";
  return "docs-pending";
}

export function getReadinessBadgeLabel(variant: ReadinessBadgeVariant): string {
  switch (variant) {
    case "fleet-ready":
      return "Fleet Ready";
    case "mostly-ready":
      return "Mostly Ready";
    case "getting-started":
      return "Getting Started";
    case "docs-pending":
      return "Docs Pending";
  }
}

export function computeReadinessScore(uploadedApiValues: string[]): number {
  const uploaded = new Set(uploadedApiValues);
  return VEHICLE_DOCUMENT_CONFIG.reduce((sum, doc) => {
    return sum + (uploaded.has(doc.apiValue) ? doc.readinessWeightPct : 0);
  }, 0);
}

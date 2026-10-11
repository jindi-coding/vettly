export type ExperienceLevel = "junior" | "intermediate" | "senior" | "masterArtisan";
export type TechnicalWorkType = "residential" | "commercial" | "industrial";

export type ElectricalWorkType =
  | "wiring"
  | "dbBoard"
  | "faultFinding"
  | "installation"
  | "maintenance"
  | "solarInstallation"
  | "generatorSystems"
  | "industrialElectrical";

export type PlumbingWorkType =
  | "leakRepair"
  | "installation"
  | "drainage"
  | "geyser"
  | "maintenance"
  | "industrialPlumbing";

export type MechanicVehicleType =
  | "passengerVehicles"
  | "trucks"
  | "heavyMachinery"
  | "dieselEngines"
  | "agriculturalEquipment";

export type MechanicCapabilityType =
  | "diagnostics"
  | "engineRebuilds"
  | "mobileRepair"
  | "fleetMaintenance"
  | "suspension"
  | "electricalDiagnostics";

export type TechnicianSpecialization =
  | "hvac"
  | "applianceRepair"
  | "telecoms"
  | "networking"
  | "cctv"
  | "fibre"
  | "electronics"
  | "itSupport";

export type TechnicalOccupationSlug = "electrician" | "plumber" | "mechanic" | "technician";

export type CertificationStatus =
  | "PendingUpload"
  | "Uploaded"
  | "UnderReview"
  | "Verified"
  | "Rejected"
  | "Expired";

export interface CommonCapabilityFields {
  yearsExperience: number;
  experienceLevel: ExperienceLevel;
  workTypes: TechnicalWorkType[];
  emergencyCallout: boolean;
  ownTools: boolean;
}

export interface ElectricianCapabilityProfile extends CommonCapabilityFields {
  occupationSlug: "electrician";
  electricalWorkTypes: ElectricalWorkType[];
}

export interface PlumberCapabilityProfile extends CommonCapabilityFields {
  occupationSlug: "plumber";
  plumbingWorkTypes: PlumbingWorkType[];
}

export interface MechanicCapabilityProfile extends CommonCapabilityFields {
  occupationSlug: "mechanic";
  vehicleTypes: MechanicVehicleType[];
  mechanicCapabilities: MechanicCapabilityType[];
  diagnosticToolsAvailable: boolean;
  onSiteRepairAvailable: boolean;
}

export interface TechnicianCapabilityProfile extends CommonCapabilityFields {
  occupationSlug: "technician";
  specializations: TechnicianSpecialization[];
}

export type OccupationCapabilityProfile =
  | ElectricianCapabilityProfile
  | PlumberCapabilityProfile
  | MechanicCapabilityProfile
  | TechnicianCapabilityProfile;

export interface WorkerCertification {
  id: number;
  workerId: string;
  occupationSlug: string;
  certificationTypeKey: string;
  certificateName: string;
  issuingAuthority?: string;
  certificateNumber?: string;
  issueDate?: string;
  expiryDate?: string;
  status: CertificationStatus;
  fileName: string;
  uploadedAt: string;
  verifiedAt?: string;
  verificationNotes?: string;
  rejectionReason?: string | null;
  expiryNote?: string | null;
  replacementRequired?: boolean;
  isLatestAttempt?: boolean;
  isExpired: boolean;
  isExpiringSoon: boolean;
  contentType?: string | null;
  fileBase64?: string | null;
  /** Blob transport lifecycle: "PendingUpload", "Uploaded", "Failed", or "Deleted". Distinct from `status`. */
  uploadStatus?: string;
}

export interface TechCapabilityProfile {
  workerId: string;
  profiles: Partial<Record<TechnicalOccupationSlug, OccupationCapabilityProfile>>;
  certifications: WorkerCertification[];
}

export type ReadinessBadge = "fully-ready" | "mostly-ready" | "getting-started" | "incomplete";

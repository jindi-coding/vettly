import type { ComponentType } from "react";
import type { ZodTypeAny } from "zod";
import type {
  Control,
  FieldErrors,
  FieldValues,
  UseFormRegister,
  UseFormSetValue,
  UseFormWatch
} from "react-hook-form";

// ─── Step machine ─────────────────────────────────────────────────────────────

export type WorkflowStep = "core" | "occupation-requirements" | "vehicle-selector" | "review";

// ─── Core hire details (universal) ───────────────────────────────────────────

export interface CoreHireDetails {
  role: string;
  budgetRate: number;
  budgetTypeId: number;
  startDate: string;
  endDate?: string;
  isOpenEnded: boolean;
  duration?: string;
  workLocation: string;
  message: string;
}

// ─── Transport requirements ───────────────────────────────────────────────────

export interface DriverRequirements {
  vehicleProvision: "employer" | "worker" | "none";
  drivingType: "ehailing" | "private" | "company" | "delivery" | "general";
  licenseCode: "code8" | "code10" | "code14";
  pdpRequired: boolean;
  transmission: "manual" | "automatic" | "either";
  shiftWork: boolean;
  nightDriving: boolean;
  crossBorder: boolean;
}

export interface CourierRequirements {
  deliveryType: "food" | "parcel" | "documents" | "retail";
  vehicleProvision: "employer" | "worker" | "motorcycle" | "car";
  platform?: "ubereats" | "mrd" | "takealot" | "courierguy" | "other";
  deliveryArea?: string;
  expectedHoursPerWeek?: number;
  weekendWork: boolean;
  shiftWork: boolean;
}

export interface TruckDriverRequirements {
  truckAssignment: "fleet" | "employer" | "driverOnly";
  truckType: "rigid" | "articulated" | "refrigerated" | "flatbed" | "tautliner";
  licenseCode: "code10" | "code14";
  pdpRequired: boolean;
  longDistance: boolean;
  crossBorder: boolean;
  nightDriving: boolean;
  hazardousMaterials: boolean;
  loadType?: string;
  routeRegion?: string;
}

export type OccupationRequirements =
  | DriverRequirements
  | CourierRequirements
  | TruckDriverRequirements
  | Record<string, unknown>;

// ─── Workflow draft ───────────────────────────────────────────────────────────

export interface HireWorkflowDraft {
  workerProfileId: string;
  profileOccupationId?: number;
  occupationCategoryId?: number;
  occupationSlug?: string;
  core?: Partial<CoreHireDetails>;
  requirements?: Record<string, unknown>;
  currentStep: WorkflowStep;
}

// ─── Occupation section component contract ────────────────────────────────────

export type OccupationSectionProps = {
  register: UseFormRegister<FieldValues>;
  control: Control<FieldValues>;
  watch: UseFormWatch<FieldValues>;
  setValue: UseFormSetValue<FieldValues>;
  errors: FieldErrors<FieldValues>;
  occupationId?: number;
};

// ─── Occupation config (registry entry) ──────────────────────────────────────

export interface OccupationConfig {
  categoryId: number;
  categoryName: string;
  occupationName: string;
  slug: string;
  requirementsSection: ComponentType<OccupationSectionProps>;
  showsVehicleSelector: (requirements: Record<string, unknown>) => boolean;
  validationSchema: ZodTypeAny;
}

// ─── Hook return type ─────────────────────────────────────────────────────────

export interface UseHireWorkflowReturn {
  draft: HireWorkflowDraft | undefined;
  config: OccupationConfig | null;
  steps: WorkflowStep[];
  currentStep: WorkflowStep;
  currentIndex: number;
  isFirst: boolean;
  isLast: boolean;
  showsVehicleStep: boolean;
  goNext: (updatedReqs?: Record<string, unknown>) => void;
  goBack: () => void;
  saveCore: (core: Partial<CoreHireDetails>) => void;
  saveReqs: (requirements: Record<string, unknown>) => void;
}

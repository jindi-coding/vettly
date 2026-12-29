import type { OccupationConfig } from "../types/hireWorkflow.types";
import { driverSchema } from "../schemas/requirements/driver.schema";
import { courierSchema } from "../schemas/requirements/courier.schema";
import { truckDriverSchema } from "../schemas/requirements/truckDriver.schema";
import {
  electricianRequirementsSchema,
  plumberRequirementsSchema,
  mechanicRequirementsSchema,
  technicianRequirementsSchema
} from "../schemas/requirements/technical.schema";
import {
  technicalSchema,
  domesticSchema,
  warehouseSchema,
  careSchema,
  hospitalitySchema
} from "../schemas/requirements/categories.schema";
import { DriverRequirementsSection } from "../components/hire-workflow/occupation-sections/transport/DriverRequirementsSection";
import { CourierRequirementsSection } from "../components/hire-workflow/occupation-sections/transport/CourierRequirementsSection";
import { TruckDriverRequirementsSection } from "../components/hire-workflow/occupation-sections/transport/TruckDriverRequirementsSection";
import { ElectricianRequirementsSection } from "../components/hire-workflow/occupation-sections/technical/ElectricianRequirementsSection";
import { PlumberRequirementsSection } from "../components/hire-workflow/occupation-sections/technical/PlumberRequirementsSection";
import { MechanicRequirementsSection } from "../components/hire-workflow/occupation-sections/technical/MechanicRequirementsSection";
import { TechnicianRequirementsSection } from "../components/hire-workflow/occupation-sections/technical/TechnicianRequirementsSection";
import { TechnicalRequirementsSection } from "../components/hire-workflow/occupation-sections/TechnicalRequirementsSection";
import { DomesticRequirementsSection } from "../components/hire-workflow/occupation-sections/DomesticRequirementsSection";
import { WarehouseRequirementsSection } from "../components/hire-workflow/occupation-sections/WarehouseRequirementsSection";
import { CareRequirementsSection } from "../components/hire-workflow/occupation-sections/CareRequirementsSection";
import { HospitalityRequirementsSection } from "../components/hire-workflow/occupation-sections/HospitalityRequirementsSection";

// ─── Specific occupation entries (keyed by occupationId) ─────────────────────

const REGISTRY_BY_OCCUPATION_ID: Record<number, OccupationConfig> = {
  // Transport — Driver
  1001: {
    categoryId: 1,
    categoryName: "Transport",
    occupationName: "E-hailing Driver",
    slug: "e-hailing-driver",
    requirementsSection: DriverRequirementsSection,
    showsVehicleSelector: (req) => String(req.vehicleProvision) === "employer",
    validationSchema: driverSchema
  },
  // Transport — Courier
  1002: {
    categoryId: 1,
    categoryName: "Transport",
    occupationName: "Courier Driver",
    slug: "courier-driver",
    requirementsSection: CourierRequirementsSection,
    showsVehicleSelector: (req) => String(req.vehicleProvision) === "employer",
    validationSchema: courierSchema
  },
  // Transport — Truck Driver
  1003: {
    categoryId: 1,
    categoryName: "Transport",
    occupationName: "Truck Driver",
    slug: "truckdriver",
    requirementsSection: TruckDriverRequirementsSection,
    showsVehicleSelector: (req) => String(req.truckAssignment) === "fleet",
    validationSchema: truckDriverSchema
  },
  1004: {
    categoryId: 1,
    categoryName: "Transport",
    occupationName: "Taxi Driver",
    slug: "taxi-driver",
    requirementsSection: DriverRequirementsSection,
    showsVehicleSelector: (req) => String(req.vehicleProvision) === "employer",
    validationSchema: driverSchema
  },
  // Technical — Electrician
  2001: {
    categoryId: 2,
    categoryName: "Technical",
    occupationName: "Electrician",
    slug: "electrician",
    requirementsSection: ElectricianRequirementsSection,
    showsVehicleSelector: () => false,
    validationSchema: electricianRequirementsSchema
  },
  // Technical — Plumber
  2002: {
    categoryId: 2,
    categoryName: "Technical",
    occupationName: "Plumber",
    slug: "plumber",
    requirementsSection: PlumberRequirementsSection,
    showsVehicleSelector: () => false,
    validationSchema: plumberRequirementsSchema
  },
  // Technical — Mechanic
  2003: {
    categoryId: 2,
    categoryName: "Technical",
    occupationName: "Mechanic",
    slug: "mechanic",
    requirementsSection: MechanicRequirementsSection,
    showsVehicleSelector: (req) => Boolean(req.fleetMaintenanceRequired),
    validationSchema: mechanicRequirementsSchema
  },
  // Technical — Technician
  2004: {
    categoryId: 2,
    categoryName: "Technical",
    occupationName: "Technician",
    slug: "technician",
    requirementsSection: TechnicianRequirementsSection,
    showsVehicleSelector: () => false,
    validationSchema: technicianRequirementsSchema
  },
  // Domestic — Cleaner
  1201: {
    categoryId: 3,
    categoryName: "Domestic",
    occupationName: "Domestic Cleaner",
    slug: "domestic-cleaner",
    requirementsSection: DomesticRequirementsSection,
    showsVehicleSelector: () => false,
    validationSchema: domesticSchema
  },
  // Domestic — Garden
  1202: {
    categoryId: 3,
    categoryName: "Domestic",
    occupationName: "Garden Worker",
    slug: "garden",
    requirementsSection: DomesticRequirementsSection,
    showsVehicleSelector: () => false,
    validationSchema: domesticSchema
  },
  // Domestic — Caretaker
  1203: {
    categoryId: 3,
    categoryName: "Domestic",
    occupationName: "Caretaker",
    slug: "caretaker",
    requirementsSection: DomesticRequirementsSection,
    showsVehicleSelector: () => false,
    validationSchema: domesticSchema
  }
};

// ─── Category-level fallbacks (keyed by occupationCategoryId) ────────────────

const REGISTRY_BY_CATEGORY_ID: Record<number, OccupationConfig> = {
  // Technical
  2: {
    categoryId: 2,
    categoryName: "Technical",
    occupationName: "Technical Worker",
    slug: "technical",
    requirementsSection: TechnicalRequirementsSection,
    showsVehicleSelector: () => false,
    validationSchema: technicalSchema
  },
  // Domestic (fallback for unknown domestic occupation IDs)
  3: {
    categoryId: 3,
    categoryName: "Domestic",
    occupationName: "Domestic Worker",
    slug: "domestic",
    requirementsSection: DomesticRequirementsSection,
    showsVehicleSelector: () => false,
    validationSchema: domesticSchema
  },
  // Warehouse & Logistics
  4: {
    categoryId: 4,
    categoryName: "Warehouse & Logistics",
    occupationName: "Warehouse Worker",
    slug: "warehouse",
    requirementsSection: WarehouseRequirementsSection,
    showsVehicleSelector: () => false,
    validationSchema: warehouseSchema
  },
  // Care & Support
  5: {
    categoryId: 5,
    categoryName: "Care & Support",
    occupationName: "Care Worker",
    slug: "care",
    requirementsSection: CareRequirementsSection,
    showsVehicleSelector: () => false,
    validationSchema: careSchema
  },
  // Hospitality
  6: {
    categoryId: 6,
    categoryName: "Hospitality",
    occupationName: "Hospitality Worker",
    slug: "hospitality",
    requirementsSection: HospitalityRequirementsSection,
    showsVehicleSelector: () => false,
    validationSchema: hospitalitySchema
  }
};

// ─── Lookup ───────────────────────────────────────────────────────────────────

export function getOccupationConfig(
  occupationId?: number,
  occupationCategoryId?: number
): OccupationConfig | null {
  if (occupationId) {
    const byId = REGISTRY_BY_OCCUPATION_ID[occupationId];
    if (byId) return byId;
  }
  if (occupationCategoryId) {
    return REGISTRY_BY_CATEGORY_ID[occupationCategoryId] ?? null;
  }
  return null;
}

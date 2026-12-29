import type { CapabilityField } from './capabilityApi';

/**
 * Technical occupations have a fixed capability form (Vettly-fe components/capability/*ProfileSection);
 * every other occupation's fields come from `lookups/capability-fields/{occupationId}`, which the
 * backend seeds for general occupations (OccupationCapabilityFieldSeeder), falling back to
 * generalCapabilityConfig when none are seeded, as the web does.
 */

export type TechnicalSlug = 'electrician' | 'plumber' | 'mechanic' | 'technician';

export const technicalLabels: Record<TechnicalSlug, string> = {
  electrician: 'Electrician',
  plumber: 'Plumber',
  mechanic: 'Mechanic',
  technician: 'Technician',
};

export const isTechnicalSlug = (value: string): value is TechnicalSlug => value in technicalLabels;

export interface Choice {
  value: string;
  label: string;
}

export const experienceLevels: Choice[] = [
  { value: 'junior', label: 'Junior (0-2 years)' },
  { value: 'intermediate', label: 'Intermediate (2-5 years)' },
  { value: 'senior', label: 'Senior (5-10 years)' },
  { value: 'masterArtisan', label: 'Master Artisan (10+ years)' },
];

export const workTypes: Choice[] = [
  { value: 'residential', label: 'Residential' },
  { value: 'commercial', label: 'Commercial' },
  { value: 'industrial', label: 'Industrial' },
];

/** A multi-select stored in occupationSpecificData; at least one choice is required. */
export interface SpecificList {
  key: string;
  label: string;
  choices: Choice[];
}

/** A yes/no stored in occupationSpecificData. */
export interface SpecificFlag {
  key: string;
  label: string;
}

export const technicalFields: Record<
  TechnicalSlug,
  { lists: SpecificList[]; flags: SpecificFlag[]; flagsLabel?: string }
> = {
  electrician: {
    lists: [
      {
        key: 'electricalWorkTypes',
        label: 'Electrical work types',
        choices: [
          { value: 'wiring', label: 'Wiring' },
          { value: 'dbBoard', label: 'DB board' },
          { value: 'faultFinding', label: 'Fault finding' },
          { value: 'installation', label: 'Installation' },
          { value: 'maintenance', label: 'Maintenance' },
          { value: 'solarInstallation', label: 'Solar installation' },
          { value: 'generatorSystems', label: 'Generator systems' },
          { value: 'industrialElectrical', label: 'Industrial electrical' },
        ],
      },
    ],
    flags: [],
  },
  plumber: {
    lists: [
      {
        key: 'plumbingWorkTypes',
        label: 'Plumbing work types',
        choices: [
          { value: 'leakRepair', label: 'Leak repair' },
          { value: 'installation', label: 'Installation' },
          { value: 'drainage', label: 'Drainage' },
          { value: 'geyser', label: 'Geyser' },
          { value: 'maintenance', label: 'Maintenance' },
          { value: 'industrialPlumbing', label: 'Industrial plumbing' },
        ],
      },
    ],
    flags: [],
  },
  mechanic: {
    lists: [
      {
        key: 'vehicleTypes',
        label: 'Vehicle / equipment types',
        choices: [
          { value: 'passengerVehicles', label: 'Passenger vehicles' },
          { value: 'trucks', label: 'Trucks' },
          { value: 'heavyMachinery', label: 'Heavy machinery' },
          { value: 'dieselEngines', label: 'Diesel engines' },
          { value: 'agriculturalEquipment', label: 'Agricultural equipment' },
        ],
      },
      {
        key: 'mechanicCapabilities',
        label: 'Mechanic capabilities',
        choices: [
          { value: 'diagnostics', label: 'Diagnostics' },
          { value: 'engineRebuilds', label: 'Engine rebuilds' },
          { value: 'mobileRepair', label: 'Mobile / on-site repair' },
          { value: 'fleetMaintenance', label: 'Fleet maintenance' },
          { value: 'suspension', label: 'Suspension' },
          { value: 'electricalDiagnostics', label: 'Electrical diagnostics' },
        ],
      },
    ],
    flagsLabel: 'Equipment & availability',
    flags: [
      { key: 'diagnosticToolsAvailable', label: 'Diagnostic tools available' },
      { key: 'onSiteRepairAvailable', label: 'On-site / mobile repair available' },
    ],
  },
  technician: {
    lists: [
      {
        key: 'specializations',
        label: 'Specialisations',
        choices: [
          { value: 'hvac', label: 'HVAC' },
          { value: 'applianceRepair', label: 'Appliance repair' },
          { value: 'telecoms', label: 'Telecoms' },
          { value: 'networking', label: 'Networking' },
          { value: 'cctv', label: 'CCTV' },
          { value: 'fibre', label: 'Fibre' },
          { value: 'electronics', label: 'Electronics' },
          { value: 'itSupport', label: 'IT support' },
        ],
      },
    ],
    flags: [],
  },
};

export type GeneralValues = Record<string, boolean | string | string[] | number>;

/** Form state for general fields, from what was saved (or blanks). */
export function initialGeneralValues(
  fields: CapabilityField[],
  saved: Record<string, unknown> | null | undefined,
): GeneralValues {
  const values: GeneralValues = {};
  for (const field of fields) {
    // An earlier seed spelled this key "forkifliftLicenseValid"; profiles saved then still use it.
    const savedValue =
      saved?.[field.fieldKey] ??
      (field.fieldKey === 'forkliftLicenseValid' ? saved?.forkifliftLicenseValid : undefined);
    if (field.fieldType === 'checkbox') values[field.fieldKey] = savedValue === true;
    else if (field.fieldType === 'multiselect') {
      values[field.fieldKey] = Array.isArray(savedValue) ? savedValue.map(String) : [];
    } else if (field.fieldType === 'number') values[field.fieldKey] = Number(savedValue ?? 0) || 0;
    else values[field.fieldKey] = typeof savedValue === 'string' ? savedValue : '';
  }
  return values;
}

export function isFieldComplete(field: CapabilityField, value: unknown) {
  if (field.fieldType === 'checkbox') return value === true;
  if (field.fieldType === 'multiselect') return Array.isArray(value) && value.length > 0;
  if (field.fieldType === 'number') return Number(value) > 0;
  return Boolean(value);
}

// Vettly-fe GeneralCapabilitySection: unseeded fields are sorted into groups by type and wording.
const availabilityTerms = [
  'availability',
  'available',
  'shift',
  'weekend',
  'holiday',
  'overnight',
  'night',
  'live-in',
  'live-out',
  'full-time',
  'part-time',
  'flexible',
];

const complianceTerms = [
  'certified',
  'license',
  'licence',
  'permit',
  'pdp',
  'safety',
  'compliance',
  'trained',
  'first aid',
  'own transport',
  'own vehicle',
  'own equipment',
  'own tools',
];

const fieldMatches = (field: CapabilityField, terms: string[]) => {
  const text = `${field.fieldKey} ${field.label}`.toLowerCase();
  return terms.some((term) => text.includes(term));
};

export interface FieldGroup {
  title: string;
  description: string;
  fields: CapabilityField[];
}

/** Fields under their seeded groupName, or sorted into the web's groups when none is seeded. */
export function groupFields(fields: CapabilityField[]): FieldGroup[] {
  const ordered = [...fields].sort((a, b) => a.displayOrder - b.displayOrder);

  if (ordered.some((field) => field.groupName)) {
    const groups = new Map<string, CapabilityField[]>();
    for (const field of ordered) {
      const title = field.groupName || 'Other details';
      groups.set(title, [...(groups.get(title) ?? []), field]);
    }
    return Array.from(groups, ([title, items]) => ({
      title,
      description: 'Complete the details that match your experience.',
      fields: items,
    }));
  }

  const groups: FieldGroup[] = [
    {
      title: 'Key details',
      description: 'Experience, licences, and required profile details.',
      fields: [],
    },
    {
      title: 'Specialisations',
      description: 'Choose the areas, environments, or service types you cover.',
      fields: [],
    },
    {
      title: 'Skills and experience',
      description: 'Select the practical work you can confidently do.',
      fields: [],
    },
    {
      title: 'Availability',
      description: 'Let employers know when and how you can work.',
      fields: [],
    },
    {
      title: 'Equipment and compliance',
      description: 'Tools, transport, training, and safety-related details.',
      fields: [],
    },
  ];
  const [keyDetails, specialisations, skills, availability, compliance] = groups;
  for (const field of ordered) {
    if (field.fieldType === 'number' || field.fieldType === 'select') keyDetails.fields.push(field);
    else if (field.fieldType === 'multiselect') specialisations.fields.push(field);
    else if (fieldMatches(field, availabilityTerms)) availability.fields.push(field);
    else if (fieldMatches(field, complianceTerms)) compliance.fields.push(field);
    else skills.fields.push(field);
  }
  return groups.filter((group) => group.fields.length > 0);
}

// Vettly-fe certificationConfig: the readiness score on the technical capability page.

export type ReadinessBadge = 'fully-ready' | 'mostly-ready' | 'getting-started' | 'incomplete';

export function computeCapabilityReadiness(
  hasProfile: boolean,
  certCount: number,
  verifiedCertCount: number,
  yearsExperience: number,
  ownTools: boolean,
  emergencyCallout: boolean,
  experienceLevel: string | null,
) {
  let score = 0;
  if (hasProfile) score += 20;
  if (certCount > 0) score += 20;
  if (verifiedCertCount > 0) score += 20;
  if (yearsExperience >= 3) score += 15;
  if (ownTools) score += 10;
  if (emergencyCallout) score += 10;
  if (experienceLevel === 'senior' || experienceLevel === 'masterArtisan') score += 5;
  return Math.min(100, score);
}

export function getReadinessBadge(score: number): ReadinessBadge {
  if (score >= 85) return 'fully-ready';
  if (score >= 60) return 'mostly-ready';
  if (score >= 30) return 'getting-started';
  return 'incomplete';
}

export const readinessBadgeLabels: Record<ReadinessBadge, string> = {
  'fully-ready': 'Fully Ready',
  'mostly-ready': 'Mostly Ready',
  'getting-started': 'Getting Started',
  incomplete: 'Profile Incomplete',
};

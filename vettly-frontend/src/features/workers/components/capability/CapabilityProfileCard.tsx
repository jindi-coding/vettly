import { useState } from "react";
import { ChevronDown, ChevronUp } from "lucide-react";

import { useToast } from "@/components/feedback/ToastProvider";
import { useSaveTechCapabilityProfileMutation } from "@/features/workers/api/technicalCapabilityApi";
import { OCCUPATION_LABELS } from "@/features/workers/config/certificationConfig";
import type {
  TechnicalOccupationSlug,
  OccupationCapabilityProfile,
  ElectricianCapabilityProfile,
  PlumberCapabilityProfile,
  MechanicCapabilityProfile,
  TechnicianCapabilityProfile
} from "@/features/workers/types/technicalCapability.types";
import type {
  ElectricianCapabilityFormValues,
  PlumberCapabilityFormValues,
  MechanicCapabilityFormValues,
  TechnicianCapabilityFormValues
} from "@/features/workers/schemas/technicalCapability.schema";
import { ElectricianProfileSection } from "./ElectricianProfileSection";
import { PlumberProfileSection } from "./PlumberProfileSection";
import { MechanicProfileSection } from "./MechanicProfileSection";
import { TechnicianProfileSection } from "./TechnicianProfileSection";

interface Props {
  slug: TechnicalOccupationSlug;
  savedProfile?: OccupationCapabilityProfile;
}

export function CapabilityProfileCard({ slug, savedProfile }: Props) {
  const { showToast } = useToast();
  const [isOpen, setIsOpen] = useState(!savedProfile);
  const [saveProfile, { isLoading: isSaving }] = useSaveTechCapabilityProfileMutation();

  const handleSave = async (profile: OccupationCapabilityProfile) => {
    try {
      await saveProfile({ slug, profile }).unwrap();
      showToast({
        title: "Profile saved",
        description: `${OCCUPATION_LABELS[slug]} profile updated.`,
        variant: "success"
      });
    } catch {
      showToast({ title: "Failed to save", description: "Please try again.", variant: "error" });
    }
  };

  return (
    <div className="rounded-lg border bg-card shadow-sm">
      <button
        type="button"
        className="flex w-full items-center justify-between px-5 py-4 text-left"
        onClick={() => setIsOpen((v) => !v)}
        aria-expanded={isOpen}
      >
        <div>
          <h3 className="text-sm font-semibold">{OCCUPATION_LABELS[slug]}</h3>
          <p className="mt-0.5 text-xs text-muted-foreground">
            {savedProfile ? "Profile saved — expand to update" : "Profile not yet completed"}
          </p>
        </div>
        <div className="flex shrink-0 items-center gap-2">
          {savedProfile ? (
            <span className="rounded-md border border-teal-200 bg-teal-50 px-2 py-0.5 text-xs text-teal-700">
              Saved
            </span>
          ) : (
            <span className="rounded-md border border-amber-200 bg-amber-50 px-2 py-0.5 text-xs text-amber-700">
              Incomplete
            </span>
          )}
          {isOpen ? (
            <ChevronUp className="h-4 w-4 text-muted-foreground" aria-hidden="true" />
          ) : (
            <ChevronDown className="h-4 w-4 text-muted-foreground" aria-hidden="true" />
          )}
        </div>
      </button>

      {isOpen ? (
        <div className="border-t px-5 py-5">
          {slug === "electrician" ? (
            <ElectricianProfileSection
              defaultValues={savedProfile as ElectricianCapabilityProfile}
              onSave={async (v: ElectricianCapabilityFormValues) =>
                handleSave({ ...v, occupationSlug: "electrician" })
              }
              isSaving={isSaving}
            />
          ) : slug === "plumber" ? (
            <PlumberProfileSection
              defaultValues={savedProfile as PlumberCapabilityProfile}
              onSave={async (v: PlumberCapabilityFormValues) =>
                handleSave({ ...v, occupationSlug: "plumber" })
              }
              isSaving={isSaving}
            />
          ) : slug === "mechanic" ? (
            <MechanicProfileSection
              defaultValues={savedProfile as MechanicCapabilityProfile}
              onSave={async (v: MechanicCapabilityFormValues) =>
                handleSave({ ...v, occupationSlug: "mechanic" })
              }
              isSaving={isSaving}
            />
          ) : (
            <TechnicianProfileSection
              defaultValues={savedProfile as TechnicianCapabilityProfile}
              onSave={async (v: TechnicianCapabilityFormValues) =>
                handleSave({ ...v, occupationSlug: "technician" })
              }
              isSaving={isSaving}
            />
          )}
        </div>
      ) : null}
    </div>
  );
}

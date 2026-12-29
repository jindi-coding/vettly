import { useEffect } from "react";
import { useDispatch } from "react-redux";

import { initDraft } from "@/features/employers/store/hireWorkflowSlice";
import { useHireWorkflow } from "@/features/employers/hooks/useHireWorkflow";
import type { EmployerWorkerProfilePreview } from "@/features/employers/types/employer.types";
import { HireWorkflowProgress } from "./HireWorkflowProgress";
import { WorkerSummaryCard } from "./cards/WorkerSummaryCard";
import { CoreHireDetailsCard } from "./cards/CoreHireDetailsCard";
import { OccupationRequirementsCard } from "./cards/OccupationRequirementsCard";
import { VehicleSelectorCard } from "./cards/VehicleSelectorCard";
import { ReviewAndSendCard } from "./cards/ReviewAndSendCard";

interface Props {
  workerProfile: EmployerWorkerProfilePreview;
}

export function HireWorkflowStepper({ workerProfile }: Props) {
  const dispatch = useDispatch();

  useEffect(() => {
    dispatch(
      initDraft({
        workerProfileId: workerProfile.id,
        profileOccupationId: workerProfile.profileOccupationId,
        occupationCategoryId: workerProfile.occupationCategoryId,
        occupationSlug: undefined
      })
    );
    // Only init once per worker profile; profile values don't change within a session.
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [workerProfile.id]);

  const workflow = useHireWorkflow(workerProfile.id);
  const { currentStep, steps, draft } = workflow;

  if (!draft) {
    return null;
  }

  const { isCurrentlyEmployed, currentEngagement } = workerProfile;

  return (
    <div className="mx-auto max-w-2xl space-y-5 py-6">
      <WorkerSummaryCard profile={workerProfile} />

      {isCurrentlyEmployed ? (
        <div className="rounded-md border border-amber-200 bg-amber-50 px-4 py-3 text-sm text-amber-900">
          <p className="font-medium">This worker is currently employed</p>
          {currentEngagement ? (
            <p className="mt-0.5">
              Working as <strong>{currentEngagement.role}</strong>
              {currentEngagement.budgetRate ? (
                <>
                  {" "}
                  at{" "}
                  <strong>
                    R{currentEngagement.budgetRate}
                    {currentEngagement.budgetTypeName ? ` ${currentEngagement.budgetTypeName}` : ""}
                  </strong>
                </>
              ) : null}
              {currentEngagement.endDate ? (
                <>
                  {" "}
                  until{" "}
                  <strong>
                    {new Date(currentEngagement.endDate).toLocaleDateString("en-ZA", {
                      day: "numeric",
                      month: "short",
                      year: "numeric"
                    })}
                  </strong>
                </>
              ) : null}
              . You can still send a hire request — they may consider a better offer.
            </p>
          ) : (
            <p className="mt-0.5">
              You can still send a hire request — they may consider a better offer.
            </p>
          )}
        </div>
      ) : null}

      <HireWorkflowProgress steps={steps} currentStep={currentStep} />

      {currentStep === "core" && <CoreHireDetailsCard workflow={workflow} />}
      {currentStep === "occupation-requirements" && (
        <OccupationRequirementsCard workflow={workflow} />
      )}
      {currentStep === "vehicle-selector" && <VehicleSelectorCard workflow={workflow} />}
      {currentStep === "review" && (
        <ReviewAndSendCard workflow={workflow} workerProfile={workerProfile} />
      )}
    </div>
  );
}

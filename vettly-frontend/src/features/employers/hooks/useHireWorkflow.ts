import { useCallback, useMemo } from "react";

import { useAppDispatch, useAppSelector } from "@/store/hooks";
import { getOccupationConfig } from "../config/occupationRegistry";
import { saveCoreDetails, saveRequirements, setStep } from "../store/hireWorkflowSlice";
import type {
  CoreHireDetails,
  OccupationConfig,
  UseHireWorkflowReturn,
  WorkflowStep
} from "../types/hireWorkflow.types";

function computeSteps(config: OccupationConfig | null, showsVehicle: boolean): WorkflowStep[] {
  const steps: WorkflowStep[] = ["core"];
  if (config) steps.push("occupation-requirements");
  if (showsVehicle) steps.push("vehicle-selector");
  steps.push("review");
  return steps;
}

export function useHireWorkflow(workerProfileId: string): UseHireWorkflowReturn {
  const dispatch = useAppDispatch();
  const draft = useAppSelector((s) => s.hireWorkflow.drafts[workerProfileId]);

  const config = useMemo(
    () => getOccupationConfig(draft?.profileOccupationId, draft?.occupationCategoryId),
    [draft?.profileOccupationId, draft?.occupationCategoryId]
  );

  const showsVehicleStep = useMemo(() => {
    if (!config || !draft?.requirements) return false;
    return config.showsVehicleSelector(draft.requirements);
  }, [config, draft]);

  const steps = useMemo(() => computeSteps(config, showsVehicleStep), [config, showsVehicleStep]);

  const currentStep = draft?.currentStep ?? "core";
  const currentIndex = steps.indexOf(currentStep);

  const goBack = useCallback(() => {
    const prev = steps[currentIndex - 1];
    if (prev) dispatch(setStep({ workerProfileId, step: prev }));
  }, [steps, currentIndex, workerProfileId, dispatch]);

  // Accepts the latest requirements so the vehicle-selector step decision
  // reflects just-submitted values before Redux re-renders.
  const goNext = useCallback(
    (updatedReqs?: Record<string, unknown>) => {
      const reqsForCompute = updatedReqs ?? draft?.requirements ?? {};
      const vehicleNowVisible = config ? config.showsVehicleSelector(reqsForCompute) : false;
      const freshSteps = computeSteps(config, vehicleNowVisible);
      const idx = freshSteps.indexOf(currentStep);
      const next = freshSteps[idx + 1];
      if (next) dispatch(setStep({ workerProfileId, step: next }));
    },
    [config, draft?.requirements, currentStep, workerProfileId, dispatch]
  );

  const saveCore = useCallback(
    (core: Partial<CoreHireDetails>) => {
      dispatch(saveCoreDetails({ workerProfileId, core }));
    },
    [workerProfileId, dispatch]
  );

  const saveReqs = useCallback(
    (requirements: Record<string, unknown>) => {
      dispatch(saveRequirements({ workerProfileId, requirements }));
    },
    [workerProfileId, dispatch]
  );

  return {
    draft,
    config,
    steps,
    currentStep,
    currentIndex,
    isFirst: currentIndex === 0,
    isLast: currentIndex === steps.length - 1,
    showsVehicleStep,
    goNext,
    goBack,
    saveCore,
    saveReqs
  };
}

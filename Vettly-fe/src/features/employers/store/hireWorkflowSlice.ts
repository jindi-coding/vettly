import { createSlice, type PayloadAction } from "@reduxjs/toolkit";

import type { CoreHireDetails, HireWorkflowDraft, WorkflowStep } from "../types/hireWorkflow.types";

interface HireWorkflowState {
  drafts: Record<string, HireWorkflowDraft | undefined>;
}

const initialState: HireWorkflowState = {
  drafts: {}
};

export const hireWorkflowSlice = createSlice({
  name: "hireWorkflow",
  initialState,
  reducers: {
    initDraft(
      state,
      action: PayloadAction<{
        workerProfileId: string;
        profileOccupationId?: number;
        occupationCategoryId?: number;
        occupationSlug?: string;
      }>
    ) {
      const { workerProfileId } = action.payload;
      if (!state.drafts[workerProfileId]) {
        state.drafts[workerProfileId] = {
          ...action.payload,
          currentStep: "core"
        };
      }
    },
    saveCoreDetails(
      state,
      action: PayloadAction<{ workerProfileId: string; core: Partial<CoreHireDetails> }>
    ) {
      const draft = state.drafts[action.payload.workerProfileId];
      if (draft) {
        draft.core = { ...draft.core, ...action.payload.core };
      }
    },
    saveRequirements(
      state,
      action: PayloadAction<{ workerProfileId: string; requirements: Record<string, unknown> }>
    ) {
      const draft = state.drafts[action.payload.workerProfileId];
      if (draft) {
        draft.requirements = { ...draft.requirements, ...action.payload.requirements };
      }
    },
    setStep(state, action: PayloadAction<{ workerProfileId: string; step: WorkflowStep }>) {
      const draft = state.drafts[action.payload.workerProfileId];
      if (draft) {
        draft.currentStep = action.payload.step;
      }
    },
    clearDraft(state, action: PayloadAction<string>) {
      delete state.drafts[action.payload];
    }
  }
});

export const { initDraft, saveCoreDetails, saveRequirements, setStep, clearDraft } =
  hireWorkflowSlice.actions;

export default hireWorkflowSlice.reducer;

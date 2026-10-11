import { useRouter } from "next/router";
import { useEffect, useMemo, useState } from "react";
import type { FormEvent } from "react";
import { BriefcaseBusiness, Check, ChevronDown, RotateCcw, X } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  useGetOccupationLookupsQuery,
  useGetWorkerOccupationsQuery,
  useSaveWorkerOccupationsMutation
} from "@/features/workers/api/workersApi";
import { WorkerOnboardingFormShell } from "@/features/workers/components/WorkerOnboardingFormShell";
import { workerOccupationSelectionSchema } from "@/features/workers/schemas/worker.schema";
import type { OccupationLookup } from "@/features/workers/types/worker.types";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { cn } from "@/lib/utils";

function groupOccupations(occupations: OccupationLookup[]) {
  return occupations.reduce<Record<string, OccupationLookup[]>>((groups, occupation) => {
    const category = getOccupationCategory(occupation);
    groups[category] = [...(groups[category] ?? []), occupation];
    return groups;
  }, {});
}

function getOccupationCategory(occupation: OccupationLookup) {
  return occupation.categoryName || occupation.categoryCode || "General";
}

function getCategoryForOccupationId(occupations: OccupationLookup[], occupationId: number) {
  const occupation = occupations.find((item) => item.id === occupationId);

  return occupation ? getOccupationCategory(occupation) : null;
}

function validateCategorySelection(occupations: OccupationLookup[], occupationIds: number[]) {
  const categories = new Set(
    occupationIds
      .map((occupationId) => getCategoryForOccupationId(occupations, occupationId))
      .filter((category): category is string => Boolean(category))
  );

  if (categories.size > 1) {
    return "Select occupations from one category only.";
  }

  if (occupationIds.length > 3) {
    return "Select no more than three occupations in your chosen category.";
  }

  return null;
}

export default function WorkerOccupationsPage() {
  return (
    <RequireAuth roles={["worker"]}>
      <WorkerOccupationsContent />
    </RequireAuth>
  );
}

function WorkerOccupationsContent() {
  const router = useRouter();
  const { showToast } = useToast();
  const { data, isLoading, isFetching, isError, refetch } = useGetOccupationLookupsQuery();
  const { data: savedOccupations, isLoading: isLoadingSavedOccupations } =
    useGetWorkerOccupationsQuery();
  const [saveWorkerOccupations, { isLoading: isSaving }] = useSaveWorkerOccupationsMutation();
  const [selectedOccupationIds, setSelectedOccupationIds] = useState<number[]>([]);
  const [openCategories, setOpenCategories] = useState<string[]>([]);
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const occupations = useMemo(() => data ?? [], [data]);
  const groupedOccupations = useMemo(() => groupOccupations(occupations), [occupations]);
  const selectedOccupations = useMemo(
    () => occupations.filter((occupation) => selectedOccupationIds.includes(occupation.id)),
    [occupations, selectedOccupationIds]
  );
  const selectedCategories = [...new Set(selectedOccupations.map(getOccupationCategory))];
  const selectedCategory = selectedCategories[0] ?? null;

  useEffect(() => {
    if (savedOccupations) {
      window.setTimeout(() => setSelectedOccupationIds(savedOccupations.occupationIds), 0);
    }
  }, [savedOccupations]);

  const toggleCategory = (category: string) => {
    setOpenCategories((current) =>
      current.includes(category)
        ? current.filter((item) => item !== category)
        : [...current, category]
    );
  };

  const toggleOccupation = (occupationId: number) => {
    setApiErrors([]);
    setSelectedOccupationIds((current) => {
      if (current.includes(occupationId)) {
        return current.filter((id) => id !== occupationId);
      }

      const occupationCategory = getCategoryForOccupationId(occupations, occupationId);
      const currentCategories = new Set(
        current
          .map((id) => getCategoryForOccupationId(occupations, id))
          .filter((category): category is string => Boolean(category))
      );

      if (
        currentCategories.size &&
        occupationCategory &&
        !currentCategories.has(occupationCategory)
      ) {
        setApiErrors([
          "You can only select occupations from one category. Clear your selection to choose another category."
        ]);
        return current;
      }

      if (current.length >= 3) {
        setApiErrors(["You can select a maximum of three occupations in your chosen category."]);
        return current;
      }

      return [...current, occupationId];
    });
  };

  const removeOccupation = (occupationId: number) => {
    setSelectedOccupationIds((current) => current.filter((id) => id !== occupationId));
  };

  const clearSelections = () => {
    setApiErrors([]);
    setSelectedOccupationIds([]);
  };

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();

    const result = workerOccupationSelectionSchema.safeParse({
      occupationIds: selectedOccupationIds
    });
    const categoryError = validateCategorySelection(occupations, selectedOccupationIds);

    if (!result.success || categoryError) {
      setApiErrors([
        ...(!result.success ? result.error.errors.map((error) => error.message) : []),
        ...(categoryError ? [categoryError] : [])
      ]);
      return;
    }

    try {
      setApiErrors([]);
      await saveWorkerOccupations(result.data).unwrap();
      showToast({
        title: "Occupations saved",
        description: "Your worker occupation selections have been updated.",
        variant: "success"
      });
      await router.push("/worker/documents");
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  };

  if (isLoading || isFetching || isLoadingSavedOccupations) {
    return (
      <DashboardLayout
        title="Worker occupations"
        description="Choose the work categories connected to your profile."
      >
        <LoadingState label="Loading occupations" />
      </DashboardLayout>
    );
  }

  if (isError) {
    return (
      <DashboardLayout
        title="Worker occupations"
        description="Choose the work categories connected to your profile."
      >
        <ErrorState
          description="Unable to load occupation options."
          onRetry={() => void refetch()}
        />
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout
      title="Worker occupations"
      description="Choose the work categories connected to your profile."
    >
      <WorkerOnboardingFormShell
        title="Occupation selection"
        description="Choose one category, then select up to three occupations under it. You can update these selections later."
        errorMessages={apiErrors}
        onSubmit={handleSubmit}
        footer={
          <>
            <Button
              disabled={!selectedOccupationIds.length || isSaving}
              onClick={clearSelections}
              type="button"
              variant="outline"
            >
              <RotateCcw className="h-4 w-4" aria-hidden="true" />
              Clear
            </Button>
            <Button disabled={!selectedOccupationIds.length || isSaving} type="submit">
              {isSaving ? "Saving" : "Save and continue"}
            </Button>
          </>
        }
      >
        <section className="rounded-md border bg-muted/30 p-4">
          <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
            <div>
              <h3 className="text-sm font-semibold">Selected occupations</h3>
              <p className="mt-1 text-sm text-muted-foreground">
                {selectedOccupationIds.length
                  ? `${selectedOccupationIds.length} of 3 selected in ${selectedCategory}`
                  : "No occupations selected yet."}
              </p>
            </div>
            {selectedCategories.length ? (
              <div className="flex flex-wrap gap-2">
                {selectedCategories.map((category) => (
                  <span
                    className="rounded-md bg-primary/10 px-2 py-1 text-xs font-medium text-primary"
                    key={category}
                  >
                    {category}
                  </span>
                ))}
              </div>
            ) : null}
          </div>

          {selectedOccupations.length ? (
            <div className="mt-4 flex flex-wrap gap-2">
              {selectedOccupations.map((occupation) => (
                <button
                  className="inline-flex min-h-11 items-center gap-2 rounded-md border bg-card px-3 py-2 text-sm transition-all duration-300 ease-[cubic-bezier(0.22,1,0.36,1)] hover:-translate-y-0.5 hover:shadow-sm"
                  key={occupation.id}
                  onClick={() => removeOccupation(occupation.id)}
                  type="button"
                >
                  {occupation.name}
                  <X className="h-3.5 w-3.5 text-muted-foreground" aria-hidden="true" />
                </button>
              ))}
            </div>
          ) : null}
        </section>

        <section className="space-y-5">
          {Object.keys(groupedOccupations).length === 0 ? (
            <div className="rounded-md border border-dashed bg-card p-8 text-center">
              <h3 className="text-sm font-semibold">No occupation options configured</h3>
              <p className="mt-1 text-sm text-muted-foreground">
                Occupation choices are loaded from Vettly&apos;s occupation lookup service.
              </p>
            </div>
          ) : null}

          {Object.entries(groupedOccupations).map(([category, categoryOccupations]) => (
            <div className="overflow-hidden rounded-md border bg-card" key={category}>
              <button
                className="flex w-full items-center justify-between gap-3 px-4 py-3 text-left hover:bg-muted/40"
                onClick={() => toggleCategory(category)}
                type="button"
              >
                <span className="flex min-w-0 items-center gap-2">
                  <BriefcaseBusiness className="h-4 w-4 shrink-0 text-primary" aria-hidden="true" />
                  <span className="font-semibold">{category}</span>
                  <span className="rounded-md bg-muted px-2 py-0.5 text-xs text-muted-foreground">
                    {categoryOccupations.length}
                  </span>
                  {selectedCategory === category ? (
                    <span className="rounded-md bg-primary/10 px-2 py-0.5 text-xs font-medium text-primary">
                      Selected category
                    </span>
                  ) : null}
                </span>
                <ChevronDown
                  className={cn(
                    "h-4 w-4 shrink-0 text-muted-foreground transition-transform duration-300",
                    openCategories.includes(category) && "rotate-180"
                  )}
                  aria-hidden="true"
                />
              </button>

              {openCategories.includes(category) ? (
                <div className="grid gap-3 border-t p-4 sm:grid-cols-2">
                  {categoryOccupations.map((occupation) => {
                    const isSelected = selectedOccupationIds.includes(occupation.id);
                    const isDifferentCategory = Boolean(
                      selectedCategory && getOccupationCategory(occupation) !== selectedCategory
                    );
                    const isMaxReached = selectedOccupationIds.length >= 3 && !isSelected;
                    const isDisabledByRule = isDifferentCategory || isMaxReached;

                    return (
                      <button
                        className={cn(
                          "vettly-surface flex min-h-16 items-start justify-between gap-3 rounded-md border bg-card p-4 text-left",
                          isSelected && "border-primary bg-primary/5 shadow-sm",
                          isDisabledByRule && "opacity-50"
                        )}
                        key={occupation.id}
                        onClick={() => toggleOccupation(occupation.id)}
                        type="button"
                      >
                        <span className="min-w-0">
                          <span className="block font-medium">{occupation.name}</span>
                          {occupation.description ? (
                            <span className="mt-1 block text-xs leading-relaxed text-muted-foreground">
                              {occupation.description}
                            </span>
                          ) : null}
                        </span>
                        <span
                          className={cn(
                            "flex h-6 w-6 shrink-0 items-center justify-center rounded-md border transition-all duration-300",
                            isSelected
                              ? "border-primary bg-primary text-primary-foreground"
                              : "border-input bg-background"
                          )}
                        >
                          {isSelected ? <Check className="h-4 w-4" aria-hidden="true" /> : null}
                        </span>
                      </button>
                    );
                  })}
                </div>
              ) : null}
            </div>
          ))}
        </section>
      </WorkerOnboardingFormShell>
    </DashboardLayout>
  );
}

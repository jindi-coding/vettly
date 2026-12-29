import { useMemo, useState } from "react";
import { LockKeyhole, Search, ShieldCheck, SlidersHorizontal } from "lucide-react";
import Link from "next/link";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Select } from "@/components/ui/select";
import {
  useGetEmployerAccessStatusQuery,
  useGetEmployerProfileQuery,
  useGetProvinceLookupsQuery,
  useSearchEmployerWorkersQuery
} from "@/features/employers/api/employersApi";
import type {
  EmployerWorkerSearchFilters,
  EmployerWorkerSearchResult
} from "@/features/employers/types/employer.types";
import { isIdentityVerificationAcceptableStatus } from "@/features/verification/components/WorkerIdentityVerificationForm";
import { useGetMyVerificationSummaryQuery } from "@/features/verification/api/verificationApi";
import { WorkerReviewsSummary } from "@/features/ratings/components/WorkerReviewsSummary";
import { useGetWorkerReputationQuery } from "@/features/ratings/api/reputationApi";
import { useGetOccupationLookupsQuery } from "@/features/workers/api/workersApi";
import { cn } from "@/lib/utils";

const pageSize = 9;

const verificationOptions = [
  { value: "", label: "Any verification" },
  { value: "verified", label: "Verified" },
  { value: "pending", label: "Pending" },
  { value: "rejected", label: "Rejected" }
];

function isPaidSubscriptionStatus(status?: string | null) {
  const normalized = String(status ?? "")
    .replace(/\s+/g, "")
    .toLowerCase();
  return ["active", "paid", "completed", "current", "trialing"].includes(normalized);
}

function WorkerSearchSkeleton() {
  return (
    <div className="grid gap-4 lg:grid-cols-3">
      {Array.from({ length: 6 }).map((_, index) => (
        <div className="rounded-md border bg-card p-5" key={index}>
          <div className="h-5 w-32 animate-pulse rounded bg-muted" />
          <div className="mt-4 h-4 w-44 animate-pulse rounded bg-muted" />
          <div className="mt-2 h-4 w-28 animate-pulse rounded bg-muted" />
          <div className="mt-6 grid grid-cols-2 gap-3">
            <div className="h-14 animate-pulse rounded bg-muted" />
            <div className="h-14 animate-pulse rounded bg-muted" />
          </div>
        </div>
      ))}
    </div>
  );
}

function WorkerCard({ worker }: { worker: EmployerWorkerSearchResult }) {
  const name = worker.isUnlocked ? worker.displayName || worker.maskedName : worker.maskedName;
  const workerProfileId = Number(worker.id);
  const { data: reputation } = useGetWorkerReputationQuery(workerProfileId, {
    skip: !workerProfileId
  });
  const trustScore = reputation?.trustScore ?? worker.trustScore;
  const hasTrustScore = trustScore > 0;
  const trustLabel = trustScore > 0 ? String(Math.round(trustScore)) : "Not hired yet";

  return (
    <article className="rounded-md border bg-card p-5 shadow-sm">
      <div className="flex items-start justify-between gap-3">
        <div className="min-w-0">
          <h2 className="truncate text-base font-semibold">{name}</h2>
          <p className="mt-1 text-sm text-muted-foreground">{worker.primaryOccupation}</p>
        </div>
        <span
          className={cn(
            "rounded-md px-2 py-1 text-xs font-medium",
            worker.isAvailable ? "bg-primary/10 text-primary" : "bg-muted text-muted-foreground"
          )}
        >
          {worker.isAvailable ? "Available" : "Unavailable"}
        </span>
      </div>

      <div className="mt-4 flex flex-wrap gap-2">
        <span className="rounded-md border px-2 py-1 text-xs text-muted-foreground">
          {worker.verificationStatus}
        </span>
        <span className="rounded-md border px-2 py-1 text-xs text-muted-foreground">
          {worker.city || "City hidden"}
          {worker.province ? `, ${worker.province}` : ""}
        </span>
      </div>

      <div className="mt-5 grid grid-cols-3 gap-3 text-sm">
        <div className="rounded-md bg-muted/40 p-3">
          <p className="text-xs text-muted-foreground">Experience</p>
          <p className="mt-1 font-semibold">{worker.yearsExperience} yrs</p>
        </div>
        <div className="rounded-md bg-muted/40 p-3">
          <p className="text-xs text-muted-foreground">Demand</p>
          <p className="mt-1 font-semibold">{worker.demandScore}</p>
        </div>
        <div className="rounded-md bg-muted/40 p-3">
          <p className="text-xs text-muted-foreground">Trust</p>
          <p
            className={cn(
              "mt-1 font-semibold",
              hasTrustScore ? "" : "text-xs italic text-muted-foreground"
            )}
          >
            {trustLabel}
          </p>
        </div>
      </div>

      {worker.occupations.length ? (
        <div className="mt-4 flex flex-wrap gap-2">
          {worker.occupations.slice(0, 3).map((occupation) => (
            <span
              className="rounded-md bg-primary/10 px-2 py-1 text-xs font-medium text-primary"
              key={occupation}
            >
              {occupation}
            </span>
          ))}
        </div>
      ) : null}

      <WorkerReviewsSummary workerProfileId={workerProfileId} variant="compact" />

      <div className="mt-5 border-t pt-4">
        {worker.isUnlocked ? (
          <Button asChild className="w-full" size="sm" variant="outline">
            <Link href={`/employer/workers/${encodeURIComponent(worker.id)}`}>View profile</Link>
          </Button>
        ) : (
          <Button asChild className="w-full" size="sm">
            <Link href={`/employer/workers/${encodeURIComponent(worker.id)}/unlock`}>
              <LockKeyhole className="h-4 w-4" aria-hidden="true" />
              Unlock profile
            </Link>
          </Button>
        )}
      </div>
    </article>
  );
}

function EmployerWorkerSearchContent() {
  const [filters, setFilters] = useState<EmployerWorkerSearchFilters>({
    page: 1,
    pageSize,
    sortBy: "demandScore",
    sortDirection: "desc"
  });
  const profileQuery = useGetEmployerProfileQuery();
  const accessQuery = useGetEmployerAccessStatusQuery();
  const individualSummaryQuery = useGetMyVerificationSummaryQuery({
    subjectType: "EmployerIndividual"
  });
  const { data: occupations = [] } = useGetOccupationLookupsQuery();
  const { data: provinces = [] } = useGetProvinceLookupsQuery();
  const isIndividualEmployer = profileQuery.data?.employerType === "Individual";
  const hasPaidSubscription = isPaidSubscriptionStatus(accessQuery.data?.subscriptionStatus);
  const individualIdentityVerified =
    isIdentityVerificationAcceptableStatus(
      individualSummaryQuery.data?.saIdStatus ?? individualSummaryQuery.data?.identityStatus
    ) &&
    isIdentityVerificationAcceptableStatus(
      individualSummaryQuery.data?.faceMatchStatus ?? individualSummaryQuery.data?.selfieStatus
    );
  const blockWorkerSearch =
    isIndividualEmployer && (!hasPaidSubscription || !individualIdentityVerified);
  const { data, isLoading, isFetching, isError, refetch } = useSearchEmployerWorkersQuery(filters, {
    skip:
      blockWorkerSearch ||
      profileQuery.isLoading ||
      accessQuery.isLoading ||
      individualSummaryQuery.isLoading
  });
  const totalPages = Math.max(1, Math.ceil((data?.total ?? 0) / pageSize));
  const hasResults = Boolean(data?.data.length);
  const resultRange = useMemo(() => {
    if (!data?.total) {
      return "0 workers";
    }

    const start = (filters.page - 1) * pageSize + 1;
    const end = Math.min(filters.page * pageSize, data.total);
    return `${start}-${end} of ${data.total} workers`;
  }, [data?.total, filters.page]);

  const updateFilter = <TKey extends keyof EmployerWorkerSearchFilters>(
    key: TKey,
    value: EmployerWorkerSearchFilters[TKey]
  ) => {
    setFilters((current) => ({ ...current, [key]: value, page: 1 }));
  };

  if (profileQuery.isLoading || accessQuery.isLoading || individualSummaryQuery.isLoading) {
    return (
      <DashboardLayout
        title="Worker search"
        description="Search verified worker summaries and unlock profiles when ready."
      >
        <LoadingState label="Checking employer access" />
      </DashboardLayout>
    );
  }

  if (blockWorkerSearch) {
    const needsPayment = !hasPaidSubscription;

    return (
      <DashboardLayout
        title="Worker search"
        description="Search verified worker summaries and unlock profiles when ready."
      >
        <div className="rounded-md border bg-card p-6">
          <div className="flex items-start gap-3">
            <ShieldCheck className="mt-0.5 h-5 w-5 shrink-0 text-primary" aria-hidden="true" />
            <div>
              <h1 className="text-base font-semibold">
                {needsPayment
                  ? "Complete payment to browse workers"
                  : "Verify your identity to browse workers"}
              </h1>
              <p className="mt-2 text-sm text-muted-foreground">
                {needsPayment
                  ? "Individual employers need an active subscription before worker search is available."
                  : "Individual employers must complete ID and selfie verification before viewing worker profiles."}
              </p>
              <Button asChild className="mt-4" size="sm">
                <Link href={needsPayment ? "/employer/billing" : "/employer/verification"}>
                  {needsPayment ? "Go to billing" : "Verify identity"}
                </Link>
              </Button>
            </div>
          </div>
        </div>
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout
      title="Worker search"
      description="Search verified worker summaries and unlock profiles when ready."
    >
      <div className="space-y-5">
        <section className="rounded-md border bg-card p-5">
          <div className="flex items-center gap-2">
            <Search className="h-5 w-5 text-primary" aria-hidden="true" />
            <h1 className="text-base font-semibold">Search workers</h1>
          </div>
          <div className="mt-4 grid gap-3 lg:grid-cols-[1.4fr_0.8fr_0.8fr]">
            <div className="space-y-2">
              <Label htmlFor="search">Search</Label>
              <Input
                id="search"
                placeholder="Search by skill, occupation, city"
                value={filters.search ?? ""}
                onChange={(event) => updateFilter("search", event.currentTarget.value)}
              />
            </div>
            <div className="space-y-2">
              <Label htmlFor="sortBy">Sort</Label>
              <Select
                id="sortBy"
                value={filters.sortBy}
                onChange={(event) =>
                  updateFilter(
                    "sortBy",
                    event.currentTarget.value as EmployerWorkerSearchFilters["sortBy"]
                  )
                }
              >
                <option value="demandScore">Demand score</option>
                <option value="trustScore">Trust score</option>
                <option value="experience">Experience</option>
              </Select>
            </div>
            <div className="space-y-2">
              <Label htmlFor="sortDirection">Direction</Label>
              <Select
                id="sortDirection"
                value={filters.sortDirection}
                onChange={(event) =>
                  updateFilter(
                    "sortDirection",
                    event.currentTarget.value as EmployerWorkerSearchFilters["sortDirection"]
                  )
                }
              >
                <option value="desc">Highest first</option>
                <option value="asc">Lowest first</option>
              </Select>
            </div>
          </div>
        </section>

        <section className="grid gap-5 lg:grid-cols-[18rem_1fr]">
          <aside className="rounded-md border bg-card p-5">
            <div className="flex items-center gap-2">
              <SlidersHorizontal className="h-5 w-5 text-primary" aria-hidden="true" />
              <h2 className="text-base font-semibold">Filters</h2>
            </div>
            <div className="mt-4 space-y-4">
              <div className="space-y-2">
                <Label htmlFor="occupationId">Occupation</Label>
                <Select
                  id="occupationId"
                  value={filters.occupationId ?? 0}
                  onChange={(event) =>
                    updateFilter("occupationId", Number(event.currentTarget.value) || undefined)
                  }
                >
                  <option value={0}>All occupations</option>
                  {occupations.map((occupation) => (
                    <option key={occupation.id} value={occupation.id}>
                      {occupation.name}
                    </option>
                  ))}
                </Select>
              </div>
              <div className="space-y-2">
                <Label htmlFor="provinceId">Province</Label>
                <Select
                  id="provinceId"
                  value={filters.provinceId ?? 0}
                  onChange={(event) =>
                    updateFilter("provinceId", Number(event.currentTarget.value) || undefined)
                  }
                >
                  <option value={0}>All provinces</option>
                  {provinces.map((province) => (
                    <option key={province.id} value={province.id}>
                      {province.name}
                    </option>
                  ))}
                </Select>
              </div>
              <div className="space-y-2">
                <Label htmlFor="city">City</Label>
                <Input
                  id="city"
                  value={filters.city ?? ""}
                  onChange={(event) => updateFilter("city", event.currentTarget.value)}
                />
              </div>
              <div className="space-y-2">
                <Label htmlFor="verificationStatus">Verification</Label>
                <Select
                  id="verificationStatus"
                  value={filters.verificationStatus ?? ""}
                  onChange={(event) =>
                    updateFilter("verificationStatus", event.currentTarget.value || undefined)
                  }
                >
                  {verificationOptions.map((option) => (
                    <option key={option.value} value={option.value}>
                      {option.label}
                    </option>
                  ))}
                </Select>
              </div>
              <div className="grid grid-cols-2 gap-3">
                <div className="space-y-2">
                  <Label htmlFor="minExperience">Min exp</Label>
                  <Input
                    id="minExperience"
                    min={0}
                    type="number"
                    value={filters.minExperience ?? ""}
                    onChange={(event) =>
                      updateFilter(
                        "minExperience",
                        event.currentTarget.value ? Number(event.currentTarget.value) : undefined
                      )
                    }
                  />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="maxExperience">Max exp</Label>
                  <Input
                    id="maxExperience"
                    min={0}
                    type="number"
                    value={filters.maxExperience ?? ""}
                    onChange={(event) =>
                      updateFilter(
                        "maxExperience",
                        event.currentTarget.value ? Number(event.currentTarget.value) : undefined
                      )
                    }
                  />
                </div>
              </div>
              <label className="flex items-center gap-3 rounded-md border p-3 text-sm">
                <input
                  checked={Boolean(filters.isAvailable)}
                  className="h-4 w-4"
                  onChange={(event) =>
                    updateFilter("isAvailable", event.currentTarget.checked ? true : undefined)
                  }
                  type="checkbox"
                />
                Available workers only
              </label>
              <Button
                className="w-full"
                onClick={() =>
                  setFilters({ page: 1, pageSize, sortBy: "demandScore", sortDirection: "desc" })
                }
                type="button"
                variant="outline"
              >
                Clear filters
              </Button>
            </div>
          </aside>

          <div className="space-y-4">
            <div className="flex flex-col gap-2 rounded-md border bg-card p-4 sm:flex-row sm:items-center sm:justify-between">
              <div>
                <p className="text-sm font-medium">{resultRange}</p>
                <p className="text-xs text-muted-foreground">
                  Worker contact details are masked until profile unlock.
                </p>
              </div>
              <div className="flex items-center gap-2 text-xs text-muted-foreground">
                <ShieldCheck className="h-4 w-4 text-primary" aria-hidden="true" />
                Verification-first summaries
              </div>
            </div>

            {isLoading || isFetching ? <WorkerSearchSkeleton /> : null}

            {!isLoading && !isFetching && isError ? (
              <ErrorState description="Unable to search workers." onRetry={() => void refetch()} />
            ) : null}

            {!isLoading && !isFetching && !isError && !hasResults ? (
              <div className="rounded-md border border-dashed bg-card p-8 text-center">
                <h2 className="text-base font-semibold">No workers found</h2>
                <p className="mt-2 text-sm text-muted-foreground">
                  Try changing your search terms or clearing filters.
                </p>
              </div>
            ) : null}

            {!isLoading && !isFetching && !isError && hasResults ? (
              <div className="grid gap-4 lg:grid-cols-3">
                {data?.data.map((worker) => (
                  <WorkerCard key={worker.id} worker={worker} />
                ))}
              </div>
            ) : null}

            <div className="flex items-center justify-between rounded-md border bg-card p-4">
              <Button
                disabled={filters.page <= 1 || isFetching}
                onClick={() =>
                  setFilters((current) => ({ ...current, page: Math.max(1, current.page - 1) }))
                }
                type="button"
                variant="outline"
              >
                Previous
              </Button>
              <span className="text-sm text-muted-foreground">
                Page {filters.page} of {totalPages}
              </span>
              <Button
                disabled={filters.page >= totalPages || isFetching}
                onClick={() => setFilters((current) => ({ ...current, page: current.page + 1 }))}
                type="button"
                variant="outline"
              >
                Next
              </Button>
            </div>
          </div>
        </section>
      </div>
    </DashboardLayout>
  );
}

export default function EmployerWorkerSearchPage() {
  return (
    <RequireAuth roles={["employer"]}>
      <EmployerWorkerSearchContent />
    </RequireAuth>
  );
}

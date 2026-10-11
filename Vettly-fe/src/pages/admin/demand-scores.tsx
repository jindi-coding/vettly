import type { FormEvent } from "react";
import { useMemo, useState } from "react";
import { Activity, BarChart3, Clock3, RefreshCw, Search, ShieldAlert } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  useGetProfileOccupationDemandScoreHistoryQuery,
  useRecalculateAllDemandScoresMutation,
  useRecalculateProfileDemandScoresMutation,
  useRecalculateProfileOccupationDemandScoreMutation,
  useSearchDemandScoresQuery
} from "@/features/admin/api/adminApi";
import type {
  DemandScoreRecalculationResult,
  DemandScoreSearchItem
} from "@/features/admin/types/admin.types";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";

const pageSize = 10;

function formatDate(value?: string | null) {
  if (!value) {
    return "Not set";
  }

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return value;
  }

  return new Intl.DateTimeFormat("en-ZA", {
    day: "2-digit",
    month: "short",
    year: "numeric",
    hour: "2-digit",
    minute: "2-digit"
  }).format(date);
}

function parsePositiveId(value: string) {
  const id = Number(value);

  return Number.isInteger(id) && id > 0 ? id : null;
}

type GroupedDemandScoreProfile = {
  profileId: number;
  workerName: string;
  workerEmail?: string;
  occupations: DemandScoreSearchItem[];
  averageScore: number;
  highestScore: number;
  lowestScore: number;
  lastCalculatedAt?: string | null;
};

function getDateTime(value?: string | null) {
  if (!value) {
    return 0;
  }

  const date = new Date(value);

  return Number.isNaN(date.getTime()) ? 0 : date.getTime();
}

function groupDemandScores(items: DemandScoreSearchItem[]) {
  const groups = new Map<number, DemandScoreSearchItem[]>();

  items.forEach((item) => {
    const currentItems = groups.get(item.profileId) ?? [];
    currentItems.push(item);
    groups.set(item.profileId, currentItems);
  });

  return Array.from(groups.entries()).map(([profileId, occupations]) => {
    const scores = occupations.map((occupation) => occupation.currentScore);
    const totalScore = scores.reduce((total, score) => total + score, 0);
    const sortedByDate = [...occupations].sort(
      (first, second) => getDateTime(second.lastCalculatedAt) - getDateTime(first.lastCalculatedAt)
    );

    return {
      profileId,
      workerName: occupations[0]?.workerName ?? "Worker",
      workerEmail: occupations[0]?.workerEmail,
      occupations,
      averageScore: scores.length ? Math.round(totalScore / scores.length) : 0,
      highestScore: scores.length ? Math.max(...scores) : 0,
      lowestScore: scores.length ? Math.min(...scores) : 0,
      lastCalculatedAt: sortedByDate[0]?.lastCalculatedAt
    };
  });
}

function ResultPanel({ result }: { result: DemandScoreRecalculationResult | null }) {
  if (!result) {
    return null;
  }

  return (
    <section className="rounded-md border bg-card p-5">
      <div className="flex items-center gap-2">
        <BarChart3 className="h-5 w-5 text-primary" aria-hidden="true" />
        <h2 className="text-base font-semibold">Latest recalculation result</h2>
      </div>
      <dl className="mt-4 grid gap-4 text-sm sm:grid-cols-2 lg:grid-cols-4">
        <div>
          <dt className="font-medium">Status</dt>
          <dd className="mt-1 text-muted-foreground">{result.status}</dd>
        </div>
        <div>
          <dt className="font-medium">Score</dt>
          <dd className="mt-1 text-muted-foreground">{result.score}</dd>
        </div>
        <div>
          <dt className="font-medium">Previous score</dt>
          <dd className="mt-1 text-muted-foreground">{result.previousScore ?? "Not provided"}</dd>
        </div>
        <div>
          <dt className="font-medium">Recalculated</dt>
          <dd className="mt-1 text-muted-foreground">{formatDate(result.recalculatedAt)}</dd>
        </div>
        <div>
          <dt className="font-medium">Profile</dt>
          <dd className="mt-1 text-muted-foreground">{result.profileId ?? "Not provided"}</dd>
        </div>
        <div>
          <dt className="font-medium">Profile occupation</dt>
          <dd className="mt-1 text-muted-foreground">
            {result.profileOccupationId ?? "Not provided"}
          </dd>
        </div>
      </dl>
      {result.message ? (
        <p className="mt-4 rounded-md border bg-muted/30 p-3 text-sm text-muted-foreground">
          {result.message}
        </p>
      ) : null}
    </section>
  );
}

function GlobalConfirmDialog({
  isSaving,
  onCancel,
  onConfirm
}: {
  isSaving: boolean;
  onCancel: () => void;
  onConfirm: () => void;
}) {
  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-foreground/30 p-4">
      <div className="w-full max-w-lg rounded-md border bg-card p-6 shadow-lg">
        <div className="flex items-start gap-3">
          <ShieldAlert className="mt-1 h-6 w-6 text-amber-600" aria-hidden="true" />
          <div>
            <h2 className="text-lg font-semibold">Recalculate all demand scores?</h2>
            <p className="mt-1 text-sm text-muted-foreground">
              This can update every worker demand score and may take a while. Confirm only when you
              want to refresh the full scoring model.
            </p>
          </div>
        </div>
        <div className="mt-5 flex flex-col-reverse gap-2 sm:flex-row sm:justify-end">
          <Button disabled={isSaving} onClick={onCancel} type="button" variant="outline">
            Cancel
          </Button>
          <Button disabled={isSaving} onClick={onConfirm} type="button">
            {isSaving ? "Recalculating" : "Confirm recalculation"}
          </Button>
        </div>
      </div>
    </div>
  );
}

function DemandScoreHistory({ profileOccupationId }: { profileOccupationId: number | null }) {
  const { data, isLoading, isFetching, isError, refetch } =
    useGetProfileOccupationDemandScoreHistoryQuery(profileOccupationId ?? 0, {
      skip: !profileOccupationId
    });

  if (!profileOccupationId) {
    return (
      <section className="rounded-md border border-dashed bg-card p-6 text-sm text-muted-foreground">
        Enter a profile occupation ID to load demand score history.
      </section>
    );
  }

  return (
    <section className="rounded-md border bg-card p-5">
      <div className="flex items-center gap-2">
        <Clock3 className="h-5 w-5 text-primary" aria-hidden="true" />
        <h2 className="text-base font-semibold">Score history</h2>
      </div>

      {isLoading || isFetching ? <LoadingState label="Loading demand score history" /> : null}

      {!isLoading && !isFetching && isError ? (
        <div className="mt-4">
          <ErrorState
            description="Unable to load demand score history."
            onRetry={() => void refetch()}
          />
        </div>
      ) : null}

      {!isLoading && !isFetching && !isError && !data?.length ? (
        <p className="mt-4 rounded-md border border-dashed p-4 text-sm text-muted-foreground">
          No demand score history is available for this profile occupation.
        </p>
      ) : null}

      {!isLoading && !isFetching && !isError && data?.length ? (
        <div className="mt-4 overflow-hidden rounded-md border">
          <div className="divide-y md:hidden">
            {data.map((item) => (
              <article className="bg-card p-4" key={item.id}>
                <div className="flex items-start justify-between gap-3">
                  <div>
                    <p className="text-xs text-muted-foreground">Score</p>
                    <p className="text-lg font-semibold">{item.score}</p>
                  </div>
                  <div className="text-right">
                    <p className="text-xs text-muted-foreground">Previous</p>
                    <p className="font-medium">{item.previousScore ?? "Not provided"}</p>
                  </div>
                </div>
                <dl className="mt-4 grid gap-3 text-sm">
                  <div>
                    <dt className="text-muted-foreground">Reason</dt>
                    <dd className="mt-1">{item.reason || "Not provided"}</dd>
                  </div>
                  <div className="flex justify-between gap-4">
                    <dt className="text-muted-foreground">Calculated</dt>
                    <dd className="text-right">{formatDate(item.calculatedAt)}</dd>
                  </div>
                  <div className="flex justify-between gap-4">
                    <dt className="text-muted-foreground">By</dt>
                    <dd>{item.calculatedBy || "System"}</dd>
                  </div>
                </dl>
              </article>
            ))}
          </div>
          <div className="hidden overflow-x-auto md:block">
            <table className="w-full min-w-[720px] text-left text-sm">
              <thead className="border-b bg-muted/40 text-xs uppercase text-muted-foreground">
                <tr>
                  <th className="px-4 py-3 font-medium">Score</th>
                  <th className="px-4 py-3 font-medium">Previous</th>
                  <th className="px-4 py-3 font-medium">Reason</th>
                  <th className="px-4 py-3 font-medium">Calculated</th>
                  <th className="px-4 py-3 font-medium">By</th>
                </tr>
              </thead>
              <tbody>
                {data.map((item) => (
                  <tr className="border-b last:border-b-0" key={item.id}>
                    <td className="px-4 py-3 font-medium">{item.score}</td>
                    <td className="px-4 py-3 text-muted-foreground">
                      {item.previousScore ?? "Not provided"}
                    </td>
                    <td className="px-4 py-3 text-muted-foreground">
                      {item.reason || "Not provided"}
                    </td>
                    <td className="px-4 py-3 text-muted-foreground">
                      {formatDate(item.calculatedAt)}
                    </td>
                    <td className="px-4 py-3 text-muted-foreground">
                      {item.calculatedBy || "System"}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      ) : null}
    </section>
  );
}

function DemandScoreSearchTable({
  profiles,
  isLoading,
  isError,
  page,
  total,
  onHistory,
  onNextPage,
  onPreviousPage,
  onRecalculateOccupation,
  onRecalculateProfile,
  onRetry
}: {
  profiles: GroupedDemandScoreProfile[];
  isLoading: boolean;
  isError: boolean;
  page: number;
  total: number;
  onHistory: (profileOccupationId: number) => void;
  onNextPage: () => void;
  onPreviousPage: () => void;
  onRecalculateOccupation: (profileOccupationId: number) => void;
  onRecalculateProfile: (profileId: number) => void;
  onRetry: () => void;
}) {
  const totalPages = Math.max(1, Math.ceil(total / pageSize));

  if (isLoading) {
    return <LoadingState label="Loading demand scores" />;
  }

  if (isError) {
    return (
      <ErrorState
        title="Unable to load demand scores"
        description="The demand score search endpoint may not be available yet, or the request failed."
        onRetry={onRetry}
      />
    );
  }

  if (!profiles.length) {
    return (
      <div className="rounded-md border border-dashed bg-card p-8 text-center">
        <BarChart3 className="mx-auto h-9 w-9 text-muted-foreground" aria-hidden="true" />
        <h2 className="mt-4 text-base font-semibold">No demand scores found</h2>
        <p className="mx-auto mt-2 max-w-md text-sm text-muted-foreground">
          Search by worker name, email, or occupation once demand scores have been calculated.
        </p>
      </div>
    );
  }

  return (
    <>
      <div className="overflow-hidden rounded-md border bg-card">
        <div className="divide-y lg:hidden">
          {profiles.map((profile) => (
            <article className="bg-card p-4" key={profile.profileId}>
              <div className="flex items-start justify-between gap-3">
                <div className="min-w-0">
                  <p className="font-medium">{profile.workerName}</p>
                  <p className="truncate text-xs text-muted-foreground">
                    {profile.workerEmail || "Email not provided"}
                  </p>
                  <p className="mt-1 text-xs text-muted-foreground">Profile: {profile.profileId}</p>
                </div>
                <span className="inline-flex min-w-14 justify-center rounded-md border bg-primary/10 px-2.5 py-1 font-semibold text-primary">
                  {profile.averageScore}
                </span>
              </div>
              <p className="mt-2 text-xs text-muted-foreground">
                High {profile.highestScore} / Low {profile.lowestScore} / Last{" "}
                {formatDate(profile.lastCalculatedAt)}
              </p>
              <div className="mt-4 space-y-3">
                {profile.occupations.map((occupation) => (
                  <div
                    className="rounded-md border bg-muted/20 p-3"
                    key={occupation.profileOccupationId}
                  >
                    <div className="flex items-center justify-between gap-3">
                      <span className="font-medium">{occupation.occupationName}</span>
                      <span className="rounded-md bg-primary/10 px-2 py-0.5 text-xs font-semibold text-primary">
                        {occupation.currentScore}
                      </span>
                    </div>
                    <p className="mt-1 text-xs text-muted-foreground">
                      ID {occupation.profileOccupationId} / Previous{" "}
                      {occupation.previousScore ?? "N/A"}
                    </p>
                    <div className="mt-3 grid gap-2 sm:grid-cols-2">
                      <Button
                        onClick={() => onHistory(occupation.profileOccupationId)}
                        type="button"
                        variant="outline"
                      >
                        History
                      </Button>
                      <Button
                        onClick={() => onRecalculateOccupation(occupation.profileOccupationId)}
                        type="button"
                        variant="outline"
                      >
                        Recalculate
                      </Button>
                    </div>
                  </div>
                ))}
              </div>
              <Button
                className="mt-4 w-full"
                onClick={() => onRecalculateProfile(profile.profileId)}
                type="button"
              >
                Recalculate profile
              </Button>
            </article>
          ))}
        </div>
        <div className="hidden overflow-x-auto lg:block">
          <table className="w-full min-w-[980px] text-left text-sm">
            <thead className="border-b bg-muted/40 text-xs uppercase text-muted-foreground">
              <tr>
                <th className="px-4 py-3 font-medium">Worker</th>
                <th className="px-4 py-3 font-medium">Profile score</th>
                <th className="px-4 py-3 font-medium">Occupations</th>
                <th className="px-4 py-3 font-medium">Last calculated</th>
                <th className="px-4 py-3 font-medium">Actions</th>
              </tr>
            </thead>
            <tbody>
              {profiles.map((profile) => (
                <tr className="border-b align-top last:border-b-0" key={profile.profileId}>
                  <td className="px-4 py-3">
                    <p className="font-medium">{profile.workerName}</p>
                    <p className="text-xs text-muted-foreground">
                      {profile.workerEmail || "Email not provided"}
                    </p>
                    <p className="mt-1 text-xs text-muted-foreground">
                      Profile: {profile.profileId}
                    </p>
                  </td>
                  <td className="px-4 py-3">
                    <div className="flex flex-col gap-1">
                      <span className="inline-flex w-fit min-w-14 justify-center rounded-md border bg-primary/10 px-2.5 py-1 font-semibold text-primary">
                        {profile.averageScore}
                      </span>
                      <span className="text-xs text-muted-foreground">
                        High {profile.highestScore} · Low {profile.lowestScore}
                      </span>
                    </div>
                  </td>
                  <td className="px-4 py-3">
                    <div className="flex max-w-3xl flex-wrap gap-2">
                      {profile.occupations.map((occupation) => (
                        <div
                          className="rounded-md border bg-muted/20 p-2"
                          key={occupation.profileOccupationId}
                        >
                          <div className="flex items-center gap-2">
                            <span className="text-sm font-medium">{occupation.occupationName}</span>
                            <span className="rounded-md bg-primary/10 px-2 py-0.5 text-xs font-semibold text-primary">
                              {occupation.currentScore}
                            </span>
                          </div>
                          <p className="mt-1 text-xs text-muted-foreground">
                            ID {occupation.profileOccupationId} · Previous{" "}
                            {occupation.previousScore ?? "N/A"}
                          </p>
                          <div className="mt-2 flex flex-wrap gap-1">
                            <Button
                              onClick={() => onHistory(occupation.profileOccupationId)}
                              size="sm"
                              type="button"
                              variant="outline"
                            >
                              History
                            </Button>
                            <Button
                              onClick={() =>
                                onRecalculateOccupation(occupation.profileOccupationId)
                              }
                              size="sm"
                              type="button"
                              variant="outline"
                            >
                              Recalculate
                            </Button>
                          </div>
                        </div>
                      ))}
                    </div>
                  </td>
                  <td className="px-4 py-3 text-muted-foreground">
                    {formatDate(profile.lastCalculatedAt)}
                  </td>
                  <td className="px-4 py-3">
                    <div className="flex flex-wrap gap-2">
                      <Button
                        onClick={() => onRecalculateProfile(profile.profileId)}
                        size="sm"
                        type="button"
                      >
                        Recalculate profile
                      </Button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>

      <div className="flex flex-col gap-3 rounded-md border bg-card p-4 sm:flex-row sm:items-center sm:justify-between">
        <p className="text-sm text-muted-foreground">
          Page {page} of {totalPages} · {total} result{total === 1 ? "" : "s"}
        </p>
        <div className="flex gap-2">
          <Button disabled={page <= 1} onClick={onPreviousPage} type="button" variant="outline">
            Previous
          </Button>
          <Button
            disabled={page >= totalPages}
            onClick={onNextPage}
            type="button"
            variant="outline"
          >
            Next
          </Button>
        </div>
      </div>
    </>
  );
}

function AdminDemandScoresContent() {
  const { showToast } = useToast();
  const [searchDraft, setSearchDraft] = useState("");
  const [searchTerm, setSearchTerm] = useState("");
  const [searchPage, setSearchPage] = useState(1);
  const [profileOccupationInput, setProfileOccupationInput] = useState("");
  const [profileInput, setProfileInput] = useState("");
  const [historyProfileOccupationId, setHistoryProfileOccupationId] = useState<number | null>(null);
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const [lastResult, setLastResult] = useState<DemandScoreRecalculationResult | null>(null);
  const [showGlobalConfirm, setShowGlobalConfirm] = useState(false);
  const [recalculateOccupation, recalculateOccupationState] =
    useRecalculateProfileOccupationDemandScoreMutation();
  const [recalculateProfile, recalculateProfileState] = useRecalculateProfileDemandScoresMutation();
  const [recalculateAll, recalculateAllState] = useRecalculateAllDemandScoresMutation();
  const searchQueryParams = useMemo(
    () => ({
      search: searchTerm || undefined,
      page: searchPage,
      pageSize
    }),
    [searchPage, searchTerm]
  );
  const searchQuery = useSearchDemandScoresQuery(searchQueryParams);
  const groupedProfiles = useMemo(
    () => groupDemandScores(searchQuery.data?.data ?? []),
    [searchQuery.data?.data]
  );

  const recalculateOccupationById = async (profileOccupationId: number) => {
    try {
      setApiErrors([]);
      const result = await recalculateOccupation(profileOccupationId).unwrap();
      setLastResult(result);
      setHistoryProfileOccupationId(profileOccupationId);
      showToast({
        title: "Demand score recalculated",
        description: "The profile occupation score has been refreshed.",
        variant: "success"
      });
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  };

  const recalculateProfileById = async (profileId: number) => {
    try {
      setApiErrors([]);
      const result = await recalculateProfile(profileId).unwrap();
      setLastResult(result);
      showToast({
        title: "Profile demand scores recalculated",
        description: "All demand scores for this worker profile have been refreshed.",
        variant: "success"
      });
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  };

  const handleOccupationSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const profileOccupationId = parsePositiveId(profileOccupationInput);

    if (!profileOccupationId) {
      setApiErrors(["Enter a valid profile occupation ID."]);
      return;
    }

    await recalculateOccupationById(profileOccupationId);
  };

  const handleProfileSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const profileId = parsePositiveId(profileInput);

    if (!profileId) {
      setApiErrors(["Enter a valid worker profile ID."]);
      return;
    }

    await recalculateProfileById(profileId);
  };

  const handleSearchSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setSearchTerm(searchDraft.trim());
    setSearchPage(1);
  };

  const handleGlobalRecalculation = async () => {
    try {
      setApiErrors([]);
      const result = await recalculateAll().unwrap();
      setLastResult(result);
      setShowGlobalConfirm(false);
      showToast({
        title: "Global recalculation started",
        description: "Demand score recalculation has been triggered across profiles.",
        variant: "success"
      });
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  };

  return (
    <DashboardLayout
      title="Demand score operations"
      description="Recalculate worker demand scores and inspect score history."
    >
      <div className="space-y-5">
        <section className="rounded-md border bg-card p-5">
          <div className="flex flex-col gap-4 lg:flex-row lg:items-end lg:justify-between">
            <div>
              <div className="flex items-center gap-2">
                <Search className="h-5 w-5 text-primary" aria-hidden="true" />
                <h2 className="text-base font-semibold">Current demand scores</h2>
              </div>
              <p className="mt-1 text-sm text-muted-foreground">
                Search by worker name, email, occupation, profile ID, or profile occupation ID.
              </p>
            </div>
            <form
              className="flex w-full flex-col gap-2 sm:flex-row lg:w-[520px]"
              onSubmit={handleSearchSubmit}
            >
              <input
                className="h-11 flex-1 rounded-md border border-input bg-background px-3 text-sm outline-none focus-visible:ring-2 focus-visible:ring-ring"
                onChange={(event) => setSearchDraft(event.target.value)}
                placeholder="Search workers or occupations"
                value={searchDraft}
              />
              <Button type="submit">
                <Search className="h-4 w-4" aria-hidden="true" />
                Search
              </Button>
            </form>
          </div>
        </section>

        <DemandScoreSearchTable
          isError={searchQuery.isError}
          isLoading={searchQuery.isLoading || searchQuery.isFetching}
          profiles={groupedProfiles}
          onHistory={(profileOccupationId) => {
            setProfileOccupationInput(String(profileOccupationId));
            setHistoryProfileOccupationId(profileOccupationId);
          }}
          onNextPage={() => setSearchPage((currentPage) => currentPage + 1)}
          onPreviousPage={() => setSearchPage((currentPage) => Math.max(1, currentPage - 1))}
          onRecalculateOccupation={(profileOccupationId) => {
            setProfileOccupationInput(String(profileOccupationId));
            void recalculateOccupationById(profileOccupationId);
          }}
          onRecalculateProfile={(profileId) => {
            setProfileInput(String(profileId));
            void recalculateProfileById(profileId);
          }}
          onRetry={() => void searchQuery.refetch()}
          page={searchPage}
          total={searchQuery.data?.total ?? groupedProfiles.length}
        />

        <section className="grid gap-4 lg:grid-cols-3">
          <form className="rounded-md border bg-card p-5" onSubmit={handleOccupationSubmit}>
            <Activity className="h-6 w-6 text-primary" aria-hidden="true" />
            <h2 className="mt-3 text-base font-semibold">Profile occupation</h2>
            <p className="mt-1 text-sm text-muted-foreground">
              Recalculate one occupation demand score.
            </p>
            <label className="mt-4 block text-sm font-medium" htmlFor="profile-occupation-id">
              Profile occupation ID
            </label>
            <input
              className="mt-2 h-11 w-full rounded-md border border-input bg-background px-3 text-sm outline-none focus-visible:ring-2 focus-visible:ring-ring"
              id="profile-occupation-id"
              min={1}
              onChange={(event) => setProfileOccupationInput(event.target.value)}
              placeholder="123"
              type="number"
              value={profileOccupationInput}
            />
            <div className="mt-4 flex flex-wrap gap-2">
              <Button disabled={recalculateOccupationState.isLoading} type="submit">
                <RefreshCw
                  className={
                    recalculateOccupationState.isLoading ? "h-4 w-4 animate-spin" : "h-4 w-4"
                  }
                  aria-hidden="true"
                />
                {recalculateOccupationState.isLoading ? "Recalculating" : "Recalculate"}
              </Button>
              <Button
                onClick={() => {
                  const id = parsePositiveId(profileOccupationInput);
                  if (!id) {
                    setApiErrors(["Enter a valid profile occupation ID before loading history."]);
                    return;
                  }
                  setApiErrors([]);
                  setHistoryProfileOccupationId(id);
                }}
                type="button"
                variant="outline"
              >
                <Search className="h-4 w-4" aria-hidden="true" />
                History
              </Button>
            </div>
          </form>

          <form className="rounded-md border bg-card p-5" onSubmit={handleProfileSubmit}>
            <BarChart3 className="h-6 w-6 text-primary" aria-hidden="true" />
            <h2 className="mt-3 text-base font-semibold">Full profile</h2>
            <p className="mt-1 text-sm text-muted-foreground">
              Recalculate all occupation scores for one worker profile.
            </p>
            <label className="mt-4 block text-sm font-medium" htmlFor="profile-id">
              Worker profile ID
            </label>
            <input
              className="mt-2 h-11 w-full rounded-md border border-input bg-background px-3 text-sm outline-none focus-visible:ring-2 focus-visible:ring-ring"
              id="profile-id"
              min={1}
              onChange={(event) => setProfileInput(event.target.value)}
              placeholder="42"
              type="number"
              value={profileInput}
            />
            <Button className="mt-4" disabled={recalculateProfileState.isLoading} type="submit">
              <RefreshCw
                className={recalculateProfileState.isLoading ? "h-4 w-4 animate-spin" : "h-4 w-4"}
                aria-hidden="true"
              />
              {recalculateProfileState.isLoading ? "Recalculating" : "Recalculate profile"}
            </Button>
          </form>

          <section className="rounded-md border bg-card p-5">
            <ShieldAlert className="h-6 w-6 text-amber-600" aria-hidden="true" />
            <h2 className="mt-3 text-base font-semibold">Global recalculation</h2>
            <p className="mt-1 text-sm text-muted-foreground">
              Trigger recalculation for every demand score in the platform.
            </p>
            <Button
              className="mt-4"
              onClick={() => setShowGlobalConfirm(true)}
              type="button"
              variant="outline"
            >
              <RefreshCw className="h-4 w-4" aria-hidden="true" />
              Recalculate all
            </Button>
          </section>
        </section>

        {apiErrors.length ? (
          <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4 text-sm text-destructive">
            {apiErrors.map((message) => (
              <p key={message}>{message}</p>
            ))}
          </div>
        ) : null}

        <ResultPanel result={lastResult} />
        <DemandScoreHistory profileOccupationId={historyProfileOccupationId} />

        {showGlobalConfirm ? (
          <GlobalConfirmDialog
            isSaving={recalculateAllState.isLoading}
            onCancel={() => setShowGlobalConfirm(false)}
            onConfirm={() => void handleGlobalRecalculation()}
          />
        ) : null}
      </div>
    </DashboardLayout>
  );
}

export default function AdminDemandScoresPage() {
  return (
    <RequireAuth roles={["admin"]}>
      <AdminDemandScoresContent />
    </RequireAuth>
  );
}

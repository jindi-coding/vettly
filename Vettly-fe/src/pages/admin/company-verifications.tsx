import Link from "next/link";
import { useState } from "react";
import { Building2 } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { EmptyState } from "@/components/states/EmptyState";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import { useGetAdminVerificationQueueQuery } from "@/features/verification/api/verificationApi";
import { VerificationStatusBadge } from "@/features/verification/components/verificationUi";

export default function AdminCompanyVerificationsPage() {
  return (
    <RequireAuth roles={["admin"]}>
      <AdminSubjectVerificationQueue subjectType="Company" />
    </RequireAuth>
  );
}

function AdminSubjectVerificationQueue({ subjectType }: { subjectType: "Company" | "Vehicle" }) {
  const [status, setStatus] = useState("Pending");
  const query = useGetAdminVerificationQueueQuery({
    page: 1,
    pageSize: 30,
    status: status === "All" ? undefined : status,
    subjectType
  });
  const items = query.data?.data ?? [];

  return (
    <DashboardLayout
      title={`${subjectType} verifications`}
      description={`Review ${subjectType.toLowerCase()} verification submissions and manual review status.`}
    >
      <div className="space-y-5">
        <section className="rounded-md border bg-card p-4">
          <label className="text-sm font-medium" htmlFor="status-filter">
            Status
          </label>
          <select
            className="mt-2 h-10 rounded-md border border-input bg-background px-3 text-sm"
            id="status-filter"
            onChange={(event) => setStatus(event.target.value)}
            value={status}
          >
            {["Pending", "InReview", "Approved", "Rejected", "All"].map((option) => (
              <option key={option} value={option}>
                {option}
              </option>
            ))}
          </select>
        </section>

        {query.isLoading || query.isFetching ? (
          <LoadingState label={`Loading ${subjectType.toLowerCase()} verifications`} />
        ) : null}
        {!query.isLoading && query.isError ? (
          <ErrorState
            description={`Unable to load ${subjectType.toLowerCase()} verification queue.`}
            onRetry={() => void query.refetch()}
          />
        ) : null}
        {!query.isLoading && !query.isError && !items.length ? (
          <EmptyState
            title={`No ${subjectType.toLowerCase()} verifications`}
            description="There are no submissions matching this filter."
          />
        ) : null}

        {items.length ? (
          <section className="grid gap-3">
            {items.map((item) => (
              <article
                className="grid gap-3 rounded-md border bg-card p-4 sm:grid-cols-[1fr_auto] sm:items-center"
                key={item.id}
              >
                <div className="min-w-0">
                  <div className="flex items-center gap-2">
                    <Building2 className="h-4 w-4 text-primary" aria-hidden="true" />
                    <h2 className="truncate font-semibold">{item.subjectName}</h2>
                  </div>
                  <p className="mt-1 text-sm text-muted-foreground">
                    {item.nextReviewType ?? "Manual review"} · {item.submittedAt ?? "Not submitted"}
                  </p>
                </div>
                <div className="flex flex-wrap items-center gap-2 sm:justify-end">
                  <VerificationStatusBadge status={item.status} />
                  <Button asChild size="sm" variant="outline">
                    <Link href="/admin/employer-documents">Open employer docs</Link>
                  </Button>
                </div>
              </article>
            ))}
          </section>
        ) : null}
      </div>
    </DashboardLayout>
  );
}

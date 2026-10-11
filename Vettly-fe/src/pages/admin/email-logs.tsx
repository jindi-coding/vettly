import { useMemo, useState } from "react";
import { RefreshCw } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { Button } from "@/components/ui/button";
import { DataTable, type DataTableColumn } from "@/components/tables/DataTable";
import { useGetRecentEmailLogsQuery } from "@/features/admin/api/adminEmailLogApi";
import type { EmailLogEntry } from "@/features/admin/types/admin.types";
import { cn } from "@/lib/utils";

const statusOptions = ["All", "Sent", "Failed"] as const;

function formatDate(value: string) {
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

function StatusBadge({ success }: { success: boolean }) {
  return (
    <span
      className={cn(
        "inline-flex items-center gap-1 rounded-md border px-2.5 py-1 text-xs font-medium",
        success
          ? "border-primary/30 bg-primary/10 text-primary"
          : "border-destructive/30 bg-destructive/10 text-destructive"
      )}
    >
      {success ? "Sent" : "Failed"}
    </span>
  );
}

function AdminEmailLogsContent() {
  const [search, setSearch] = useState("");
  const [status, setStatus] = useState<(typeof statusOptions)[number]>("All");
  const { data, isLoading, isFetching, isError, refetch } = useGetRecentEmailLogsQuery();
  const logs = useMemo(() => data ?? [], [data]);

  const filteredLogs = useMemo(() => {
    const query = search.trim().toLowerCase();

    return logs.filter((log) => {
      if (status === "Sent" && !log.success) return false;
      if (status === "Failed" && log.success) return false;
      if (!query) return true;

      return (
        log.recipientEmail.toLowerCase().includes(query) ||
        log.emailType.toLowerCase().includes(query) ||
        log.subject.toLowerCase().includes(query)
      );
    });
  }, [logs, search, status]);

  const columns: DataTableColumn<EmailLogEntry>[] = [
    {
      id: "sentAt",
      header: "Sent",
      cell: (row) => formatDate(row.sentAt)
    },
    {
      id: "recipient",
      header: "Recipient",
      cell: (row) => row.recipientEmail
    },
    {
      id: "type",
      header: "Type",
      cell: (row) => row.emailType
    },
    {
      id: "subject",
      header: "Subject",
      cell: (row) => row.subject,
      hideOnMobile: true
    },
    {
      id: "status",
      header: "Status",
      cell: (row) => <StatusBadge success={row.success} />
    },
    {
      id: "error",
      header: "Error",
      cell: (row) => row.errorMessage || "—",
      className: "max-w-xs truncate",
      hideOnMobile: true
    }
  ];

  return (
    <DashboardLayout
      title="Email history"
      description="Transactional emails sent by Vettly, including welcome and billing renewal emails."
    >
      <div className="space-y-5">
        <section className="rounded-md border bg-card p-4">
          <div className="flex flex-col gap-3 sm:flex-row sm:items-end sm:justify-between">
            <div className="flex flex-1 flex-col gap-3 sm:flex-row sm:items-end">
              <div className="flex-1">
                <label className="text-sm font-medium" htmlFor="email-log-search">
                  Search
                </label>
                <input
                  className="mt-2 h-11 w-full rounded-md border border-input bg-background px-3 text-sm"
                  id="email-log-search"
                  onChange={(event) => setSearch(event.target.value)}
                  placeholder="Recipient, type, or subject"
                  type="text"
                  value={search}
                />
              </div>
              <div>
                <label className="text-sm font-medium" htmlFor="email-log-status">
                  Status
                </label>
                <select
                  className="mt-2 h-11 rounded-md border border-input bg-background px-3 text-sm"
                  id="email-log-status"
                  onChange={(event) =>
                    setStatus(event.target.value as (typeof statusOptions)[number])
                  }
                  value={status}
                >
                  {statusOptions.map((option) => (
                    <option key={option} value={option}>
                      {option}
                    </option>
                  ))}
                </select>
              </div>
            </div>
            <Button onClick={() => void refetch()} type="button" variant="outline">
              <RefreshCw className="h-4 w-4" aria-hidden="true" />
              Refresh
            </Button>
          </div>
        </section>

        {isError ? (
          <ErrorState description="Unable to load the email log." onRetry={() => void refetch()} />
        ) : (
          <>
            <DataTable
              columns={columns}
              data={filteredLogs}
              emptyDescription="No transactional emails have been sent yet, or none match your filters."
              emptyTitle="No emails found"
              getRowId={(row) => String(row.id)}
              isLoading={isLoading || isFetching}
            />
            {!isLoading && !isFetching && logs.length ? (
              <p className="text-sm text-muted-foreground">
                Showing {filteredLogs.length} of {logs.length} most recent email
                {logs.length === 1 ? "" : "s"}.
              </p>
            ) : null}
          </>
        )}
      </div>
    </DashboardLayout>
  );
}

export default function AdminEmailLogsPage() {
  return (
    <RequireAuth roles={["admin"]}>
      <AdminEmailLogsContent />
    </RequireAuth>
  );
}

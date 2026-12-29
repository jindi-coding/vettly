import { useMemo, useState } from "react";
import { CheckCircle2, Database, Search, XCircle } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import { useGetPlatformUsersQuery } from "@/features/admin/api/adminApi";
import type { PlatformUser } from "@/features/admin/types/admin.types";

function formatDate(value?: string | null) {
  if (!value) return "Never";
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return value;
  return new Intl.DateTimeFormat("en-ZA", {
    day: "2-digit",
    month: "short",
    year: "numeric",
    hour: "2-digit",
    minute: "2-digit"
  }).format(date);
}

const USER_TYPES = ["Worker", "Employer", "Admin"];
const ACCOUNT_STATUSES = ["Active", "Suspended", "Deleted", "Pending"];

function userTypeBadgeClass(userType: string) {
  switch (userType.toLowerCase()) {
    case "worker":
      return "bg-blue-100 text-blue-800";
    case "employer":
      return "bg-purple-100 text-purple-800";
    case "admin":
      return "bg-orange-100 text-orange-800";
    default:
      return "bg-muted text-muted-foreground";
  }
}

function accountStatusBadgeClass(status: string) {
  switch (status.toLowerCase()) {
    case "active":
      return "bg-green-100 text-green-800";
    case "suspended":
      return "bg-amber-100 text-amber-800";
    case "deleted":
      return "bg-red-100 text-red-800";
    default:
      return "bg-muted text-muted-foreground";
  }
}

function Badge({ label, className }: { label: string; className: string }) {
  return (
    <span
      className={`inline-flex items-center rounded px-1.5 py-0.5 text-xs font-medium ${className}`}
    >
      {label}
    </span>
  );
}

function ConfirmedIcon({ confirmed }: { confirmed: boolean }) {
  return confirmed ? (
    <CheckCircle2 className="h-4 w-4 text-green-600" aria-label="Confirmed" />
  ) : (
    <XCircle className="h-4 w-4 text-muted-foreground/50" aria-label="Not confirmed" />
  );
}

function ProfileLinks({ user }: { user: PlatformUser }) {
  const links: string[] = [];
  if (user.workerProfileId) links.push(`W${user.workerProfileId}`);
  if (user.employerProfileId) links.push(`E${user.employerProfileId}`);
  if (user.adminProfileId) links.push(`A${user.adminProfileId}`);
  if (!links.length) return <span className="text-muted-foreground/50">—</span>;
  return <span className="font-mono text-xs">{links.join(" · ")}</span>;
}

function MobileUserCard({ user }: { user: PlatformUser }) {
  return (
    <article className="bg-card p-4">
      <div className="flex items-start justify-between gap-3">
        <div className="min-w-0">
          <p className="truncate font-medium">{user.email}</p>
          <p className="truncate text-xs text-muted-foreground">{user.userName || "—"}</p>
        </div>
        <div className="flex shrink-0 flex-col items-end gap-1">
          <Badge label={user.userType || "Unknown"} className={userTypeBadgeClass(user.userType)} />
          <Badge
            label={user.accountStatus || "Unknown"}
            className={accountStatusBadgeClass(user.accountStatus)}
          />
        </div>
      </div>
      <dl className="mt-3 grid grid-cols-2 gap-x-4 gap-y-2 text-xs">
        <div>
          <dt className="text-muted-foreground">Phone</dt>
          <dd className="mt-0.5">{user.phoneNumber || "—"}</dd>
        </div>
        <div>
          <dt className="text-muted-foreground">Last login</dt>
          <dd className="mt-0.5">{formatDate(user.lastLoginAt)}</dd>
        </div>
        <div>
          <dt className="text-muted-foreground">Email confirmed</dt>
          <dd className="mt-0.5 flex items-center gap-1">
            <ConfirmedIcon confirmed={user.emailConfirmed} />
            {user.emailConfirmed ? "Yes" : "No"}
          </dd>
        </div>
        <div>
          <dt className="text-muted-foreground">Phone confirmed</dt>
          <dd className="mt-0.5 flex items-center gap-1">
            <ConfirmedIcon confirmed={user.phoneNumberConfirmed} />
            {user.phoneNumberConfirmed ? "Yes" : "No"}
          </dd>
        </div>
        {user.suspendedAt ? (
          <div className="col-span-2">
            <dt className="text-muted-foreground">Suspended</dt>
            <dd className="mt-0.5">
              {formatDate(user.suspendedAt)}
              {user.suspendedReason ? ` · ${user.suspendedReason}` : ""}
            </dd>
          </div>
        ) : null}
        <div>
          <dt className="text-muted-foreground">Profiles</dt>
          <dd className="mt-0.5">
            <ProfileLinks user={user} />
          </dd>
        </div>
        {user.accessFailedCount > 0 ? (
          <div>
            <dt className="text-muted-foreground">Failed logins</dt>
            <dd className="mt-0.5 text-amber-700">{user.accessFailedCount}</dd>
          </div>
        ) : null}
      </dl>
    </article>
  );
}

function PlatformUsersTable({
  users,
  isLoading,
  isError,
  onRetry
}: {
  users: PlatformUser[];
  isLoading: boolean;
  isError: boolean;
  onRetry: () => void;
}) {
  if (isLoading) return <LoadingState label="Loading platform users" />;

  if (isError) {
    return (
      <ErrorState
        title="Unable to load platform users"
        description="The request failed. Check your connection or try again."
        onRetry={onRetry}
      />
    );
  }

  if (!users.length) {
    return (
      <div className="rounded-md border border-dashed bg-card p-10 text-center">
        <Database className="mx-auto h-9 w-9 text-muted-foreground" aria-hidden="true" />
        <h2 className="mt-4 text-base font-semibold">No users found</h2>
        <p className="mx-auto mt-2 max-w-sm text-sm text-muted-foreground">
          Try adjusting the search term or clearing the filters.
        </p>
      </div>
    );
  }

  return (
    <div className="overflow-hidden rounded-md border bg-card">
      <div className="divide-y md:hidden">
        {users.map((user) => (
          <MobileUserCard key={user.id} user={user} />
        ))}
      </div>
      <div className="hidden overflow-x-auto md:block">
        <table className="w-full min-w-[1000px] text-left text-sm">
          <thead className="border-b bg-muted/40 text-xs uppercase text-muted-foreground">
            <tr>
              <th className="px-4 py-3 font-medium">User</th>
              <th className="px-4 py-3 font-medium">Phone</th>
              <th className="px-4 py-3 font-medium">Type</th>
              <th className="px-4 py-3 font-medium">Status</th>
              <th className="px-4 py-3 font-medium">Confirmed</th>
              <th className="px-4 py-3 font-medium">Last login</th>
              <th className="px-4 py-3 font-medium">Lockout</th>
              <th className="px-4 py-3 font-medium">Profiles</th>
            </tr>
          </thead>
          <tbody>
            {users.map((user) => (
              <tr className="border-b last:border-b-0 hover:bg-muted/20" key={user.id}>
                <td className="px-4 py-3">
                  <p className="font-medium leading-tight">{user.email}</p>
                  <p className="text-xs text-muted-foreground">{user.userName || "—"}</p>
                </td>
                <td className="px-4 py-3 text-muted-foreground">{user.phoneNumber || "—"}</td>
                <td className="px-4 py-3">
                  <Badge
                    label={user.userType || "Unknown"}
                    className={userTypeBadgeClass(user.userType)}
                  />
                </td>
                <td className="px-4 py-3">
                  <div className="flex flex-col gap-1">
                    <Badge
                      label={user.accountStatus || "Unknown"}
                      className={accountStatusBadgeClass(user.accountStatus)}
                    />
                    {user.suspendedAt ? (
                      <span
                        className="text-xs text-muted-foreground"
                        title={user.suspendedReason || undefined}
                      >
                        {formatDate(user.suspendedAt)}
                      </span>
                    ) : null}
                  </div>
                </td>
                <td className="px-4 py-3">
                  <div className="flex items-center gap-3">
                    <span className="flex items-center gap-1 text-xs">
                      <ConfirmedIcon confirmed={user.emailConfirmed} />
                      Email
                    </span>
                    <span className="flex items-center gap-1 text-xs">
                      <ConfirmedIcon confirmed={user.phoneNumberConfirmed} />
                      Phone
                    </span>
                  </div>
                </td>
                <td className="px-4 py-3 text-muted-foreground">{formatDate(user.lastLoginAt)}</td>
                <td className="px-4 py-3">
                  {user.lockoutEnd ? (
                    <div>
                      <span className="text-xs font-medium text-red-700">Locked</span>
                      <p className="text-xs text-muted-foreground">
                        until {formatDate(user.lockoutEnd)}
                      </p>
                    </div>
                  ) : user.accessFailedCount > 0 ? (
                    <span className="text-xs text-amber-700">{user.accessFailedCount} failed</span>
                  ) : (
                    <span className="text-muted-foreground/50">—</span>
                  )}
                </td>
                <td className="px-4 py-3">
                  <ProfileLinks user={user} />
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}

function AdminPlatformUsersContent() {
  const [search, setSearch] = useState("");
  const [userType, setUserType] = useState("");
  const [accountStatus, setAccountStatus] = useState("");

  const { data, isLoading, isFetching, isError, refetch } = useGetPlatformUsersQuery();

  const filteredUsers = useMemo(() => {
    const allUsers = data?.users ?? [];
    const term = search.trim().toLowerCase();

    return allUsers.filter((user) => {
      if (
        term &&
        !user.email.toLowerCase().includes(term) &&
        !user.userName.toLowerCase().includes(term)
      ) {
        return false;
      }
      if (userType && user.userType.toLowerCase() !== userType.toLowerCase()) {
        return false;
      }
      if (accountStatus && user.accountStatus.toLowerCase() !== accountStatus.toLowerCase()) {
        return false;
      }
      return true;
    });
  }, [data?.users, search, userType, accountStatus]);

  const hasFilters = !!search.trim() || !!userType || !!accountStatus;
  const totalCount = data?.count ?? 0;

  const handleClearFilters = () => {
    setSearch("");
    setUserType("");
    setAccountStatus("");
  };

  return (
    <DashboardLayout
      title="All platform users"
      description="Browse and search every registered user account across the platform."
    >
      <div className="space-y-5">
        <section className="rounded-md border bg-card p-5">
          <div className="flex flex-col gap-4 lg:flex-row lg:items-end">
            <div className="flex-1">
              <div className="flex items-center gap-2">
                <Search className="h-5 w-5 text-primary" aria-hidden="true" />
                <h2 className="text-base font-semibold">Search & filter</h2>
              </div>
              <p className="mt-1 text-sm text-muted-foreground">
                Filter by email, username, user type, or account status.
              </p>
            </div>
            <div className="flex w-full flex-wrap gap-2 lg:w-auto">
              <input
                className="h-10 min-w-[220px] flex-1 rounded-md border border-input bg-background px-3 text-sm outline-none focus-visible:ring-2 focus-visible:ring-ring"
                onChange={(e) => setSearch(e.target.value)}
                placeholder="Search email or username"
                value={search}
              />
              <select
                className="h-10 rounded-md border border-input bg-background px-3 text-sm outline-none focus-visible:ring-2 focus-visible:ring-ring"
                onChange={(e) => setUserType(e.target.value)}
                value={userType}
              >
                <option value="">All types</option>
                {USER_TYPES.map((t) => (
                  <option key={t} value={t}>
                    {t}
                  </option>
                ))}
              </select>
              <select
                className="h-10 rounded-md border border-input bg-background px-3 text-sm outline-none focus-visible:ring-2 focus-visible:ring-ring"
                onChange={(e) => setAccountStatus(e.target.value)}
                value={accountStatus}
              >
                <option value="">All statuses</option>
                {ACCOUNT_STATUSES.map((s) => (
                  <option key={s} value={s}>
                    {s}
                  </option>
                ))}
              </select>
              {hasFilters ? (
                <Button onClick={handleClearFilters} type="button" variant="outline">
                  Clear
                </Button>
              ) : null}
            </div>
          </div>
        </section>

        {!isLoading && !isFetching && !isError && data ? (
          <p className="text-sm text-muted-foreground">
            {hasFilters
              ? `${filteredUsers.length} of ${totalCount} user${totalCount === 1 ? "" : "s"}`
              : `${totalCount} user${totalCount === 1 ? "" : "s"}`}
          </p>
        ) : null}

        <PlatformUsersTable
          isError={isError}
          isLoading={isLoading || isFetching}
          onRetry={() => void refetch()}
          users={filteredUsers}
        />
      </div>
    </DashboardLayout>
  );
}

export default function AdminPlatformUsersPage() {
  return (
    <RequireAuth roles={["admin"]}>
      <AdminPlatformUsersContent />
    </RequireAuth>
  );
}

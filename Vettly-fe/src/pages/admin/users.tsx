import type { FormEvent } from "react";
import { useMemo, useState } from "react";
import { ShieldCheck, UserPlus, XCircle } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  useCreateAdminUserMutation,
  useGetAdminUsersQuery,
  useRevokeAdminUserMutation,
  useUpdateAdminUserMutation
} from "@/features/admin/api/adminApi";
import type { AdminAccessRecord, AdminAccessRole } from "@/features/admin/types/admin.types";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { cn } from "@/lib/utils";

const pageSize = 10;
const adminRoles: AdminAccessRole[] = [
  "SuperAdmin",
  "VerificationAdmin",
  "PaymentAdmin",
  "SupportAdmin"
];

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

function getStatusClassName(status: string) {
  const normalizedStatus = status.toLowerCase();

  if (normalizedStatus === "active") {
    return "border-primary/30 bg-primary/10 text-primary";
  }

  if (normalizedStatus === "revoked") {
    return "border-destructive/30 bg-destructive/10 text-destructive";
  }

  return "border-amber-300 bg-amber-50 text-amber-800";
}

function StatusBadge({ status }: { status: string }) {
  return (
    <span
      className={cn(
        "inline-flex rounded-md border px-2.5 py-1 text-xs font-medium",
        getStatusClassName(status)
      )}
    >
      {status}
    </span>
  );
}

function RevokeDialog({
  admin,
  error,
  isSaving,
  reason,
  onCancel,
  onConfirm,
  onReasonChange
}: {
  admin: AdminAccessRecord;
  error: string;
  isSaving: boolean;
  reason: string;
  onCancel: () => void;
  onConfirm: () => void;
  onReasonChange: (value: string) => void;
}) {
  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-foreground/30 p-4">
      <div className="w-full max-w-lg rounded-md border bg-card p-6 shadow-lg">
        <div className="flex items-start gap-3">
          <XCircle className="mt-1 h-6 w-6 text-destructive" aria-hidden="true" />
          <div>
            <h2 className="text-lg font-semibold">Revoke admin access</h2>
            <p className="mt-1 text-sm text-muted-foreground">
              This will revoke access for {admin.email}. A reason is required for audit history.
            </p>
          </div>
        </div>

        <label className="mt-5 block text-sm font-medium" htmlFor="revoke-reason">
          Reason
        </label>
        <textarea
          className="mt-2 min-h-28 w-full rounded-md border border-input bg-background px-3 py-2 text-sm outline-none focus-visible:ring-2 focus-visible:ring-ring"
          id="revoke-reason"
          onChange={(event) => onReasonChange(event.target.value)}
          placeholder="No longer part of verification team."
          value={reason}
        />
        {error ? <p className="mt-2 text-sm text-destructive">{error}</p> : null}

        <div className="mt-5 flex flex-col-reverse gap-2 sm:flex-row sm:justify-end">
          <Button disabled={isSaving} onClick={onCancel} type="button" variant="outline">
            Cancel
          </Button>
          <Button disabled={isSaving} onClick={onConfirm} type="button" variant="destructive">
            {isSaving ? "Revoking" : "Revoke access"}
          </Button>
        </div>
      </div>
    </div>
  );
}

function AdminUsersContent() {
  const { showToast } = useToast();
  const [page, setPage] = useState(1);
  const [createEmail, setCreateEmail] = useState("");
  const [createRole, setCreateRole] = useState<AdminAccessRole>("VerificationAdmin");
  const [editingRoles, setEditingRoles] = useState<Record<number, AdminAccessRole>>({});
  const [revokeTarget, setRevokeTarget] = useState<AdminAccessRecord | null>(null);
  const [revokeReason, setRevokeReason] = useState("");
  const [revokeError, setRevokeError] = useState("");
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const [savingRoleId, setSavingRoleId] = useState<number | null>(null);
  const queryParams = useMemo(() => ({ page, pageSize }), [page]);
  const { data, isLoading, isFetching, isError, refetch } = useGetAdminUsersQuery(queryParams);
  const [createAdminUser, createState] = useCreateAdminUserMutation();
  const [updateAdminUser] = useUpdateAdminUserMutation();
  const [revokeAdminUser, revokeState] = useRevokeAdminUserMutation();
  const admins = data?.data ?? [];
  const total = data?.total ?? 0;
  const totalPages = Math.max(1, Math.ceil(total / pageSize));

  const handleCreate = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const email = createEmail.trim();

    if (!email) {
      setApiErrors(["Email is required."]);
      return;
    }

    try {
      setApiErrors([]);
      await createAdminUser({ email, role: createRole }).unwrap();
      setCreateEmail("");
      setCreateRole("VerificationAdmin");
      showToast({
        title: "Admin added",
        description: "The Google account is now allowed to access the admin area.",
        variant: "success"
      });
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  };

  const handleRoleChange = (adminAccessId: number, role: AdminAccessRole) => {
    setEditingRoles((currentRoles) => ({
      ...currentRoles,
      [adminAccessId]: role
    }));
  };

  const handleSaveRole = async (admin: AdminAccessRecord) => {
    const role = editingRoles[admin.id] ?? admin.role;

    try {
      setApiErrors([]);
      setSavingRoleId(admin.id);
      await updateAdminUser({ adminAccessId: admin.id, role: role as AdminAccessRole }).unwrap();
      setEditingRoles((currentRoles) => {
        const nextRoles = { ...currentRoles };
        delete nextRoles[admin.id];
        return nextRoles;
      });
      showToast({
        title: "Role updated",
        description: `${admin.email} is now ${role}.`,
        variant: "success"
      });
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    } finally {
      setSavingRoleId(null);
    }
  };

  const handleConfirmRevoke = async () => {
    if (!revokeTarget) {
      return;
    }

    const reason = revokeReason.trim();

    if (reason.length < 3) {
      setRevokeError("Add a reason before revoking access.");
      return;
    }

    try {
      setApiErrors([]);
      setRevokeError("");
      await revokeAdminUser({ adminAccessId: revokeTarget.id, reason }).unwrap();
      showToast({
        title: "Admin access revoked",
        description: `${revokeTarget.email} can no longer access admin operations.`,
        variant: "success"
      });
      setRevokeTarget(null);
      setRevokeReason("");
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  };

  return (
    <DashboardLayout
      title="Admin users"
      description="Manage Google accounts approved for database-controlled admin access."
    >
      <div className="space-y-5">
        <form className="rounded-md border bg-card p-5" onSubmit={handleCreate}>
          <div className="flex items-center gap-2">
            <UserPlus className="h-5 w-5 text-primary" aria-hidden="true" />
            <h2 className="text-base font-semibold">Add admin</h2>
          </div>
          <div className="mt-4 grid gap-4 md:grid-cols-[1fr_240px_auto] md:items-end">
            <div>
              <label className="text-sm font-medium" htmlFor="admin-email">
                Email
              </label>
              <input
                className="mt-2 h-11 w-full rounded-md border border-input bg-background px-3 text-sm outline-none focus-visible:ring-2 focus-visible:ring-ring"
                id="admin-email"
                onChange={(event) => setCreateEmail(event.target.value)}
                placeholder="admin@example.com"
                type="email"
                value={createEmail}
              />
            </div>
            <div>
              <label className="text-sm font-medium" htmlFor="admin-role">
                Role
              </label>
              <select
                className="mt-2 h-11 w-full rounded-md border border-input bg-background px-3 text-sm"
                id="admin-role"
                onChange={(event) => setCreateRole(event.target.value as AdminAccessRole)}
                value={createRole}
              >
                {adminRoles.map((role) => (
                  <option key={role} value={role}>
                    {role}
                  </option>
                ))}
              </select>
            </div>
            <Button disabled={createState.isLoading} type="submit">
              {createState.isLoading ? "Adding" : "Add admin"}
            </Button>
          </div>
        </form>

        {apiErrors.length ? (
          <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4 text-sm text-destructive">
            {apiErrors.map((message) => (
              <p key={message}>{message}</p>
            ))}
          </div>
        ) : null}

        {isLoading || isFetching ? <LoadingState label="Loading admin users" /> : null}

        {!isLoading && !isFetching && isError ? (
          <ErrorState
            description="Unable to load admin access records."
            onRetry={() => void refetch()}
          />
        ) : null}

        {!isLoading && !isFetching && !isError && !admins.length ? (
          <div className="rounded-md border border-dashed bg-card p-10 text-center">
            <ShieldCheck className="mx-auto h-9 w-9 text-muted-foreground" aria-hidden="true" />
            <h2 className="mt-4 text-base font-semibold">No admin users yet</h2>
            <p className="mx-auto mt-2 max-w-md text-sm text-muted-foreground">
              Add a Google account to grant admin access through the existing Google login flow.
            </p>
          </div>
        ) : null}

        {!isLoading && !isFetching && !isError && admins.length ? (
          <>
            <div className="overflow-hidden rounded-md border bg-card">
              <div className="divide-y md:hidden">
                {admins.map((admin) => {
                  const isRevoked =
                    admin.status.toLowerCase() === "revoked" || Boolean(admin.revokedAt);
                  const selectedRole = (editingRoles[admin.id] ?? admin.role) as AdminAccessRole;
                  const roleChanged = selectedRole !== admin.role;

                  return (
                    <article className="p-4" key={admin.id}>
                      <div className="flex items-start justify-between gap-3">
                        <div className="min-w-0">
                          <p className="truncate font-medium">{admin.email}</p>
                          <p className="mt-1 text-xs text-muted-foreground">
                            Invited {formatDate(admin.invitedAt)}
                          </p>
                        </div>
                        <StatusBadge status={admin.status} />
                      </div>
                      <div className="mt-4 space-y-2">
                        <label
                          className="text-sm font-medium"
                          htmlFor={`admin-role-mobile-${admin.id}`}
                        >
                          Role
                        </label>
                        <select
                          className="h-11 w-full rounded-md border border-input bg-background px-3 text-sm disabled:opacity-60"
                          disabled={isRevoked}
                          id={`admin-role-mobile-${admin.id}`}
                          onChange={(event) =>
                            handleRoleChange(admin.id, event.target.value as AdminAccessRole)
                          }
                          value={selectedRole}
                        >
                          {adminRoles.map((role) => (
                            <option key={role} value={role}>
                              {role}
                            </option>
                          ))}
                        </select>
                      </div>
                      <dl className="mt-4 grid gap-3 text-sm">
                        <div className="flex justify-between gap-4">
                          <dt className="text-muted-foreground">Activated</dt>
                          <dd className="text-right">{formatDate(admin.activatedAt)}</dd>
                        </div>
                        <div className="flex justify-between gap-4">
                          <dt className="text-muted-foreground">Revoked</dt>
                          <dd className="text-right">{formatDate(admin.revokedAt)}</dd>
                        </div>
                        <div>
                          <dt className="text-muted-foreground">Reason</dt>
                          <dd className="mt-1">{admin.revocationReason || "None"}</dd>
                        </div>
                      </dl>
                      <div className="mt-4 grid gap-2 sm:grid-cols-2">
                        <Button
                          disabled={!roleChanged || isRevoked || savingRoleId === admin.id}
                          onClick={() => void handleSaveRole(admin)}
                          type="button"
                          variant="outline"
                        >
                          {savingRoleId === admin.id ? "Saving" : "Save role"}
                        </Button>
                        {!isRevoked ? (
                          <Button
                            onClick={() => {
                              setRevokeTarget(admin);
                              setRevokeReason("");
                              setRevokeError("");
                            }}
                            type="button"
                            variant="destructive"
                          >
                            Revoke
                          </Button>
                        ) : null}
                      </div>
                    </article>
                  );
                })}
              </div>
              <div className="hidden overflow-x-auto md:block">
                <table className="w-full min-w-[1050px] text-left text-sm">
                  <thead className="border-b bg-muted/40 text-xs uppercase text-muted-foreground">
                    <tr>
                      <th className="px-4 py-3 font-medium">Email</th>
                      <th className="px-4 py-3 font-medium">Role</th>
                      <th className="px-4 py-3 font-medium">Status</th>
                      <th className="px-4 py-3 font-medium">Invited</th>
                      <th className="px-4 py-3 font-medium">Activated</th>
                      <th className="px-4 py-3 font-medium">Revoked</th>
                      <th className="px-4 py-3 font-medium">Reason</th>
                      <th className="px-4 py-3 font-medium">Actions</th>
                    </tr>
                  </thead>
                  <tbody>
                    {admins.map((admin) => {
                      const isRevoked =
                        admin.status.toLowerCase() === "revoked" || Boolean(admin.revokedAt);
                      const selectedRole = (editingRoles[admin.id] ??
                        admin.role) as AdminAccessRole;
                      const roleChanged = selectedRole !== admin.role;

                      return (
                        <tr className="border-b last:border-b-0" key={admin.id}>
                          <td className="px-4 py-3 font-medium">{admin.email}</td>
                          <td className="px-4 py-3">
                            <select
                              className="h-11 rounded-md border border-input bg-background px-2 text-sm disabled:opacity-60"
                              disabled={isRevoked}
                              onChange={(event) =>
                                handleRoleChange(admin.id, event.target.value as AdminAccessRole)
                              }
                              value={selectedRole}
                            >
                              {adminRoles.map((role) => (
                                <option key={role} value={role}>
                                  {role}
                                </option>
                              ))}
                            </select>
                          </td>
                          <td className="px-4 py-3">
                            <StatusBadge status={admin.status} />
                          </td>
                          <td className="px-4 py-3 text-muted-foreground">
                            {formatDate(admin.invitedAt)}
                          </td>
                          <td className="px-4 py-3 text-muted-foreground">
                            {formatDate(admin.activatedAt)}
                          </td>
                          <td className="px-4 py-3 text-muted-foreground">
                            {formatDate(admin.revokedAt)}
                          </td>
                          <td className="max-w-48 truncate px-4 py-3 text-muted-foreground">
                            {admin.revocationReason || "None"}
                          </td>
                          <td className="px-4 py-3">
                            <div className="flex flex-wrap gap-2">
                              <Button
                                disabled={!roleChanged || isRevoked || savingRoleId === admin.id}
                                onClick={() => void handleSaveRole(admin)}
                                size="sm"
                                type="button"
                                variant="outline"
                              >
                                {savingRoleId === admin.id ? "Saving" : "Save role"}
                              </Button>
                              {!isRevoked ? (
                                <Button
                                  onClick={() => {
                                    setRevokeTarget(admin);
                                    setRevokeReason("");
                                    setRevokeError("");
                                  }}
                                  size="sm"
                                  type="button"
                                  variant="destructive"
                                >
                                  Revoke
                                </Button>
                              ) : null}
                            </div>
                          </td>
                        </tr>
                      );
                    })}
                  </tbody>
                </table>
              </div>
            </div>

            <div className="flex flex-col gap-3 rounded-md border bg-card p-4 sm:flex-row sm:items-center sm:justify-between">
              <p className="text-sm text-muted-foreground">
                Page {page} of {totalPages} · {total} admin{total === 1 ? "" : "s"}
              </p>
              <div className="flex gap-2">
                <Button
                  disabled={page <= 1}
                  onClick={() => setPage((currentPage) => Math.max(1, currentPage - 1))}
                  type="button"
                  variant="outline"
                >
                  Previous
                </Button>
                <Button
                  disabled={page >= totalPages}
                  onClick={() => setPage((currentPage) => Math.min(totalPages, currentPage + 1))}
                  type="button"
                  variant="outline"
                >
                  Next
                </Button>
              </div>
            </div>
          </>
        ) : null}

        {revokeTarget ? (
          <RevokeDialog
            admin={revokeTarget}
            error={revokeError}
            isSaving={revokeState.isLoading}
            onCancel={() => {
              setRevokeTarget(null);
              setRevokeReason("");
              setRevokeError("");
            }}
            onConfirm={() => void handleConfirmRevoke()}
            onReasonChange={(value) => {
              setRevokeReason(value);
              setRevokeError("");
            }}
            reason={revokeReason}
          />
        ) : null}
      </div>
    </DashboardLayout>
  );
}

export default function AdminUsersPage() {
  return (
    <RequireAuth roles={["admin"]}>
      <AdminUsersContent />
    </RequireAuth>
  );
}

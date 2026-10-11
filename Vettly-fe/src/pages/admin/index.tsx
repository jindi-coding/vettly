import Link from "next/link";
import {
  BarChart3,
  CreditCard,
  Database,
  FileCheck2,
  Mail,
  UserCheck,
  UsersRound
} from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { Button } from "@/components/ui/button";

export default function AdminPage() {
  return (
    <RequireAuth roles={["admin"]}>
      <DashboardLayout
        title="Admin console"
        description="Platform verification, payment, and risk operations."
      >
        <div className="grid gap-4 md:grid-cols-2 xl:grid-cols-4">
          <section className="rounded-md border bg-card p-6">
            <FileCheck2 className="h-7 w-7 text-primary" aria-hidden="true" />
            <h2 className="mt-4 text-lg font-semibold">Verification queue</h2>
            <p className="mt-2 text-sm text-muted-foreground">
              Review worker documents and full verification submissions.
            </p>
            <Button asChild className="mt-5">
              <Link href="/admin/verification">Open verification</Link>
            </Button>
          </section>
          <section className="rounded-md border bg-card p-6">
            <CreditCard className="h-7 w-7 text-primary" aria-hidden="true" />
            <h2 className="mt-4 text-lg font-semibold">Payment operations</h2>
            <p className="mt-2 text-sm text-muted-foreground">
              Monitor failed or pending payments and trigger retry actions.
            </p>
            <Button asChild className="mt-5" variant="outline">
              <Link href="/admin/payments">Open payments</Link>
            </Button>
          </section>
          <section className="rounded-md border bg-card p-6">
            <UsersRound className="h-7 w-7 text-primary" aria-hidden="true" />
            <h2 className="mt-4 text-lg font-semibold">Admin users</h2>
            <p className="mt-2 text-sm text-muted-foreground">
              Manage Google accounts approved for admin access.
            </p>
            <Button asChild className="mt-5" variant="outline">
              <Link href="/admin/users">Manage admins</Link>
            </Button>
          </section>
          <section className="rounded-md border bg-card p-6">
            <BarChart3 className="h-7 w-7 text-primary" aria-hidden="true" />
            <h2 className="mt-4 text-lg font-semibold">Demand scores</h2>
            <p className="mt-2 text-sm text-muted-foreground">
              Recalculate worker demand scores and inspect score history.
            </p>
            <Button asChild className="mt-5" variant="outline">
              <Link href="/admin/demand-scores">Open demand scores</Link>
            </Button>
          </section>
          <section className="rounded-md border bg-card p-6">
            <UserCheck className="h-7 w-7 text-primary" aria-hidden="true" />
            <h2 className="mt-4 text-lg font-semibold">Profile approvals</h2>
            <p className="mt-2 text-sm text-muted-foreground">
              Approve workers whose certifications are all verified and unlock their marketplace
              profiles.
            </p>
            <Button asChild className="mt-5" variant="outline">
              <Link href="/admin/worker-approvals">Open approvals</Link>
            </Button>
          </section>
          <section className="rounded-md border bg-card p-6">
            <Database className="h-7 w-7 text-primary" aria-hidden="true" />
            <h2 className="mt-4 text-lg font-semibold">All platform users</h2>
            <p className="mt-2 text-sm text-muted-foreground">
              Browse and search every registered user account across the platform.
            </p>
            <Button asChild className="mt-5" variant="outline">
              <Link href="/admin/platform-users">View all users</Link>
            </Button>
          </section>
          <section className="rounded-md border bg-card p-6">
            <Mail className="h-7 w-7 text-primary" aria-hidden="true" />
            <h2 className="mt-4 text-lg font-semibold">Email history</h2>
            <p className="mt-2 text-sm text-muted-foreground">
              Review transactional emails sent to workers and employers, including delivery
              failures.
            </p>
            <Button asChild className="mt-5" variant="outline">
              <Link href="/admin/email-logs">View email history</Link>
            </Button>
          </section>
        </div>
      </DashboardLayout>
    </RequireAuth>
  );
}

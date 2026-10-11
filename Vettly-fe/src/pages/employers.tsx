import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";

export default function EmployersPage() {
  return (
    <RequireAuth roles={["employer", "admin"]}>
      <DashboardLayout
        title="Employers"
        description="Employer verification and hiring trust profiles."
      >
        <div className="rounded-md border bg-card p-6 text-sm text-muted-foreground">
          Add an employers feature module using the Workers module as the reference implementation.
        </div>
      </DashboardLayout>
    </RequireAuth>
  );
}

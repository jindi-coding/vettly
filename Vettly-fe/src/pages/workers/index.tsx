import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { WorkersPageContent } from "@/features/workers/components/WorkersPageContent";

export default function WorkersPage() {
  return (
    <RequireAuth roles={["employer"]}>
      <DashboardLayout title="Workers" description="Search verified workforce trust profiles.">
        <WorkersPageContent />
      </DashboardLayout>
    </RequireAuth>
  );
}

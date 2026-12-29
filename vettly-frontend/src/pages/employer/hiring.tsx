import { useRouter } from "next/router";
import { useEffect } from "react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { LoadingState } from "@/components/states/LoadingState";

function EmployerHiringRedirect() {
  const router = useRouter();

  useEffect(() => {
    void router.replace("/employer/hire-requests");
  }, [router]);

  return (
    <DashboardLayout title="Hiring requests" description="Opening your hiring dashboard.">
      <LoadingState label="Opening hire requests" />
    </DashboardLayout>
  );
}

export default function EmployerHiringPage() {
  return (
    <RequireAuth roles={["employer"]}>
      <EmployerHiringRedirect />
    </RequireAuth>
  );
}

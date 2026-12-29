import { useEffect } from "react";
import { useRouter } from "next/router";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { LoadingState } from "@/components/states/LoadingState";

function EmployerSubscriptionRedirect() {
  const router = useRouter();

  useEffect(() => {
    void router.replace("/employer/billing");
  }, [router]);

  return (
    <DashboardLayout title="Employer subscription" description="Redirecting to employer billing.">
      <LoadingState label="Opening billing" />
    </DashboardLayout>
  );
}

export default function EmployerSubscriptionPage() {
  return (
    <RequireAuth roles={["employer"]}>
      <EmployerSubscriptionRedirect />
    </RequireAuth>
  );
}

import { useEffect } from "react";
import { useRouter } from "next/router";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { LoadingState } from "@/components/states/LoadingState";

function EmployerCompanyRedirect() {
  const router = useRouter();

  useEffect(() => {
    void router.replace("/employer/profile");
  }, [router]);

  return (
    <DashboardLayout title="Employer profile" description="Redirecting to your employer profile.">
      <LoadingState label="Redirecting" />
    </DashboardLayout>
  );
}

export default function EmployerCompanyPage() {
  return (
    <RequireAuth roles={["employer"]}>
      <EmployerCompanyRedirect />
    </RequireAuth>
  );
}

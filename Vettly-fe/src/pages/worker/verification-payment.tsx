import { useEffect } from "react";
import { useRouter } from "next/router";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { LoadingState } from "@/components/states/LoadingState";

export default function WorkerVerificationPaymentPage() {
  return (
    <RequireAuth roles={["worker"]}>
      <WorkerVerificationPaymentContent />
    </RequireAuth>
  );
}

function WorkerVerificationPaymentContent() {
  const router = useRouter();

  useEffect(() => {
    void router.replace("/worker/payment");
  }, [router]);

  return <LoadingState label="Opening payment" />;
}

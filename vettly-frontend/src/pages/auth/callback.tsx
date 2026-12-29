import Link from "next/link";
import { useRouter } from "next/router";
import { useEffect } from "react";

import { Button } from "@/components/ui/button";
import { AuthShell } from "@/features/auth/components/AuthShell";
import { LoadingState } from "@/components/states/LoadingState";

export default function AuthCallbackPage() {
  const router = useRouter();
  const status = router.query.status;
  const redirect = typeof router.query.redirect === "string" ? router.query.redirect : "/";
  const mode = router.query.mode === "register" ? "register" : "login";
  const errorMessage =
    typeof router.query.message === "string"
      ? router.query.message
      : "Vettly could not complete the Google authentication flow.";

  useEffect(() => {
    if (status === "success") {
      const timeout = window.setTimeout(() => {
        void router.replace(redirect);
      }, 700);

      return () => window.clearTimeout(timeout);
    }

    return undefined;
  }, [redirect, router, status]);

  if (status === "error") {
    return (
      <AuthShell title="Google sign-in failed" description={errorMessage}>
        <div className="space-y-3">
          <Button asChild className="w-full">
            <Link href={`/auth/choose-account-type?mode=${mode}`}>Try again</Link>
          </Button>
          <Button asChild className="w-full" variant="outline">
            <Link href="/auth/login">Back to sign in</Link>
          </Button>
        </div>
      </AuthShell>
    );
  }

  return (
    <AuthShell
      title="Signing you in"
      description="Google verified your account. Vettly is preparing your workspace."
    >
      <LoadingState label={status === "success" ? "Redirecting" : "Completing Google sign-in"} />
    </AuthShell>
  );
}

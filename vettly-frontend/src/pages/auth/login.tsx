import Link from "next/link";

import { AuthShell } from "@/features/auth/components/AuthShell";
import { GoogleAuthLink } from "@/features/auth/components/GoogleAuthLink";
import { LoginForm } from "@/features/auth/components/LoginForm";
import { PublicAuthRoute } from "@/features/auth/components/PublicAuthRoute";
import { Button } from "@/components/ui/button";

export default function LoginPage() {
  return (
    <PublicAuthRoute>
      <AuthShell
        title="Sign in to Vettly"
        description="Access verified worker profiles, hiring workflows, and trust checks in one secure workspace."
      >
        <div className="space-y-5">
          <LoginForm />
          <div className="flex items-center gap-3 text-xs uppercase tracking-wide text-slate-400">
            <span className="h-px flex-1 bg-slate-200" />
            or
            <span className="h-px flex-1 bg-slate-200" />
          </div>
          <GoogleAuthLink href="/auth/choose-account-type?mode=login" />
          <Button
            asChild
            className="h-11 w-full border-slate-200 hover:border-[#0f9f8f]/50 hover:bg-[#effaf8] hover:text-slate-950"
            variant="outline"
          >
            <Link href="/auth/register">Create a new account</Link>
          </Button>
        </div>
      </AuthShell>
    </PublicAuthRoute>
  );
}

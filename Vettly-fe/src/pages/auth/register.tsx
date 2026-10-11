import Link from "next/link";
import { useMemo, useState } from "react";

import { Button } from "@/components/ui/button";
import { AccountTypeSelector } from "@/features/auth/components/AccountTypeSelector";
import { AuthShell } from "@/features/auth/components/AuthShell";
import { GoogleAuthLink } from "@/features/auth/components/GoogleAuthLink";
import { PublicAuthRoute } from "@/features/auth/components/PublicAuthRoute";
import { RegisterPasswordForm } from "@/features/auth/components/RegisterPasswordForm";
import type { SelectableAuthRole } from "@/features/auth/types/auth.types";

export default function RegisterPage() {
  const [selectedRole, setSelectedRole] = useState<SelectableAuthRole | null>(null);
  const allowedRoles = useMemo<SelectableAuthRole[]>(() => ["worker", "employer"], []);
  const activeRole = selectedRole === "employer" ? "employer" : "worker";

  return (
    <PublicAuthRoute>
      <AuthShell
        title="Create your Vettly account"
        description="Start a trusted profile as a worker or set up your employer workspace for verified hiring."
      >
        <div className="space-y-5">
          <AccountTypeSelector
            selectedRole={activeRole}
            onChange={setSelectedRole}
            roles={allowedRoles}
          />
          <RegisterPasswordForm selectedRole={activeRole} />
          <div className="flex items-center gap-3 text-xs uppercase tracking-wide text-slate-400">
            <span className="h-px flex-1 bg-slate-200" />
            or
            <span className="h-px flex-1 bg-slate-200" />
          </div>
          <GoogleAuthLink href={`/auth/choose-account-type?mode=register&role=${activeRole}`} />
          <Button
            asChild
            className="h-11 w-full border-slate-200 hover:border-[#0f9f8f]/50 hover:bg-[#effaf8] hover:text-slate-950"
            variant="outline"
          >
            <Link href="/auth/login">I already have an account</Link>
          </Button>
        </div>
      </AuthShell>
    </PublicAuthRoute>
  );
}

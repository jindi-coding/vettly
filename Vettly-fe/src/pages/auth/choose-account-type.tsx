import Link from "next/link";
import { useRouter } from "next/router";
import { useMemo, useState } from "react";

import { Button } from "@/components/ui/button";
import { AccountTypeSelector } from "@/features/auth/components/AccountTypeSelector";
import { AuthShell } from "@/features/auth/components/AuthShell";
import { GoogleLoginForm } from "@/features/auth/components/GoogleLoginForm";
import { PublicAuthRoute } from "@/features/auth/components/PublicAuthRoute";
import type { SelectableAuthRole } from "@/features/auth/types/auth.types";

export default function ChooseAccountTypePage() {
  const router = useRouter();
  const mode = router.query.mode === "register" ? "register" : "login";
  const requestedRole = router.query.role;
  const queryRole: SelectableAuthRole =
    requestedRole === "employer" || requestedRole === "admin" ? requestedRole : "worker";
  const [selectedRole, setSelectedRole] = useState<SelectableAuthRole | null>(null);
  const allowedRoles = useMemo<SelectableAuthRole[]>(
    () => (mode === "register" ? ["worker", "employer"] : ["worker", "employer", "admin"]),
    [mode]
  );
  const activeRole = allowedRoles.includes(selectedRole ?? queryRole)
    ? (selectedRole ?? queryRole)
    : "worker";

  return (
    <PublicAuthRoute>
      <AuthShell
        title={mode === "register" ? "Create your account" : "Choose your workspace"}
        description="Select how you use Vettly, then continue securely with Google."
      >
        <div className="space-y-5">
          <AccountTypeSelector
            selectedRole={activeRole}
            onChange={setSelectedRole}
            roles={allowedRoles}
          />
          <GoogleLoginForm selectedRole={activeRole} mode={mode} />
          {mode === "login" ? (
            <Button
              asChild
              className="h-11 w-full border-slate-200 hover:border-[#0f9f8f]/50 hover:bg-[#effaf8] hover:text-slate-950"
              variant="outline"
            >
              <Link href="/auth/register">Create a new account</Link>
            </Button>
          ) : null}
        </div>
      </AuthShell>
    </PublicAuthRoute>
  );
}

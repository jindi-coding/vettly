import type { FetchBaseQueryError } from "@reduxjs/toolkit/query";
import Script from "next/script";
import { useRouter } from "next/router";
import { useCallback, useEffect, useRef, useState } from "react";

import { env } from "@/config/env";
import { useAddAccountMutation, useGoogleLoginMutation } from "@/features/auth/api/authApi";
import { authActions } from "@/features/auth/store/authSlice";
import { getRedirectForRoles } from "@/features/auth/utils/roleRedirects";
import type { SelectableAuthRole } from "@/features/auth/types/auth.types";
import { cn } from "@/lib/utils";
import { useAppDispatch } from "@/store/hooks";

type GoogleLoginFormProps = {
  selectedRole: SelectableAuthRole;
  mode: "login" | "register";
};

const userTypeByRole: Record<SelectableAuthRole, number> = {
  worker: 0,
  employer: 1,
  admin: 3
};

const googleButtonWidth = 400;

function isGoogleIdentityReady() {
  return typeof window !== "undefined" && Boolean(window.google?.accounts?.id);
}

function getAuthErrorMessage(error: unknown, role: SelectableAuthRole, mode: "login" | "register") {
  const status =
    error && typeof error === "object" && "status" in error
      ? (error as FetchBaseQueryError).status
      : undefined;

  if (status === 403 && role === "admin") {
    return "This Google account is not approved for admin access. Ask a Super Admin to add it first.";
  }

  return mode === "register"
    ? "Unable to create your account with Google. Please try again."
    : "Unable to sign in with Google. Please try again.";
}

export function GoogleLoginForm({ selectedRole, mode }: GoogleLoginFormProps) {
  const router = useRouter();
  const dispatch = useAppDispatch();
  const googleButtonRef = useRef<HTMLDivElement>(null);
  const selectedRoleRef = useRef<SelectableAuthRole>(selectedRole);
  const [scriptReady, setScriptReady] = useState(isGoogleIdentityReady);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [googleLogin, { isLoading }] = useGoogleLoginMutation();
  const [addAccount, { isLoading: isRegistering }] = useAddAccountMutation();
  const hasGoogleClientId = env.NEXT_PUBLIC_GOOGLE_CLIENT_ID.trim().length > 0;
  const isGoogleApiKey = env.NEXT_PUBLIC_GOOGLE_CLIENT_ID.startsWith("AIza");
  const isGoogleConfigured =
    hasGoogleClientId &&
    !isGoogleApiKey &&
    env.NEXT_PUBLIC_GOOGLE_CLIENT_ID.endsWith(".apps.googleusercontent.com");

  const handleCredential = useCallback(
    async (response: GoogleCredentialResponse) => {
      if (!response.credential) {
        setErrorMessage("Google did not return a sign-in token.");
        return;
      }

      const role = selectedRoleRef.current;

      try {
        setErrorMessage(null);
        void router.push("/auth/callback?status=loading");

        const payload = {
          idToken: response.credential,
          userType: userTypeByRole[role]
        };
        const session = await (mode === "register"
          ? addAccount(payload).unwrap()
          : googleLogin(payload).unwrap());

        dispatch(authActions.setSession(session));
        await router.replace(getRedirectForRoles(session.user.roles));
      } catch (error) {
        const message = getAuthErrorMessage(error, role, mode);
        setErrorMessage(message);
        await router.replace(
          `/auth/callback?status=error&mode=${mode}&message=${encodeURIComponent(message)}`
        );
      }
    },
    [addAccount, dispatch, googleLogin, mode, router]
  );

  useEffect(() => {
    selectedRoleRef.current = selectedRole;
  }, [selectedRole]);

  useEffect(() => {
    if (!scriptReady || !isGoogleConfigured || !googleButtonRef.current) {
      return;
    }

    const googleIdentity = window.google?.accounts?.id;
    if (!googleIdentity) {
      const timeoutId = window.setTimeout(() => {
        setScriptReady(isGoogleIdentityReady());
      }, 100);

      return () => window.clearTimeout(timeoutId);
    }

    googleButtonRef.current.innerHTML = "";
    googleIdentity.initialize({
      client_id: env.NEXT_PUBLIC_GOOGLE_CLIENT_ID,
      callback: handleCredential,
      cancel_on_tap_outside: true
    });

    googleIdentity.renderButton(googleButtonRef.current, {
      theme: "outline",
      size: "large",
      type: "standard",
      shape: "rectangular",
      text: "continue_with",
      width: googleButtonWidth
    });
  }, [handleCredential, isGoogleConfigured, scriptReady]);

  return (
    <div className="space-y-5">
      <Script
        src="https://accounts.google.com/gsi/client"
        async
        defer
        onLoad={() => setScriptReady(isGoogleIdentityReady())}
        onReady={() => setScriptReady(isGoogleIdentityReady())}
      />

      {isGoogleConfigured ? (
        <div className="w-full">
          <div
            className={cn(
              "min-h-11 w-full overflow-hidden [&>div]:!w-full [&_iframe]:!w-full",
              (isLoading || isRegistering) && "pointer-events-none opacity-60"
            )}
            ref={googleButtonRef}
          />
        </div>
      ) : (
        <p className="rounded-md border border-destructive/30 bg-destructive/5 p-3 text-sm text-destructive">
          {isGoogleApiKey
            ? "NEXT_PUBLIC_GOOGLE_CLIENT_ID contains a Google API key. Use a Google OAuth Web Client ID ending in .apps.googleusercontent.com."
            : "Add your Google OAuth Web Client ID to NEXT_PUBLIC_GOOGLE_CLIENT_ID to enable Google sign-in."}
        </p>
      )}

      {errorMessage ? <p className="text-sm text-destructive">{errorMessage}</p> : null}
    </div>
  );
}

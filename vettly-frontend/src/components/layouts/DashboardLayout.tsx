import Link from "next/link";
import { useRouter } from "next/router";
import type { ElementType } from "react";
import type { PropsWithChildren } from "react";
import { useState } from "react";
import {
  BarChart3,
  BriefcaseBusiness,
  Building2,
  Car,
  CreditCard,
  FileCheck2,
  Home,
  Inbox,
  Loader2,
  LogOut,
  Menu,
  MessageSquareWarning,
  Search,
  ShieldCheck,
  SlidersHorizontal,
  Star,
  UserCircle,
  Users,
  Wallet,
  X
} from "lucide-react";

import { Button } from "@/components/ui/button";
import { useRevokeRefreshTokenMutation } from "@/features/auth/api/authApi";
import { useAuth } from "@/features/auth/hooks/useAuth";
import { authActions } from "@/features/auth/store/authSlice";
import {
  useGetEmployerAccessStatusQuery,
  useGetEmployerHireRequestsQuery
} from "@/features/employers/api/employersApi";
import { VettlyWordmark } from "@/features/marketing/components/shell/VettlyMark";
import { useGetWorkerCertificationsQuery } from "@/features/workers/api/technicalCapabilityApi";
import {
  useGetWorkerDocumentsQuery,
  useGetWorkerHireRequestsQuery,
  useGetWorkerOnboardingProgressQuery
} from "@/features/workers/api/workersApi";
import { isNotFoundError } from "@/features/workers/utils/apiErrors";
import { requiresReplacement } from "@/features/workers/utils/reviewStatus";
import { cn } from "@/lib/utils";
import { useAppDispatch } from "@/store/hooks";
import type { Role } from "@/types/roles";

type DashboardLayoutProps = PropsWithChildren<{
  title: string;
  description?: string;
}>;

type NavItem = {
  href: string;
  label: string;
  icon: ElementType;
  roles?: Role[];
  authenticatedOnly?: boolean;
  requiredEmployerActionKey?: string;
  requiresActiveEmployerSubscription?: boolean;
  /** Hidden until the worker has created a profile; these routes 404 without one. */
  requiresWorkerProfile?: boolean;
};

function isPaidSubscriptionStatus(status?: string | null) {
  const normalized = String(status ?? "")
    .replace(/\s+/g, "")
    .toLowerCase();
  return ["active", "paid", "completed", "current", "trialing"].includes(normalized);
}

const navItems: NavItem[] = [
  { href: "/worker/onboarding", label: "Dashboard", icon: Home, roles: ["worker"] },
  {
    href: "/worker/verification",
    label: "Verification",
    icon: ShieldCheck,
    roles: ["worker"],
    requiresWorkerProfile: true
  },
  {
    href: "/worker/hire-requests",
    label: "Inbox",
    icon: Inbox,
    roles: ["worker"],
    requiresWorkerProfile: true
  },
  {
    href: "/worker/reviews",
    label: "Reviews",
    icon: Star,
    roles: ["worker"],
    requiresWorkerProfile: true
  },
  {
    href: "/worker/billing",
    label: "Billing",
    icon: Wallet,
    roles: ["worker"],
    requiresWorkerProfile: true
  },
  { href: "/employer/access", label: "Dashboard", icon: Home, roles: ["employer"] },
  { href: "/employer/profile", label: "Profile", icon: UserCircle, roles: ["employer"] },
  {
    href: "/employer/verification",
    label: "Verification",
    icon: ShieldCheck,
    roles: ["employer"],
    requiresActiveEmployerSubscription: true
  },
  {
    href: "/employer/vehicles",
    label: "Vehicles",
    icon: Car,
    roles: ["employer"],
    requiresActiveEmployerSubscription: true
  },
  {
    href: "/employer/search",
    label: "Search",
    icon: Search,
    roles: ["employer"],
    requiredEmployerActionKey: "browse_workers"
  },
  {
    href: "/employer/hire-requests",
    label: "Hiring",
    icon: BriefcaseBusiness,
    roles: ["employer"],
    requiredEmployerActionKey: "send_hire_request"
  },
  { href: "/employer/reviews", label: "Reviews", icon: Star, roles: ["employer"] },
  { href: "/employer/billing", label: "Billing", icon: Wallet, roles: ["employer"] },
  { href: "/admin/verification", label: "Verification", icon: FileCheck2, roles: ["admin"] },
  { href: "/admin/company-verifications", label: "Companies", icon: Building2, roles: ["admin"] },
  {
    href: "/admin/verification-check-configurations",
    label: "Check Config",
    icon: SlidersHorizontal,
    roles: ["admin"]
  },
  { href: "/admin/vehicle-verifications", label: "Vehicles", icon: Car, roles: ["admin"] },
  { href: "/admin/employer-documents", label: "Employer Docs", icon: Building2, roles: ["admin"] },
  { href: "/admin/payments", label: "Payments", icon: CreditCard, roles: ["admin"] },
  { href: "/admin/demand-scores", label: "Demand", icon: BarChart3, roles: ["admin"] },
  {
    href: "/admin/review-disputes",
    label: "Disputes",
    icon: MessageSquareWarning,
    roles: ["admin"]
  },
  { href: "/admin/users", label: "Admin Users", icon: Users, roles: ["admin"] },
  { href: "/admin/platform-users", label: "All Users", icon: Users, roles: ["admin"] },
  { href: "/admin/billing", label: "Billing", icon: Wallet, roles: ["admin"] }
];

export function DashboardLayout({ title, description, children }: DashboardLayoutProps) {
  const router = useRouter();
  const dispatch = useAppDispatch();
  const [isMobileNavOpen, setIsMobileNavOpen] = useState(false);
  const { isAuthenticated, user, refreshToken } = useAuth();
  const [revokeRefreshToken, { isLoading: isSigningOut }] = useRevokeRefreshTokenMutation();
  const primaryRole = user?.roles[0];
  const isWorker = isAuthenticated && Boolean(user?.roles.includes("worker"));
  const {
    data: workerOnboardingProgress,
    error: workerOnboardingProgressError,
    isLoading: isWorkerOnboardingProgressLoading
  } = useGetWorkerOnboardingProgressQuery(undefined, { skip: !isWorker });
  // A 404 from the progress endpoint means the worker has not created a profile yet.
  // Treat "still loading" as "no profile" so gated tabs never flash in and out.
  const hasWorkerProfile =
    isWorker &&
    !isWorkerOnboardingProgressLoading &&
    !isNotFoundError(workerOnboardingProgressError) &&
    Boolean(workerOnboardingProgress);
  const canViewWorkerInbox = hasWorkerProfile;
  const canViewWorkerReviewTasks = hasWorkerProfile;
  const isEmployer = isAuthenticated && Boolean(user?.roles.includes("employer"));
  const canViewEmployerHiring = isEmployer;
  const { data: employerAccessStatus } = useGetEmployerAccessStatusQuery(undefined, {
    skip: !isEmployer
  });
  const { data: workerPendingHireRequests } = useGetWorkerHireRequestsQuery(
    { page: 1, pageSize: 1, status: "Pending" },
    { skip: !canViewWorkerInbox }
  );
  const { data: employerPendingHireRequests } = useGetEmployerHireRequestsQuery(
    { page: 1, pageSize: 1, status: "Pending" },
    { skip: !canViewEmployerHiring }
  );
  const { data: workerDocuments = [] } = useGetWorkerDocumentsQuery(undefined, {
    skip: !canViewWorkerReviewTasks
  });
  const { data: workerCertifications = [] } = useGetWorkerCertificationsQuery(undefined, {
    skip: !canViewWorkerReviewTasks
  });
  const workerPendingHireRequestCount = workerPendingHireRequests?.total ?? 0;
  const employerPendingHireRequestCount = employerPendingHireRequests?.total ?? 0;
  const workerReplacementTaskCount =
    workerDocuments.filter(requiresReplacement).length +
    workerCertifications.filter(requiresReplacement).length;
  const visibleNavItems = navItems.filter((item) => {
    if (item.authenticatedOnly && !isAuthenticated) {
      return false;
    }

    if (!item.roles?.length) {
      return true;
    }

    if (!isAuthenticated) {
      return false;
    }

    if (!item.roles.some((role) => user?.roles.includes(role))) {
      return false;
    }

    if (item.requiresWorkerProfile && !hasWorkerProfile) {
      return false;
    }

    if (item.roles.includes("employer")) {
      if (
        item.requiresActiveEmployerSubscription &&
        !isPaidSubscriptionStatus(employerAccessStatus?.subscriptionStatus)
      ) {
        return false;
      }

      if (item.requiredEmployerActionKey) {
        return Boolean(
          employerAccessStatus?.allowedActions.some(
            (action) => action.key === item.requiredEmployerActionKey
          )
        );
      }
    }

    return true;
  });

  const getNavBadgeCount = (href: string) => {
    if (href === "/worker/hire-requests") {
      return workerPendingHireRequestCount;
    }

    if (href === "/worker/onboarding" || href === "/worker/verification") {
      return workerReplacementTaskCount;
    }

    if (href === "/employer/hire-requests") {
      return employerPendingHireRequestCount;
    }

    return 0;
  };

  const handleSignOut = async () => {
    if (isSigningOut) {
      return;
    }

    if (refreshToken) {
      try {
        await revokeRefreshToken({ refreshToken }).unwrap();
      } catch {
        // Session is cleared locally even if the server-side revoke call fails.
      }
    }

    dispatch(authActions.clearSession());
  };

  const renderNavItems = (onNavigate?: () => void, tabIndex?: number) => (
    <nav className="flex flex-col gap-1">
      {visibleNavItems.map((item) => {
        const isActive =
          router.pathname === item.href || router.pathname.startsWith(`${item.href}/`);
        const badgeCount = getNavBadgeCount(item.href);
        const Icon = item.icon;

        return (
          <Link
            className={cn(
              "ease-apple inline-flex min-h-11 items-center justify-between gap-3 rounded-md px-3 py-2 text-sm font-medium text-muted-foreground transition-[background-color,color,transform] duration-300 hover:-translate-y-px hover:bg-muted hover:text-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring motion-reduce:transform-none motion-reduce:transition-none",
              isActive && "bg-primary/10 text-primary"
            )}
            href={item.href}
            key={item.href}
            onClick={onNavigate}
            tabIndex={tabIndex}
          >
            <span className="flex min-w-0 items-center gap-3">
              <Icon className="h-4 w-4 shrink-0" aria-hidden="true" />
              <span className="truncate">{item.label}</span>
            </span>
            {badgeCount > 0 ? (
              <span
                aria-label={`${badgeCount} pending item${badgeCount === 1 ? "" : "s"}`}
                className="inline-flex h-5 min-w-5 items-center justify-center rounded-full bg-primary px-1.5 text-xs font-semibold leading-none text-primary-foreground"
              >
                {badgeCount > 99 ? "99+" : badgeCount}
              </span>
            ) : null}
          </Link>
        );
      })}
    </nav>
  );

  return (
    <div className="flex h-screen overflow-hidden bg-background [height:100dvh] lg:grid lg:grid-cols-[17rem_minmax(0,1fr)] xl:grid-cols-[18rem_minmax(0,1fr)]">
      <div
        aria-hidden={!isMobileNavOpen}
        className={cn(
          "fixed inset-0 z-50 lg:hidden",
          isMobileNavOpen ? "pointer-events-auto" : "pointer-events-none"
        )}
        role="dialog"
        aria-modal="true"
        aria-label="Navigation menu"
      >
        <button
          aria-label="Close navigation backdrop"
          className={cn(
            "ease-apple absolute inset-0 bg-foreground/30 backdrop-blur-[2px] transition-opacity duration-500 motion-reduce:transition-none",
            isMobileNavOpen ? "opacity-100" : "opacity-0"
          )}
          onClick={() => setIsMobileNavOpen(false)}
          tabIndex={isMobileNavOpen ? 0 : -1}
          type="button"
        />
        <aside
          className={cn(
            "ease-apple relative flex h-full w-[min(22rem,86vw)] flex-col border-r bg-card shadow-xl transition-transform duration-500 will-change-transform motion-reduce:transition-none",
            isMobileNavOpen ? "translate-x-0" : "-translate-x-full"
          )}
        >
          <div className="flex h-16 items-center justify-between border-b px-4">
            <Link
              className="flex items-center gap-2 font-semibold"
              href="/"
              onClick={() => setIsMobileNavOpen(false)}
              tabIndex={isMobileNavOpen ? 0 : -1}
            >
              <VettlyWordmark className="text-foreground" printClassName="text-primary" />
            </Link>
            <Button
              aria-label="Close navigation"
              onClick={() => setIsMobileNavOpen(false)}
              size="icon"
              tabIndex={isMobileNavOpen ? 0 : -1}
              type="button"
              variant="ghost"
            >
              <X className="h-5 w-5" aria-hidden="true" />
            </Button>
          </div>
          <div className="theme-scrollbar min-h-0 flex-1 overflow-y-auto p-3">
            {renderNavItems(() => setIsMobileNavOpen(false), isMobileNavOpen ? 0 : -1)}
          </div>
        </aside>
      </div>

      <aside className="hidden border-r bg-card lg:flex lg:h-screen lg:flex-col">
        <div className="flex h-16 shrink-0 items-center border-b px-5">
          <Link href="/" className="flex items-center gap-2 font-semibold">
            <VettlyWordmark className="text-foreground" printClassName="text-primary" />
          </Link>
        </div>
        <div className="theme-scrollbar min-h-0 flex-1 overflow-y-auto p-3">{renderNavItems()}</div>
      </aside>

      <div className="flex min-w-0 flex-1 flex-col overflow-hidden">
        <header className="ease-apple z-30 shrink-0 border-b bg-card/95 backdrop-blur transition-colors duration-300">
          <div className="flex h-16 items-center justify-between gap-4 px-4 sm:px-6 lg:px-8">
            <div className="flex min-w-0 items-center gap-3">
              <Button
                aria-label="Open navigation"
                className="lg:hidden"
                onClick={() => setIsMobileNavOpen(true)}
                size="icon"
                type="button"
                variant="ghost"
              >
                <Menu className="h-5 w-5" aria-hidden="true" />
              </Button>
              <Link href="/" className="flex items-center gap-2 font-semibold lg:hidden">
                <VettlyWordmark className="text-foreground" printClassName="text-primary" />
              </Link>
            </div>
            <div className="flex min-w-0 items-center justify-end gap-3">
              {isAuthenticated && user ? (
                <>
                  <div className="hidden min-w-0 items-center gap-2 sm:flex">
                    <UserCircle
                      className="h-5 w-5 shrink-0 text-muted-foreground"
                      aria-hidden="true"
                    />
                    <div className="min-w-0 text-right">
                      <p className="truncate text-sm font-medium">{user.name || user.email}</p>
                      <p className="truncate text-xs capitalize text-muted-foreground">
                        {primaryRole ?? "Signed in"}
                      </p>
                    </div>
                  </div>
                  <Button
                    type="button"
                    variant="ghost"
                    size="icon"
                    aria-label={isSigningOut ? "Signing out" : "Sign out"}
                    onClick={handleSignOut}
                    disabled={isSigningOut}
                  >
                    {isSigningOut ? (
                      <Loader2 className="h-4 w-4 animate-spin" aria-hidden="true" />
                    ) : (
                      <LogOut className="h-4 w-4" aria-hidden="true" />
                    )}
                  </Button>
                </>
              ) : (
                <Button asChild size="sm" variant="outline">
                  <Link href="/auth/login">Sign in</Link>
                </Button>
              )}
            </div>
          </div>
        </header>
        <main className="theme-scrollbar min-h-0 flex-1 overflow-y-auto scroll-smooth px-4 py-5 sm:px-6 sm:py-6 lg:px-8 xl:py-8">
          <div
            className="dashboard-content-enter mx-auto w-full max-w-screen-2xl"
            key={router.asPath}
          >
            <div className="mb-5 sm:mb-6">
              <h1 className="text-xl font-semibold tracking-normal sm:text-2xl">{title}</h1>
              {description ? (
                <p className="mt-1 max-w-3xl text-sm text-muted-foreground">{description}</p>
              ) : null}
            </div>
            {children}
          </div>
        </main>
      </div>
    </div>
  );
}

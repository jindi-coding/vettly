import { BriefcaseBusiness, ShieldCheck, UserRound } from "lucide-react";

import { cn } from "@/lib/utils";
import type { Role } from "@/types/roles";

type AccountTypeSelectorProps = {
  selectedRole: Role;
  onChange: (role: Role) => void;
  roles?: Role[];
};

const roleOptions: Array<{
  label: string;
  description: string;
  value: Role;
  icon: typeof UserRound;
}> = [
  {
    label: "Worker",
    description: "Build a verified profile for better work opportunities.",
    value: "worker",
    icon: UserRound
  },
  {
    label: "Employer",
    description: "Hire verified workers and manage trust checks.",
    value: "employer",
    icon: BriefcaseBusiness
  },
  {
    label: "Admin",
    description: "Review verification queues and platform trust.",
    value: "admin",
    icon: ShieldCheck
  }
];

export function AccountTypeSelector({ selectedRole, onChange, roles }: AccountTypeSelectorProps) {
  const visibleRoleOptions = roles?.length
    ? roleOptions.filter((role) => roles.includes(role.value))
    : roleOptions;

  return (
    <div className="space-y-2">
      {visibleRoleOptions.map((role) => {
        const Icon = role.icon;
        const isSelected = selectedRole === role.value;

        return (
          <button
            key={role.value}
            type="button"
            className={cn(
              "group flex w-full items-center gap-3 rounded-md border px-4 py-3 text-left transition",
              "focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[#0f9f8f] focus-visible:ring-offset-2",
              isSelected
                ? "border-[#0f9f8f] bg-[#0f9f8f] text-white shadow-sm hover:bg-[#0d887b]"
                : "border-slate-200 bg-white text-slate-950 hover:border-[#0f9f8f]/50 hover:bg-[#effaf8]"
            )}
            onClick={() => onChange(role.value)}
          >
            <span
              className={cn(
                "flex h-9 w-9 shrink-0 items-center justify-center rounded-md transition",
                isSelected
                  ? "bg-white/15 text-white"
                  : "bg-[#e8f7f5] text-[#0f8f82] group-hover:bg-white"
              )}
            >
              <Icon className="h-5 w-5" aria-hidden="true" />
            </span>
            <span className="min-w-0">
              <span className="block text-sm font-medium">{role.label}</span>
              <span
                className={cn(
                  "block text-xs leading-5",
                  isSelected ? "text-white/85" : "text-slate-600"
                )}
              >
                {role.description}
              </span>
            </span>
          </button>
        );
      })}
    </div>
  );
}

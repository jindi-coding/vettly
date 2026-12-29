import Link from "next/link";
import { AlertTriangle } from "lucide-react";

interface Props {
  missingMandatory: string[];
}

const REQUIREMENT_LINKS: Record<string, string> = {
  "Capability Profile": "/worker/capability",
  "Trade Certificate": "/worker/certifications",
  "Forklift Certificate": "/worker/certifications",
  "Food Safety Certificate": "/worker/certifications",
  "First Aid Certificate": "/worker/certifications",
  Identity: "/worker/documents",
  "Criminal Check": "/worker/documents",
  "Driver License": "/worker/documents",
  PDP: "/worker/documents",
  Reference: "/worker/documents"
};

function getLink(requirementName: string): string {
  for (const [key, href] of Object.entries(REQUIREMENT_LINKS)) {
    if (requirementName.toLowerCase().includes(key.toLowerCase())) return href;
  }
  return "/worker/onboarding";
}

export function MissingRequirementsPanel({ missingMandatory }: Props) {
  if (missingMandatory.length === 0) return null;

  return (
    <div className="rounded-md border border-amber-200 bg-amber-50 p-4">
      <div className="flex items-start gap-3">
        <AlertTriangle className="mt-0.5 h-4 w-4 shrink-0 text-amber-600" aria-hidden="true" />
        <div className="min-w-0">
          <p className="text-sm font-semibold text-amber-800">Missing required information</p>
          <p className="mt-0.5 text-sm text-amber-700">
            Complete the following before you can submit for verification:
          </p>
          <ul className="mt-2 space-y-1">
            {missingMandatory.map((item) => (
              <li key={item} className="text-sm text-amber-800">
                <Link
                  href={getLink(item)}
                  className="underline underline-offset-2 hover:text-amber-900"
                >
                  {item}
                </Link>
              </li>
            ))}
          </ul>
        </div>
      </div>
    </div>
  );
}

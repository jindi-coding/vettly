import Link from "next/link";
import { ArrowLeft } from "lucide-react";

import { Button } from "@/components/ui/button";

export function WorkerOnboardingBackLink() {
  return (
    <Button asChild size="sm" variant="ghost">
      <Link href="/worker/onboarding">
        <ArrowLeft className="h-4 w-4" aria-hidden="true" />
        Back to onboarding
      </Link>
    </Button>
  );
}

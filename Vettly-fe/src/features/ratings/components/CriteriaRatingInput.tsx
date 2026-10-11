import { RatingStars } from "./RatingStars";
import { cn } from "@/lib/utils";

export interface CriteriaField {
  code: string;
  label: string;
  description?: string;
}

interface CriteriaRatingInputProps {
  criteria: CriteriaField[];
  values: Record<string, number>;
  onChange: (code: string, score: number) => void;
  className?: string;
}

export function CriteriaRatingInput({
  criteria,
  values,
  onChange,
  className
}: CriteriaRatingInputProps) {
  return (
    <div className={cn("space-y-4", className)}>
      {criteria.map((criterion) => (
        <div key={criterion.code} className="flex items-center justify-between gap-4">
          <div className="min-w-0">
            <p className="text-sm font-medium">{criterion.label}</p>
            {criterion.description ? (
              <p className="text-xs text-muted-foreground">{criterion.description}</p>
            ) : null}
          </div>
          <RatingStars
            value={values[criterion.code] ?? 0}
            interactive
            size="lg"
            onChange={(score) => onChange(criterion.code, score)}
          />
        </div>
      ))}
    </div>
  );
}

export const EMPLOYER_TO_WORKER_CRITERIA: CriteriaField[] = [
  {
    code: "Reliability",
    label: "Reliability",
    description: "Showed up on time and completed work as agreed"
  },
  {
    code: "Communication",
    label: "Communication",
    description: "Responsive and clear in communication"
  },
  {
    code: "Professionalism",
    label: "Professionalism",
    description: "Conducted themselves professionally"
  },
  {
    code: "QualityOfWork",
    label: "Quality of Work",
    description: "Delivered work to the expected standard"
  },
  {
    code: "Punctuality",
    label: "Punctuality",
    description: "Arrived and met deadlines consistently"
  }
];

export const WORKER_TO_EMPLOYER_CRITERIA: CriteriaField[] = [
  {
    code: "PaymentReliability",
    label: "Payment Reliability",
    description: "Paid on time and as agreed"
  },
  { code: "Communication", label: "Communication", description: "Clear and timely communication" },
  {
    code: "WorkConditions",
    label: "Work Conditions",
    description: "Safe and reasonable working environment"
  },
  {
    code: "RespectProfessionalism",
    label: "Respect & Professionalism",
    description: "Treated you with respect and professionalism"
  },
  {
    code: "WouldWorkAgain",
    label: "Would Work Again",
    description: "You would accept work from this employer again"
  }
];

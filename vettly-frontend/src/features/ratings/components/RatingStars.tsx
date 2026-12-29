import { Star } from "lucide-react";
import { cn } from "@/lib/utils";

interface RatingStarsProps {
  value: number;
  max?: number;
  interactive?: boolean;
  size?: "sm" | "md" | "lg";
  onChange?: (value: number) => void;
  className?: string;
}

const sizeClasses = {
  sm: "h-4 w-4",
  md: "h-5 w-5",
  lg: "h-7 w-7"
};

export function RatingStars({
  value,
  max = 5,
  interactive = false,
  size = "md",
  onChange,
  className
}: RatingStarsProps) {
  return (
    <div className={cn("flex items-center gap-0.5", className)}>
      {Array.from({ length: max }, (_, i) => {
        const starValue = i + 1;
        const filled = starValue <= Math.round(value);
        return (
          <button
            key={starValue}
            type={interactive ? "button" : undefined}
            disabled={!interactive}
            onClick={interactive && onChange ? () => onChange(starValue) : undefined}
            className={cn(
              "transition-colors",
              interactive ? "cursor-pointer hover:scale-110" : "pointer-events-none cursor-default",
              filled ? "text-yellow-400" : "text-muted-foreground/30"
            )}
            aria-label={interactive ? `Rate ${starValue} out of ${max}` : undefined}
          >
            <Star
              className={cn(sizeClasses[size], filled ? "fill-yellow-400" : "fill-transparent")}
              aria-hidden="true"
            />
          </button>
        );
      })}
    </div>
  );
}

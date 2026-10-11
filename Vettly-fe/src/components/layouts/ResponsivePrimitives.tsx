import type { ElementType, PropsWithChildren } from "react";

import { cn } from "@/lib/utils";

type PolymorphicProps = PropsWithChildren<{
  as?: ElementType;
  className?: string;
}>;

export function ResponsiveContainer({
  as: Component = "div",
  className,
  children
}: PolymorphicProps) {
  return (
    <Component className={cn("mx-auto w-full max-w-screen-2xl px-4 sm:px-6 lg:px-8", className)}>
      {children}
    </Component>
  );
}

export function ResponsiveGrid({ as: Component = "div", className, children }: PolymorphicProps) {
  return (
    <Component
      className={cn("grid gap-4 sm:grid-cols-2 xl:grid-cols-3 2xl:grid-cols-4", className)}
    >
      {children}
    </Component>
  );
}

export function ResponsiveCard({
  as: Component = "section",
  className,
  children
}: PolymorphicProps) {
  return (
    <Component className={cn("rounded-md border bg-card p-4 shadow-sm sm:p-5", className)}>
      {children}
    </Component>
  );
}

type ResponsiveFormLayoutProps = PolymorphicProps & {
  columns?: "auto" | "two" | "three";
};

export function ResponsiveFormLayout({
  as: Component = "div",
  children,
  className,
  columns = "auto"
}: ResponsiveFormLayoutProps) {
  const columnClasses = {
    auto: "grid-cols-1 sm:grid-cols-2 xl:grid-cols-3",
    two: "grid-cols-1 md:grid-cols-2",
    three: "grid-cols-1 md:grid-cols-2 xl:grid-cols-3"
  };

  return (
    <Component className={cn("grid gap-4", columnClasses[columns], className)}>
      {children}
    </Component>
  );
}

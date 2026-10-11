import type { ErrorInfo, PropsWithChildren, ReactNode } from "react";
import { Component } from "react";

import { ErrorState } from "@/components/states/ErrorState";

type ErrorBoundaryState = {
  error?: Error;
};

export class ErrorBoundary extends Component<PropsWithChildren, ErrorBoundaryState> {
  override state: ErrorBoundaryState = {};

  static getDerivedStateFromError(error: Error): ErrorBoundaryState {
    return { error };
  }

  override componentDidCatch(error: Error, errorInfo: ErrorInfo) {
    if (process.env.NODE_ENV !== "production") {
      console.error(error, errorInfo);
    }
  }

  override render(): ReactNode {
    if (this.state.error) {
      return <ErrorState title="Something went wrong" description={this.state.error.message} />;
    }

    return this.props.children;
  }
}

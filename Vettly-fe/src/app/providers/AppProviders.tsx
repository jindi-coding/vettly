import { useEffect, type PropsWithChildren } from "react";
import { useRouter } from "next/router";
import { Provider } from "react-redux";

import { ErrorBoundary } from "@/components/common/ErrorBoundary";
import { ToastProvider } from "@/components/feedback/ToastProvider";
import { AuthSessionManager } from "@/features/auth/components/AuthSessionManager";
import { apiTagTypes, baseApi } from "@/services/api/baseApi";
import { useAppDispatch } from "@/store/hooks";
import { store } from "@/store/store";

function RouteDataFreshness() {
  const dispatch = useAppDispatch();
  const router = useRouter();

  useEffect(() => {
    const refetchPageData = () => {
      dispatch(baseApi.util.invalidateTags([...apiTagTypes]));
    };

    router.events.on("routeChangeComplete", refetchPageData);

    return () => {
      router.events.off("routeChangeComplete", refetchPageData);
    };
  }, [dispatch, router.events]);

  return null;
}

export function AppProviders({ children }: PropsWithChildren) {
  return (
    <Provider store={store}>
      <RouteDataFreshness />
      <AuthSessionManager>
        <ToastProvider>
          <ErrorBoundary>{children}</ErrorBoundary>
        </ToastProvider>
      </AuthSessionManager>
    </Provider>
  );
}

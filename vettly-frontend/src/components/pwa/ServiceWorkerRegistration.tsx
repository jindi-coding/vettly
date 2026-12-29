import { useEffect } from "react";

const SERVICE_WORKER_PATH = "/sw.js";
const LOG_PREFIX = "[PWA]";

export function ServiceWorkerRegistration() {
  useEffect(() => {
    if (process.env.NODE_ENV !== "production") {
      console.info(
        `${LOG_PREFIX} Skipping service worker registration: not a production build (NODE_ENV=${process.env.NODE_ENV})`
      );
      return;
    }

    if (!("serviceWorker" in navigator)) {
      console.warn(
        `${LOG_PREFIX} Skipping service worker registration: navigator.serviceWorker unavailable (insecure context or unsupported browser)`
      );
      return;
    }

    const handleControllerChange = () => {
      console.info(
        `${LOG_PREFIX} Active service worker controller changed; new worker now controls the page`
      );
    };

    const handleLoad = () => {
      console.info(`${LOG_PREFIX} Registering service worker at ${SERVICE_WORKER_PATH}`);

      navigator.serviceWorker
        .register(SERVICE_WORKER_PATH)
        .then((registration) => {
          console.info(`${LOG_PREFIX} Service worker registered (scope: ${registration.scope})`);

          registration.addEventListener("updatefound", () => {
            const installing = registration.installing;
            console.info(`${LOG_PREFIX} Service worker update found; installing new version`);

            if (!installing) {
              return;
            }

            installing.addEventListener("statechange", () => {
              console.info(`${LOG_PREFIX} Installing worker state: ${installing.state}`);

              if (installing.state === "redundant") {
                console.warn(
                  `${LOG_PREFIX} Installing worker became redundant before activating (install likely failed)`
                );
              }
            });
          });
        })
        .catch((error) => {
          console.error(`${LOG_PREFIX} Service worker registration failed`, error);
        });
    };

    navigator.serviceWorker.addEventListener("controllerchange", handleControllerChange);
    window.addEventListener("load", handleLoad);

    return () => {
      window.removeEventListener("load", handleLoad);
      navigator.serviceWorker.removeEventListener("controllerchange", handleControllerChange);
    };
  }, []);

  return null;
}

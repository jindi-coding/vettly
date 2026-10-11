const CACHE_VERSION = "vettly-pwa-v1";
const LOG_PREFIX = "[PWA:sw]";
const APP_SHELL = ["/", "/manifest.webmanifest", "/icons/icon.svg", "/icons/icon-maskable.svg"];

self.addEventListener("install", (event) => {
  console.info(`${LOG_PREFIX} install: caching app shell (${CACHE_VERSION})`);
  event.waitUntil(
    caches
      .open(CACHE_VERSION)
      .then((cache) => cache.addAll(APP_SHELL))
      .then(() => {
        console.info(`${LOG_PREFIX} install: app shell cached`);
        return self.skipWaiting();
      })
      .catch((error) => {
        console.error(`${LOG_PREFIX} install failed: could not cache app shell`, APP_SHELL, error);
        throw error;
      })
  );
});

self.addEventListener("activate", (event) => {
  console.info(`${LOG_PREFIX} activate: cleaning stale caches`);
  event.waitUntil(
    caches
      .keys()
      .then((cacheNames) =>
        Promise.all(
          cacheNames
            .filter((cacheName) => cacheName !== CACHE_VERSION)
            .map((cacheName) => {
              console.info(`${LOG_PREFIX} activate: deleting stale cache ${cacheName}`);
              return caches.delete(cacheName);
            })
        )
      )
      .then(() => self.clients.claim())
      .catch((error) => {
        console.error(`${LOG_PREFIX} activate failed`, error);
        throw error;
      })
  );
});

self.addEventListener("fetch", (event) => {
  const { request } = event;

  if (request.method !== "GET") {
    return;
  }

  const requestUrl = new URL(request.url);

  if (requestUrl.origin !== self.location.origin) {
    return;
  }

  if (requestUrl.pathname.startsWith("/api/")) {
    return;
  }

  if (request.mode === "navigate") {
    event.respondWith(
      fetch(request)
        .then((response) => {
          const responseClone = response.clone();
          caches.open(CACHE_VERSION).then((cache) => {
            cache.put(request, responseClone);
          });
          return response;
        })
        .catch((error) => {
          console.warn(
            `${LOG_PREFIX} navigate fetch failed for ${requestUrl.pathname}; serving cached fallback`,
            error
          );
          return caches.match(request).then((cached) => {
            if (cached) {
              return cached;
            }
            console.warn(
              `${LOG_PREFIX} no cached match for ${requestUrl.pathname}; falling back to "/"`
            );
            return caches.match("/");
          });
        })
    );
    return;
  }

  event.respondWith(
    caches.match(request).then((cached) => {
      if (cached) {
        return cached;
      }

      return fetch(request)
        .then((response) => {
          if (!response || response.status !== 200) {
            console.warn(
              `${LOG_PREFIX} asset fetch returned non-cacheable response for ${requestUrl.pathname} (status: ${response ? response.status : "no response"})`
            );
            return response;
          }

          const responseClone = response.clone();
          caches.open(CACHE_VERSION).then((cache) => {
            cache.put(request, responseClone);
          });
          return response;
        })
        .catch((error) => {
          console.warn(
            `${LOG_PREFIX} asset fetch failed for ${requestUrl.pathname} and no cache available`,
            error
          );
          throw error;
        });
    })
  );
});

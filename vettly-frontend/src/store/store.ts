import { combineReducers, configureStore } from "@reduxjs/toolkit";
import { setupListeners } from "@reduxjs/toolkit/query";

import { baseApi } from "@/services/api/baseApi";
import authReducer from "@/features/auth/store/authSlice";
import hireWorkflowReducer from "@/features/employers/store/hireWorkflowSlice";

const rootReducer = combineReducers({
  auth: authReducer,
  hireWorkflow: hireWorkflowReducer,
  [baseApi.reducerPath]: baseApi.reducer
});

export const makeStore = () =>
  configureStore({
    reducer: rootReducer,
    middleware: (getDefaultMiddleware) =>
      getDefaultMiddleware({
        serializableCheck: {
          ignoredActions: ["persist/PERSIST"]
        }
      }).concat(baseApi.middleware),
    devTools: process.env.NODE_ENV !== "production"
  });

export const store = makeStore();
setupListeners(store.dispatch);

export type AppStore = typeof store;
export type RootState = ReturnType<typeof rootReducer>;
export type AppDispatch = AppStore["dispatch"];

import { createSlice, type PayloadAction } from '@reduxjs/toolkit';

export interface Toast {
  id: number;
  messages: string[];
  severity: 'error' | 'info';
  status?: number | string;
}

export interface ToastState {
  current: Toast | null;
}

const initialState: ToastState = { current: null };

let nextId = 1;

export const toastSlice = createSlice({
  name: 'toast',
  initialState,
  reducers: {
    // A newer toast replaces the one on screen; stacking API errors is just noise.
    toastShown: {
      reducer: (state, action: PayloadAction<Toast>) => {
        state.current = action.payload;
      },
      prepare: (toast: Omit<Toast, 'id' | 'severity'> & { severity?: Toast['severity'] }) => ({
        payload: { severity: 'error' as const, ...toast, id: nextId++ },
      }),
    },
    toastDismissed: (state, action: PayloadAction<number>) => {
      if (state.current?.id === action.payload) state.current = null;
    },
  },
  selectors: {
    selectCurrentToast: (state) => state.current,
  },
});

export const { toastShown, toastDismissed } = toastSlice.actions;
export const { selectCurrentToast } = toastSlice.selectors;

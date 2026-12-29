import { router, useLocalSearchParams } from 'expo-router';
import { useEffect, useRef } from 'react';

import { ScreenState } from '@/components/ScreenState';
import { toastShown } from '@/features/feedback/toastSlice';
import { useAppDispatch } from '@/store';

import { isFinalPaymentStatus, pendingPayment } from './checkout';
import { useVerifyPaymentMutation, type Payment } from './paymentApi';

const VERIFY_ATTEMPTS = 3;
const VERIFY_DELAY_MS = 2000;

/**
 * Where checkout ends: the WebView's return, Paystack's redirect on web, or the deep link.
 * Verifies the payment with the API, then goes back to the payment step, which shows the result.
 */
export function PaymentCallbackScreen() {
  const dispatch = useAppDispatch();
  const params = useLocalSearchParams<{ reference?: string; trxref?: string }>();
  const [verifyPayment] = useVerifyPaymentMutation();
  const started = useRef(false);

  useEffect(() => {
    if (started.current) return;
    started.current = true;

    void (async () => {
      const reference = params.reference || params.trxref || (await pendingPayment.get());
      if (reference) {
        try {
          // Paystack can report a just-finished checkout as pending for a few seconds, and a
          // flaky network can fail one call, so verify a few times before handing back.
          let payment: Payment | null = null;
          for (let attempt = 0; attempt < VERIFY_ATTEMPTS; attempt++) {
            if (attempt) await new Promise((resolve) => setTimeout(resolve, VERIFY_DELAY_MS));
            try {
              payment = await verifyPayment(reference).unwrap();
              if (isFinalPaymentStatus(payment.status)) break;
            } catch (error) {
              if (attempt === VERIFY_ATTEMPTS - 1 && !payment) throw error;
            }
          }
          if (!payment) throw new Error('Payment not verified');
          if (isFinalPaymentStatus(payment.status)) await pendingPayment.clear();
          dispatch(
            toastShown({
              messages: [
                payment.status === 'Completed'
                  ? 'Payment confirmed.'
                  : payment.status === 'Failed' || payment.status === 'Cancelled'
                    ? 'The payment did not go through.'
                    : 'Your payment is still being confirmed.',
              ],
              severity: payment.status === 'Completed' ? 'info' : 'error',
            }),
          );
        } catch {
          dispatch(
            toastShown({
              messages: ['We couldn’t check the payment yet. Use “Check payment status” to retry.'],
            }),
          );
        }
      }
      router.replace('/payment');
    })();
  }, [dispatch, params.reference, params.trxref, verifyPayment]);

  return <ScreenState kind="loading" label="Confirming your payment" />;
}

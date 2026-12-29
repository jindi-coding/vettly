import MaterialCommunityIcons from '@expo/vector-icons/MaterialCommunityIcons';
import * as Crypto from 'expo-crypto';
import { router } from 'expo-router';
import { useEffect, useMemo, useState } from 'react';
import { StyleSheet, View } from 'react-native';
import { Button, Checkbox, Divider, Text } from 'react-native-paper';

import { errorMessages } from '@/api';
import { ErrorMessages } from '@/components/ErrorMessages';
import { FormScroll } from '@/components/FormScroll';
import { ScreenState } from '@/components/ScreenState';
import { SectionCard } from '@/components/SectionCard';
import { StatusChip } from '@/components/StatusChip';
import { useGetOnboardingProgressQuery } from '@/features/onboarding/onboardingApi';
import { spacing, useAppTheme } from '@/theme';

import {
  formatMoney,
  isFinalPaymentStatus,
  payableTotal,
  paymentCallbackUrl,
  pendingPayment,
} from './checkout';
import {
  useCreateVerificationPaymentMutation,
  useDevVerifyPaymentMutation,
  useGetVerificationPricingQuery,
  useVerifyPaymentMutation,
  type VerificationPricing,
} from './paymentApi';

/** Step 7: verification payment (Vettly-fe/src/pages/worker/payment.tsx). */
export function PaymentScreen() {
  const theme = useAppTheme();
  const progress = useGetOnboardingProgressQuery(undefined, { refetchOnMountOrArgChange: true });
  const pricing = useGetVerificationPricingQuery(undefined, { refetchOnMountOrArgChange: true });
  const [createPayment, creation] = useCreateVerificationPaymentMutation();
  const [verifyPayment, verification] = useVerifyPaymentMutation();
  const [devVerifyPayment, devVerification] = useDevVerifyPaymentMutation();
  const [errors, setErrors] = useState<string[]>([]);
  const [reference, setReference] = useState<string | null>(null);

  useEffect(() => {
    void pendingPayment.get().then(setReference);
  }, []);

  if (progress.isLoading || pricing.isLoading) {
    return <ScreenState kind="loading" label="Loading verification details" />;
  }
  if (!progress.data || pricing.isError) {
    return (
      <ScreenState
        kind="error"
        title="We couldn’t load your verification details"
        onRetry={() => {
          void progress.refetch();
          void pricing.refetch();
        }}
      />
    );
  }

  const status = progress.data.paymentStatus;
  const pricingData = pricing.data;

  const pay = async (optionalCheckTypes: string[], expectedTotal: number) => {
    setErrors([]);
    try {
      const payment = await createPayment({
        provider: 'Paystack',
        idempotencyKey: Crypto.randomUUID(),
        callbackUrl: paymentCallbackUrl(),
        optionalCheckTypes,
      }).unwrap();

      // Never send the worker to pay an amount other than the one shown.
      if (Math.round(payment.amount * 100) !== Math.round(expectedTotal * 100)) {
        setErrors([
          `Payment amount mismatch. Vettly shows ${formatMoney(expectedTotal, payment.currency)}, but Paystack was prepared for ${formatMoney(payment.amount, payment.currency)}. Please contact support before paying.`,
        ]);
        return;
      }
      if (!payment.paymentUrl) {
        setErrors(['Paystack did not return a checkout link. Please try again.']);
        return;
      }
      await pendingPayment.set(payment.paymentReference);
      setReference(payment.paymentReference);
      router.push({ pathname: '/checkout', params: { url: payment.paymentUrl } });
    } catch (error) {
      setErrors(errorMessages(error, 'The payment could not be started.'));
    }
  };

  const checkStatus = async () => {
    setErrors([]);
    if (!reference) {
      void progress.refetch();
      return;
    }
    try {
      const payment = await verifyPayment(reference).unwrap();
      if (isFinalPaymentStatus(payment.status)) {
        await pendingPayment.clear();
        setReference(null);
      }
      void progress.refetch();
    } catch (error) {
      setErrors(errorMessages(error, 'We couldn’t check the payment status.'));
    }
  };

  const devVerify = async () => {
    if (!reference) return;
    setErrors([]);
    try {
      await devVerifyPayment(reference).unwrap();
      await pendingPayment.clear();
      setReference(null);
      void progress.refetch();
    } catch (error) {
      setErrors(errorMessages(error, 'Dev verify failed.'));
    }
  };

  if (status === 'Pending' || status === 'Processing' || status === 'RetryPending') {
    return (
      <FormScroll>
        <ErrorMessages messages={errors} />
        <SectionCard
          title="Payment pending"
          description="Your payment is being confirmed. This may take a moment."
          aside={
            <MaterialCommunityIcons name="clock-outline" size={28} color={theme.colors.warning} />
          }
        >
          {reference ? (
            <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
              Reference: {reference}
            </Text>
          ) : null}
          <Button
            mode="outlined"
            icon="refresh"
            onPress={checkStatus}
            loading={verification.isLoading || progress.isFetching}
            disabled={verification.isLoading || progress.isFetching}
          >
            Check payment status
          </Button>
          {pricingData ? (
            <Button
              mode="contained"
              onPress={async () => {
                await pendingPayment.clear();
                setReference(null);
                await pay([], payableTotal(pricingData, []));
              }}
              loading={creation.isLoading}
              disabled={creation.isLoading}
            >
              Make payment again
            </Button>
          ) : null}
          {/* Development builds only; the API also refuses it outside Development. It applies
            Paystack's current status like /verify does; it does not mark the payment paid. */}
          {__DEV__ && reference ? (
            <Button
              mode="text"
              compact
              onPress={devVerify}
              loading={devVerification.isLoading}
              disabled={devVerification.isLoading}
            >
              [Dev] Re-check with Paystack
            </Button>
          ) : null}
        </SectionCard>
      </FormScroll>
    );
  }

  if (status === 'Completed') {
    return (
      <FormScroll>
        <SectionCard
          title="Payment confirmed"
          description="Next, confirm your identity and submit your profile for verification review."
          aside={
            <MaterialCommunityIcons name="check-circle" size={28} color={theme.colors.success} />
          }
        >
          <Button mode="contained" onPress={() => router.replace('/verification-submit')}>
            Continue to identity check
          </Button>
        </SectionCard>
      </FormScroll>
    );
  }

  if (status === 'Refunded') {
    return (
      <FormScroll>
        <SectionCard
          title="Payment refunded"
          description="This payment was refunded. Contact support if you need to re-verify."
        />
      </FormScroll>
    );
  }

  // No payment yet, not required, failed or cancelled: all allow a fresh attempt.
  if (!pricing.data) {
    return (
      <FormScroll>
        <SectionCard
          title="No pricing configured"
          description="No verification fee is configured for your occupation yet. Please check back later."
        />
      </FormScroll>
    );
  }

  return (
    <PricingForm
      pricing={pricing.data}
      failed={status === 'Failed' || status === 'Cancelled'}
      errors={errors}
      busy={creation.isLoading}
      onPay={pay}
    />
  );
}

function PricingForm({
  pricing,
  failed,
  errors,
  busy,
  onPay,
}: {
  pricing: VerificationPricing;
  failed: boolean;
  errors: string[];
  busy: boolean;
  onPay: (optionalCheckTypes: string[], expectedTotal: number) => void;
}) {
  const theme = useAppTheme();
  const [chosen, setChosen] = useState<string[]>([]);
  // Pricing can change under a stale selection, so only checks still offered count.
  const optional = useMemo(() => {
    const offered = new Set(
      pricing.checks.filter((check) => !check.isRequired).map((check) => check.checkType),
    );
    return chosen.filter((checkType) => offered.has(checkType));
  }, [pricing, chosen]);
  const total = payableTotal(pricing, optional);

  return (
    <FormScroll>
      <ErrorMessages
        messages={
          failed && !errors.length
            ? ['Your last payment did not go through. You can try again.']
            : errors
        }
      />
      <SectionCard
        title={pricing.occupationName}
        description="Pay securely with Paystack. Your verification begins once payment is confirmed."
      >
        {pricing.checks.map((check) => {
          const included = check.isRequired || optional.includes(check.checkType);
          return (
            <View key={check.checkType} style={styles.checkRow}>
              <Checkbox.Item
                mode="android"
                position="leading"
                label={check.label}
                status={included ? 'checked' : 'unchecked'}
                disabled={check.isRequired}
                onPress={() =>
                  setChosen((current) =>
                    current.includes(check.checkType)
                      ? current.filter((item) => item !== check.checkType)
                      : [...current, check.checkType],
                  )
                }
                style={styles.checkbox}
                labelStyle={styles.checkLabel}
              />
              <View style={styles.price}>
                <Text variant="bodyMedium">{formatMoney(check.price, pricing.currency)}</Text>
                <StatusChip
                  label={check.isRequired ? 'Required' : 'Optional'}
                  tone={check.isRequired ? 'success' : 'neutral'}
                />
              </View>
            </View>
          );
        })}
        <Divider />
        <View style={styles.totalRow}>
          <Text variant="bodyMedium" style={{ color: theme.colors.onSurfaceVariant }}>
            Base fee
          </Text>
          <Text variant="bodyMedium">
            {formatMoney(pricing.baseVerificationFee, pricing.currency)}
          </Text>
        </View>
        <View style={styles.totalRow}>
          <Text variant="titleMedium">Total</Text>
          <Text variant="titleMedium">{formatMoney(total, pricing.currency)}</Text>
        </View>
        <Button
          mode="contained"
          onPress={() => onPay(optional, total)}
          loading={busy}
          disabled={busy}
        >
          {`Pay ${formatMoney(total, pricing.currency)}`}
        </Button>
        <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
          By paying you agree to Vettly&apos;s Terms &amp; Conditions and Refund Policy.
        </Text>
      </SectionCard>
    </FormScroll>
  );
}

const styles = StyleSheet.create({
  checkRow: { flexDirection: 'row', alignItems: 'center' },
  checkbox: { flex: 1, paddingHorizontal: 0 },
  checkLabel: { textAlign: 'left' },
  price: { alignItems: 'flex-end', gap: spacing(0.5) },
  totalRow: { flexDirection: 'row', justifyContent: 'space-between' },
});

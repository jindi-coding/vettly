import { type Href, router } from 'expo-router';
import { useState } from 'react';
import { ScrollView, StyleSheet, View } from 'react-native';
import { Button, Checkbox, Text } from 'react-native-paper';

import { errorMessages } from '@/api';
import { ErrorMessages } from '@/components/ErrorMessages';
import { FormScroll } from '@/components/FormScroll';
import { ScreenState } from '@/components/ScreenState';
import { SectionCard } from '@/components/SectionCard';
import { StatusChip } from '@/components/StatusChip';
import { toastShown } from '@/features/feedback/toastSlice';
import { useSubmitOnboardingMutation } from '@/features/onboarding/onboardingApi';
import {
  formatStatus,
  isVerificationPaymentCompleted,
} from '@/features/onboarding/onboardingProgress';
import type { WorkerOnboardingStep } from '@/features/onboarding/types';
import { useOnboardingSteps } from '@/features/onboarding/useOnboardingSteps';
import {
  useGetRequiredInformationQuery,
  useGetWorkerProfileQuery,
} from '@/features/profile/profileApi';
import { useAppDispatch } from '@/store';
import { spacing, useAppTheme } from '@/theme';
import { insetSurface } from '@/theme/surfaces';

import { IdentityCheckCard, type IdentityState } from './components/IdentityCheckCard';
import { isAcceptable, isDeceased, pickStatus } from './identityStatus';
import {
  VERIFICATION_CONSENT_TYPE,
  VERIFICATION_TERMS_VERSION,
  verificationTerms,
  verificationTermsClosing,
} from './terms';
import {
  useAcceptConsentMutation,
  useGetMyVerificationQuery,
  type VerifyIdentityResponse,
  type VerifySelfieResponse,
} from './verificationApi';

const CONTENT_STEPS = new Set<WorkerOnboardingStep>([
  'profile',
  'address',
  'occupations',
  'documents',
  'capability',
  'certifications',
]);

/**
 * Step 8: consent, ID and selfie checks, then submission for review
 * (Vettly-fe/src/pages/worker/verification-submit.tsx).
 */
export function VerificationSubmitScreen() {
  const theme = useAppTheme();
  const dispatch = useAppDispatch();
  const { progress, steps, isLoading, refetch } = useOnboardingSteps();
  const profile = useGetWorkerProfileQuery();
  const requiredInformation = useGetRequiredInformationQuery();
  const summary = useGetMyVerificationQuery(undefined, { refetchOnMountOrArgChange: true });
  const [acceptConsent, consent] = useAcceptConsentMutation();
  const [submitOnboarding, submission] = useSubmitOnboardingMutation();
  const [identityResult, setIdentityResult] = useState<VerifyIdentityResponse | null>(null);
  const [selfieResult, setSelfieResult] = useState<VerifySelfieResponse | null>(null);
  const [termsAccepted, setTermsAccepted] = useState(false);
  const [confirmed, setConfirmed] = useState(false);
  const [errors, setErrors] = useState<string[]>([]);

  // The ID field is prefilled once, on mount, so wait for both sources of the saved ID number.
  if (isLoading || summary.isLoading || profile.isLoading || requiredInformation.isLoading) {
    return <ScreenState kind="loading" label="Loading verification summary" />;
  }
  if (!progress.data) {
    return (
      <ScreenState
        kind="error"
        title="We couldn’t load your onboarding progress"
        onRetry={refetch}
      />
    );
  }

  const data = progress.data;
  const blocking = steps.filter(
    (step) => CONTENT_STEPS.has(step.step) && step.isRequired && !step.isCompleted,
  );
  const contentComplete = blocking.length === 0;
  const paymentComplete = isVerificationPaymentCompleted(data);
  const consentComplete = summary.data ? !summary.data.consentRequired : false;

  const identity: IdentityState = {
    saIdStatus: pickStatus(
      identityResult?.saIdStatus ?? identityResult?.status,
      summary.data?.saIdStatus ?? summary.data?.identityStatus,
    ),
    aliveDeathStatus: pickStatus(identityResult?.aliveDeathStatus, summary.data?.aliveDeathStatus),
    lifeStatus: identityResult?.lifeStatus ?? null,
    deceasedDate: identityResult?.deceasedDate ?? null,
    faceMatchStatus: pickStatus(
      selfieResult?.status,
      summary.data?.faceMatchStatus ?? summary.data?.selfieStatus,
    ),
  };
  const idReady = isAcceptable(identity.saIdStatus);
  const selfieReady = isAcceptable(identity.faceMatchStatus);
  const deceased = isDeceased(identity.lifeStatus);
  const canSubmit =
    consentComplete && contentComplete && paymentComplete && idReady && selfieReady && !deceased;
  const readiness = canSubmit
    ? 'Ready to submit'
    : deceased
      ? 'Verification blocked'
      : !consentComplete
        ? 'Consent required'
        : !contentComplete
          ? 'Requirements missing'
          : !paymentComplete
            ? 'Payment required'
            : !idReady
              ? 'ID verification required'
              : 'Selfie match required';

  const handleConsent = async () => {
    const subjectId = Number(summary.data?.subjectId ?? 0);
    if (!subjectId) {
      setErrors(['Your worker profile is not ready for verification consent.']);
      return;
    }
    try {
      await acceptConsent({
        subjectType: 'Worker',
        subjectId,
        verificationType: 'Identity',
        consentType: VERIFICATION_CONSENT_TYPE,
        termsVersion: VERIFICATION_TERMS_VERSION,
      }).unwrap();
      dispatch(
        toastShown({
          messages: [
            'Consent saved. You can now complete identity verification and submit your profile.',
          ],
          severity: 'info',
        }),
      );
    } catch {
      // The base query showed the error.
    }
  };

  const handleSubmit = async () => {
    if (!canSubmit || !confirmed || !termsAccepted) return;
    setErrors([]);
    try {
      const result = await submitOnboarding().unwrap();
      // Without a completed payment the API parks the profile as Draft and still returns 200.
      if (result.workerStatus !== 'PendingVerification') {
        setErrors([
          'Your profile was saved but not submitted. Make sure your verification payment is confirmed, then try again.',
        ]);
        return;
      }
      dispatch(
        toastShown({
          messages: ['Your profile was submitted for verification.'],
          severity: 'info',
        }),
      );
      router.replace('/verification-status');
    } catch (error) {
      setErrors(errorMessages(error, 'Your profile could not be submitted.'));
    }
  };

  return (
    <FormScroll>
      <ErrorMessages messages={errors} />
      <SectionCard
        title="Onboarding summary"
        description={`${data.completionPercentage}% complete · ${formatStatus(data.state)}`}
        aside={<StatusChip label={readiness} tone={canSubmit ? 'success' : 'warning'} />}
      />

      <SectionCard
        title="Content"
        description={
          contentComplete
            ? 'Profile, documents, capability and certificates are ready.'
            : 'Finish these sections before payment and ID verification.'
        }
      >
        {steps
          .filter((step) => CONTENT_STEPS.has(step.step))
          .map((step) => (
            <View key={step.step} style={[insetSurface(theme), styles.stepRow]}>
              <View style={styles.flex}>
                <Text variant="bodyMedium">{step.label}</Text>
                <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
                  {!step.isRequired
                    ? 'Not required'
                    : step.isCompleted
                      ? (step.statusLabel ?? 'Complete')
                      : step.missingReason}
                </Text>
              </View>
              <Button compact onPress={() => router.push(step.actionHref as Href)}>
                {step.isCompleted || !step.isRequired ? 'Edit' : 'Finish'}
              </Button>
            </View>
          ))}
      </SectionCard>

      {!paymentComplete ? (
        <SectionCard
          title="Payment required before submission"
          description="Complete your verification payment before confirming your identity and submitting your profile."
        >
          <Button mode="outlined" onPress={() => router.push('/payment')}>
            Complete payment
          </Button>
        </SectionCard>
      ) : null}

      {!consentComplete ? (
        <SectionCard
          title="Verification consent"
          description="Vettly uses your consent to start identity and document verification checks. Sensitive reports are not shown to normal users."
          aside={<StatusChip label="Consent required" tone="warning" />}
        >
          <Button
            mode="contained"
            icon="shield-check-outline"
            onPress={handleConsent}
            loading={consent.isLoading}
            disabled={consent.isLoading}
          >
            Accept and continue
          </Button>
        </SectionCard>
      ) : null}

      <IdentityCheckCard
        profileId={data.profileId}
        initialIdNumber={
          requiredInformation.data?.identityNumber || profile.data?.identityNumber || ''
        }
        state={identity}
        onIdentityResult={setIdentityResult}
        onSelfieResult={setSelfieResult}
        disabledReason={
          !paymentComplete
            ? 'Complete payment before confirming your identity.'
            : !consentComplete
              ? 'Accept verification consent before confirming your identity.'
              : null
        }
        onRefresh={() => {
          setIdentityResult(null);
          setSelfieResult(null);
          void summary.refetch();
        }}
        refreshing={summary.isFetching}
      />

      <SectionCard title="Terms & Conditions">
        <ScrollView style={[insetSurface(theme), styles.terms]} nestedScrollEnabled>
          <Text variant="titleSmall" style={styles.termsTitle}>
            Vettly Worker Verification Terms &amp; Conditions
          </Text>
          {verificationTerms.map((term) => (
            <Text
              key={term.title}
              variant="bodySmall"
              style={[styles.term, { color: theme.colors.onSurfaceVariant }]}
            >
              <Text variant="bodySmall" style={styles.bold}>
                {term.title}
              </Text>{' '}
              {term.body}
            </Text>
          ))}
          <Text
            variant="bodySmall"
            style={[
              styles.termsClosing,
              { color: theme.colors.onSurfaceVariant, borderColor: theme.colors.outlineVariant },
            ]}
          >
            {verificationTermsClosing}
          </Text>
        </ScrollView>
        <Checkbox.Item
          mode="android"
          position="leading"
          label="I have read and agree to Vettly's Terms & Conditions and Privacy Policy."
          status={termsAccepted ? 'checked' : 'unchecked'}
          onPress={() => setTermsAccepted((value) => !value)}
          disabled={submission.isLoading}
          style={styles.checkbox}
          labelStyle={styles.checkboxLabel}
        />
      </SectionCard>

      <SectionCard
        title="Confirm submission"
        description="Once submitted, your profile and documents move into verification review. You can follow the status from your checklist."
      >
        {deceased ? (
          <Text variant="bodyMedium" style={{ color: theme.colors.error }}>
            This ID number is recorded as deceased with Home Affairs. This profile cannot be
            submitted for verification.
          </Text>
        ) : !idReady ? (
          <Text variant="bodyMedium" style={{ color: theme.colors.warning }}>
            Verify your ID number before submitting your verification.
          </Text>
        ) : null}
        <Checkbox.Item
          mode="android"
          position="leading"
          label="I confirm that all information above is accurate and ready for verification."
          status={confirmed ? 'checked' : 'unchecked'}
          onPress={() => setConfirmed((value) => !value)}
          disabled={!canSubmit || submission.isLoading}
          style={styles.checkbox}
          labelStyle={styles.checkboxLabel}
        />
        <Button
          mode="contained"
          icon="send"
          onPress={handleSubmit}
          loading={submission.isLoading}
          disabled={!canSubmit || !confirmed || !termsAccepted || submission.isLoading}
        >
          Submit for verification
        </Button>
      </SectionCard>
    </FormScroll>
  );
}

const styles = StyleSheet.create({
  flex: { flex: 1 },
  stepRow: { flexDirection: 'row', alignItems: 'center', padding: spacing(1.5), gap: spacing(1) },
  terms: { maxHeight: 240, padding: spacing(1.5) },
  termsTitle: { marginBottom: spacing(1) },
  term: { marginBottom: spacing(1) },
  termsClosing: {
    borderTopWidth: StyleSheet.hairlineWidth,
    paddingTop: spacing(1),
    marginBottom: spacing(2),
    fontSize: 12,
  },
  bold: { fontWeight: '600' },
  checkbox: { paddingHorizontal: 0 },
  checkboxLabel: { textAlign: 'left' },
});

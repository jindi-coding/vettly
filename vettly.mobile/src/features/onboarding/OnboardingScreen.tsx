import MaterialCommunityIcons from '@expo/vector-icons/MaterialCommunityIcons';
import { type Href, router } from 'expo-router';
import { useState } from 'react';
import { RefreshControl, ScrollView, StyleSheet, View } from 'react-native';
import { Button, List, ProgressBar, Text } from 'react-native-paper';

import { ScreenState } from '@/components/ScreenState';
import { SectionCard } from '@/components/SectionCard';
import { StatusChip } from '@/components/StatusChip';
import { useGetCertificationsQuery } from '@/features/certifications/certificationsApi';
import { useGetWorkerDocumentsQuery } from '@/features/documents/documentsApi';
import { spacing, useAppTheme } from '@/theme';
import { alpha } from '@/theme/palettes';

import { missingRequirementHref } from './missingRequirements';
import {
  calculateOnboardingCompletionPercentage,
  formatStatus,
  hasSubmittedForVerification,
  isVerificationPaymentPending,
  normalizeOnboardingState,
} from './onboardingProgress';
import { requiresReplacement } from './reviewStatus';
import type { WorkerOnboardingStepProgress } from './types';
import { useOnboardingSteps } from './useOnboardingSteps';

const go = (href?: string) => router.push((href ?? '/onboarding') as Href);

/** The worker's home: the onboarding checklist (Vettly-fe/src/pages/worker/onboarding.tsx). */
export function OnboardingScreen() {
  const theme = useAppTheme();
  const { progress, requirements, steps, nextStep, notStarted, isLoading, refetch } =
    useOnboardingSteps();
  // Both 404 until a profile exists.
  const documents = useGetWorkerDocumentsQuery(undefined, { skip: notStarted });
  const certifications = useGetCertificationsQuery(undefined, { skip: notStarted });
  const [refreshing, setRefreshing] = useState(false);

  const refresh = async () => {
    setRefreshing(true);
    try {
      await Promise.all([
        refetch(),
        ...(notStarted ? [] : [documents.refetch(), certifications.refetch()]),
      ]);
    } finally {
      setRefreshing(false);
    }
  };

  if (isLoading) return <ScreenState kind="loading" label="Loading onboarding progress" />;

  if (notStarted) {
    return (
      <ScreenState
        kind="empty"
        title="Start your worker onboarding"
        description="Create your profile first, then Vettly will track each onboarding step from here."
        action={
          <Button mode="contained" onPress={() => router.push('/profile')}>
            Start profile
          </Button>
        }
      />
    );
  }

  if (!progress.data || !steps.length) {
    return (
      <ScreenState
        kind="error"
        title="Unable to load onboarding progress"
        onRetry={() => void refresh()}
      />
    );
  }

  const data = progress.data;
  const percent = calculateOnboardingCompletionPercentage(steps);
  const completed = steps.filter((step) => step.isCompleted).length;
  const statusLabel = isVerificationPaymentPending(data)
    ? 'Payment pending'
    : data.isDraft && !hasSubmittedForVerification(data)
      ? 'Draft'
      : 'Submitted';
  const replaceDocuments = (documents.data ?? []).some(requiresReplacement);
  const replaceCertifications = (certifications.data ?? []).some(requiresReplacement);
  const missingMandatory = requirements.data?.missingMandatory ?? [];

  return (
    <ScrollView
      style={{ backgroundColor: theme.colors.background }}
      contentContainerStyle={styles.content}
      contentInsetAdjustmentBehavior="automatic"
      refreshControl={<RefreshControl refreshing={refreshing} onRefresh={refresh} />}
    >
      <SectionCard
        title="Onboarding progress"
        description={`${completed} of ${steps.length} steps complete`}
        aside={
          <StatusChip label={formatStatus(normalizeOnboardingState(data.state))} tone="neutral" />
        }
      >
        <View style={styles.progressRow}>
          <Text variant="labelLarge">{percent}% complete</Text>
          <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
            {statusLabel}
          </Text>
        </View>
        <ProgressBar progress={percent / 100} accessibilityLabel={`${percent}% complete`} />
      </SectionCard>

      <SectionCard title="Next action">
        {nextStep ? (
          <>
            <Text variant="bodyMedium" style={{ color: theme.colors.onSurfaceVariant }}>
              {nextStep.missingReason}
            </Text>
            <Button mode="contained" onPress={() => go(nextStep.actionHref)}>
              {nextStep.actionLabel ?? `Continue ${nextStep.label}`}
            </Button>
          </>
        ) : (
          <Text variant="bodyMedium" style={{ color: theme.colors.onSurfaceVariant }}>
            Your onboarding checklist is complete.
          </Text>
        )}
      </SectionCard>

      {replaceDocuments || replaceCertifications ? (
        <SectionCard
          title="Re-upload required"
          description="Replace rejected or expired documents and certifications so your review can continue."
          style={{
            borderColor: theme.colors.error,
            backgroundColor: alpha(theme.colors.error, 0.06),
          }}
        >
          <View style={styles.buttonRow}>
            {replaceDocuments ? (
              <Button mode="outlined" onPress={() => router.push('/documents')}>
                Documents
              </Button>
            ) : null}
            {replaceCertifications ? (
              <Button mode="outlined" onPress={() => router.push('/certifications')}>
                Certifications
              </Button>
            ) : null}
          </View>
        </SectionCard>
      ) : null}

      {missingMandatory.length ? (
        <SectionCard
          title="Missing required information"
          description="Complete the following before you can submit for verification:"
          style={{
            borderColor: theme.colors.warning,
            backgroundColor: alpha(theme.colors.warning, 0.06),
          }}
        >
          {missingMandatory.map((item) => (
            <List.Item
              key={item}
              title={item}
              titleNumberOfLines={2}
              onPress={() => go(missingRequirementHref(item))}
              left={(props) => <List.Icon {...props} icon="alert-outline" />}
              right={(props) => <List.Icon {...props} icon="chevron-right" />}
              style={styles.requirement}
              accessibilityRole="link"
            />
          ))}
        </SectionCard>
      ) : null}

      <View style={styles.steps}>
        {steps.map((step, index) => (
          <StepRow
            key={step.step}
            step={step}
            index={index}
            active={nextStep?.step === step.step}
          />
        ))}
      </View>
    </ScrollView>
  );
}

function StepRow({
  step,
  index,
  active,
}: {
  step: WorkerOnboardingStepProgress;
  index: number;
  active: boolean;
}) {
  const theme = useAppTheme();
  // Steps the worker's occupations don't need (capability, certifications, payment) are
  // skipped: shown, but with nothing to open.
  const skipped = !step.isRequired;
  const icon = skipped
    ? 'skip-next-circle-outline'
    : step.isCompleted
      ? 'check-circle'
      : step.isLocked
        ? 'lock-outline'
        : active
          ? 'progress-clock'
          : 'circle-outline';
  const iconColor =
    step.isCompleted && !skipped
      ? theme.colors.success
      : active
        ? theme.colors.primary
        : theme.colors.onSurfaceVariant;
  const description = skipped
    ? `${step.statusLabel ?? 'Not required'} · skipped`
    : step.isCompleted
      ? (step.statusLabel ?? 'Complete')
      : step.isLocked
        ? step.lockReason
        : step.missingReason;

  return (
    <SectionCard
      style={[
        (step.isLocked || skipped) && styles.locked,
        active && { borderColor: theme.colors.primary, borderWidth: 2 },
        step.isCompleted && !skipped && { backgroundColor: alpha(theme.colors.success, 0.04) },
      ]}
    >
      <View style={styles.stepHeader}>
        <MaterialCommunityIcons
          name={icon}
          size={22}
          color={iconColor}
          accessibilityElementsHidden
        />
        <View style={styles.flex}>
          <Text variant="titleSmall">
            {index + 1}. {step.label}
          </Text>
          <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
            {description}
          </Text>
        </View>
      </View>
      {!step.isLocked && !skipped ? (
        <Button
          mode={active ? 'contained' : 'outlined'}
          compact
          onPress={() => go(step.actionHref)}
          style={styles.stepButton}
        >
          {step.isCompleted ? 'Review' : (step.actionLabel ?? `Continue ${step.label}`)}
        </Button>
      ) : null}
    </SectionCard>
  );
}

const styles = StyleSheet.create({
  flex: { flex: 1 },
  content: { padding: spacing(2), gap: spacing(2) },
  progressRow: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center' },
  buttonRow: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing(1) },
  requirement: { paddingHorizontal: 0, paddingVertical: 0 },
  steps: { gap: spacing(1.5) },
  stepHeader: { flexDirection: 'row', gap: spacing(1.5), alignItems: 'flex-start' },
  stepButton: { alignSelf: 'flex-start', marginLeft: spacing(4.5) },
  locked: { opacity: 0.6 },
});

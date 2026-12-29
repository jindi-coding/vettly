import { type Href, router } from 'expo-router';
import { RefreshControl, ScrollView, StyleSheet, View } from 'react-native';
import { Button, Text } from 'react-native-paper';

import { formatDate } from '@/components/DateField';
import { ScreenState } from '@/components/ScreenState';
import { SectionCard } from '@/components/SectionCard';
import { StatusChip, type StatusTone } from '@/components/StatusChip';
import { useGetCertificationsQuery } from '@/features/certifications/certificationsApi';
import { documentTypeLabels } from '@/features/documents/documentState';
import { useGetWorkerDocumentsQuery } from '@/features/documents/documentsApi';
import { formatStatus } from '@/features/onboarding/onboardingProgress';
import { requiresReplacement } from '@/features/onboarding/reviewStatus';
import { reviewStatusChip } from '@/features/onboarding/reviewStatusChip';
import type { OnboardingState } from '@/features/onboarding/types';
import { useOnboardingSteps } from '@/features/onboarding/useOnboardingSteps';
import { useGetWorkerProfileQuery } from '@/features/profile/profileApi';
import { spacing, useAppTheme } from '@/theme';
import { insetSurface } from '@/theme/surfaces';

import { statusChip } from './identityStatus';
import { requestLabel, sortTimeline } from './reviewTimeline';
import {
  useGetMyVerificationQuery,
  useGetVerificationRequestsQuery,
  type VerificationSummary,
} from './verificationApi';

const stateTone: Record<OnboardingState, StatusTone> = {
  Draft: 'neutral',
  ReadyForSubmission: 'info',
  SubmittedForVerification: 'info',
  Verified: 'success',
  Rejected: 'error',
  Suspended: 'error',
};

const stateMessage: Record<OnboardingState, string> = {
  Draft: 'Finish your onboarding checklist and submit your profile for review.',
  ReadyForSubmission: 'Your profile is ready. Submit it for verification to start the review.',
  SubmittedForVerification:
    'The Vettly verification team is reviewing your profile, documents and certifications.',
  Verified: 'Your profile is verified and visible to employers on Vettly.',
  Rejected: 'Your verification was not approved. Replace anything marked below and resubmit.',
  Suspended: 'Your profile is suspended. Contact Vettly support for help.',
};

/**
 * Step 9: where the review stands (the core of Vettly-fe/src/pages/worker/verification-status.tsx:
 * current status, next action, and the review state of each document and certificate), plus the
 * identity checks and review timeline from Vettly-fe/src/pages/worker/verification.tsx.
 */
export function VerificationStatusScreen() {
  const theme = useAppTheme();
  const { progress, nextStep, isLoading, refetch } = useOnboardingSteps();
  const documents = useGetWorkerDocumentsQuery(undefined, { refetchOnMountOrArgChange: true });
  const certifications = useGetCertificationsQuery(undefined, {
    refetchOnMountOrArgChange: true,
  });
  const profile = useGetWorkerProfileQuery();
  const summary = useGetMyVerificationQuery(undefined, { refetchOnMountOrArgChange: true });
  const requests = useGetVerificationRequestsQuery(undefined, { refetchOnMountOrArgChange: true });

  if (isLoading) return <ScreenState kind="loading" label="Loading verification status" />;
  if (!progress.data) {
    return (
      <ScreenState
        kind="error"
        title="We couldn’t load your verification status"
        onRetry={refetch}
      />
    );
  }

  const data = progress.data;
  const latestDocuments = (documents.data ?? []).filter((document) => document.isLatestAttempt);
  const latestCertifications = (certifications.data ?? []).filter(
    (certification) => certification.isLatestAttempt,
  );
  const needsReplacement =
    latestDocuments.some(requiresReplacement) || latestCertifications.some(requiresReplacement);

  return (
    <ScrollView
      style={{ backgroundColor: theme.colors.background }}
      contentContainerStyle={styles.content}
      contentInsetAdjustmentBehavior="automatic"
      refreshControl={
        <RefreshControl
          refreshing={progress.isFetching}
          onRefresh={() => {
            void refetch();
            void documents.refetch();
            void certifications.refetch();
            void summary.refetch();
            void requests.refetch();
          }}
        />
      }
    >
      <SectionCard
        title="Current verification status"
        description={stateMessage[data.state]}
        aside={<StatusChip label={formatStatus(data.state)} tone={stateTone[data.state]} />}
      >
        {data.verificationStatus ? (
          <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
            Review: {formatStatus(data.verificationStatus)}
          </Text>
        ) : null}
        {data.submittedAt ? (
          <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
            Submitted {formatDate(data.submittedAt)}
          </Text>
        ) : null}
      </SectionCard>

      {nextStep && nextStep.step !== 'reviewStatus' ? (
        <SectionCard title="Next action" description={nextStep.missingReason}>
          <Button mode="contained" onPress={() => router.push(nextStep.actionHref as Href)}>
            {nextStep.actionLabel ?? `Continue ${nextStep.label}`}
          </Button>
        </SectionCard>
      ) : null}

      <IdentityChecksCard
        summary={summary.data}
        hasSouthAfricanId={profile.data?.hasSouthAfricanId ?? true}
        locked={data.state === 'SubmittedForVerification' || data.state === 'Verified'}
        reviewed={data.state === 'Verified'}
      />

      {needsReplacement ? (
        <SectionCard
          title="Re-upload required"
          description="Replace rejected or expired items so your review can continue."
          style={{ borderColor: theme.colors.error }}
        >
          <View style={styles.row}>
            {latestDocuments.some(requiresReplacement) ? (
              <Button mode="outlined" onPress={() => router.push('/documents')}>
                Documents
              </Button>
            ) : null}
            {latestCertifications.some(requiresReplacement) ? (
              <Button mode="outlined" onPress={() => router.push('/certifications')}>
                Certifications
              </Button>
            ) : null}
          </View>
        </SectionCard>
      ) : null}

      <SectionCard title="Document and certificate review status">
        {latestDocuments.length === 0 && latestCertifications.length === 0 ? (
          <Text variant="bodyMedium" style={{ color: theme.colors.onSurfaceVariant }}>
            Nothing uploaded yet.
          </Text>
        ) : null}
        {latestDocuments.map((document) => {
          const chip = reviewStatusChip(document.status);
          return (
            <ReviewRow
              key={`document-${document.id}`}
              title={documentTypeLabels[document.documentType] ?? document.documentType}
              detail={document.rejectionReason || document.expiryNote || document.fileName}
              label={chip.label}
              tone={chip.tone}
            />
          );
        })}
        {latestCertifications.map((certification) => {
          const chip = reviewStatusChip(certification.status);
          return (
            <ReviewRow
              key={`certification-${certification.id}`}
              title={certification.certificateName || certification.fileName}
              detail={
                certification.rejectionReason || certification.expiryNote || certification.fileName
              }
              label={chip.label}
              tone={chip.tone}
            />
          );
        })}
      </SectionCard>

      <SectionCard title="Review timeline">
        {sortTimeline(requests.data?.requests ?? []).map((request) => {
          const chip = statusChip(request.status);
          return (
            <ReviewRow
              key={`request-${request.id}`}
              title={requestLabel(request)}
              detail={formatDate(request.completedAt ?? request.requestedAt)}
              label={
                request.isManualReview && chip.tone !== 'success' ? 'Manual review' : chip.label
              }
              tone={chip.tone}
            />
          );
        })}
        {!requests.data?.requests.length ? (
          <Text variant="bodyMedium" style={{ color: theme.colors.onSurfaceVariant }}>
            {requests.isError
              ? 'The review timeline couldn’t be loaded.'
              : 'No review activity yet.'}
          </Text>
        ) : null}
      </SectionCard>
    </ScrollView>
  );
}

/** The identity part of the web's worker verification hub: one row per identity check. */
function IdentityChecksCard({
  summary,
  hasSouthAfricanId,
  locked,
  reviewed,
}: {
  summary: VerificationSummary | undefined;
  hasSouthAfricanId: boolean;
  locked: boolean;
  reviewed: boolean;
}) {
  const lockedLabel = reviewed ? 'Reviewed' : 'Submitted';
  const checks = hasSouthAfricanId
    ? [
        {
          key: 'sa-id',
          label: 'SA ID verification',
          status: summary?.saIdStatus ?? summary?.identityStatus,
        },
        { key: 'alive-death', label: 'Alive/death status', status: summary?.aliveDeathStatus },
        {
          key: 'face-match',
          label: 'Face match',
          status: summary?.faceMatchStatus ?? summary?.selfieStatus,
        },
      ]
    : [
        {
          key: 'manual-review',
          label: 'Manual review',
          status: summary?.identityStatus,
          detail: summary?.rejectionReason,
        },
      ];

  return (
    <SectionCard
      title={hasSouthAfricanId ? 'SA ID and selfie verification' : 'Passport verification'}
      description={
        hasSouthAfricanId
          ? 'SA ID, alive/death, and face match are tracked as one identity workflow.'
          : 'Your passport and identity details are checked in a manual Vettly review.'
      }
      aside={
        locked ? <StatusChip label={lockedLabel} tone={reviewed ? 'success' : 'info'} /> : null
      }
    >
      {checks.map((check) => {
        const chip = statusChip(check.status);
        return (
          <ReviewRow
            key={check.key}
            title={check.label}
            detail={'detail' in check ? (check.detail ?? '') : ''}
            label={locked && chip.tone === 'neutral' ? lockedLabel : chip.label}
            tone={chip.tone}
          />
        );
      })}
      {!locked && hasSouthAfricanId ? (
        <Button
          mode="contained"
          icon="shield-check-outline"
          onPress={() => router.push('/verification-submit')}
        >
          {summary?.consentRequired ? 'Continue to submit verification' : 'Open ID checks'}
        </Button>
      ) : null}
    </SectionCard>
  );
}

function ReviewRow({
  title,
  detail,
  label,
  tone,
}: {
  title: string;
  detail: string;
  label: string;
  tone: StatusTone;
}) {
  const theme = useAppTheme();
  return (
    <View style={[insetSurface(theme), styles.reviewRow]}>
      <View style={styles.flex}>
        <Text variant="bodyMedium">{title}</Text>
        {detail ? (
          <Text
            variant="bodySmall"
            numberOfLines={2}
            style={{ color: theme.colors.onSurfaceVariant }}
          >
            {detail}
          </Text>
        ) : null}
      </View>
      <StatusChip label={label} tone={tone} />
    </View>
  );
}

const styles = StyleSheet.create({
  flex: { flex: 1 },
  content: { padding: spacing(2), gap: spacing(2) },
  row: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing(1) },
  reviewRow: {
    flexDirection: 'row',
    alignItems: 'center',
    padding: spacing(1.5),
    gap: spacing(1),
  },
});

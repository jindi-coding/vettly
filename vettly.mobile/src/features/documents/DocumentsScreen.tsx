import { useMemo, useState } from 'react';
import { Alert, Linking, StyleSheet, View } from 'react-native';
import { Button, IconButton, ProgressBar, Text } from 'react-native-paper';

import { errorMessages } from '@/api';
import { DateField, formatDate, toDateOnly } from '@/components/DateField';
import { FormScroll } from '@/components/FormScroll';
import { ScreenState } from '@/components/ScreenState';
import { SectionCard } from '@/components/SectionCard';
import { StatusChip } from '@/components/StatusChip';
import { toastShown } from '@/features/feedback/toastSlice';
import { requiresReplacement } from '@/features/onboarding/reviewStatus';
import { useContinueAfter } from '@/features/onboarding/useOnboardingSteps';
import { reviewStatusChip } from '@/features/onboarding/reviewStatusChip';
import { formatFileSize, putFileToBlob, type PickedFile } from '@/features/uploads/blobUpload';
import { UploadPanel } from '@/features/uploads/UploadPanel';
import { useAppDispatch } from '@/store';
import { spacing, useAppTheme } from '@/theme';
import { insetSurface } from '@/theme/surfaces';

import {
  useCompleteDocumentUploadMutation,
  useDeleteWorkerDocumentMutation,
  useGetDocumentRequirementsQuery,
  useGetWorkerDocumentsQuery,
  useLazyGetDocumentDownloadUrlQuery,
  useRequestDocumentUploadUrlMutation,
  type DocumentRequirement,
  type WorkerDocument,
} from './documentsApi';
import {
  attemptsByType,
  defaultExpiryDate,
  documentProgress,
  documentTypeLabels,
  latestAttempt,
} from './documentState';

/** Step 4: verification documents (Vettly-fe/src/pages/worker/documents.tsx). */
export function DocumentsScreen() {
  const theme = useAppTheme();
  const documents = useGetWorkerDocumentsQuery(undefined, { refetchOnMountOrArgChange: true });
  const requirements = useGetDocumentRequirementsQuery(undefined, {
    refetchOnMountOrArgChange: true,
  });
  const attempts = useMemo(() => attemptsByType(documents.data ?? []), [documents.data]);
  const next = useContinueAfter('documents');

  if (documents.isLoading || requirements.isLoading) {
    return <ScreenState kind="loading" label="Loading documents" />;
  }
  if (!documents.data || !requirements.data) {
    return (
      <ScreenState
        kind="error"
        title="We couldn’t load your documents"
        onRetry={() => {
          void documents.refetch();
          void requirements.refetch();
        }}
      />
    );
  }

  const progress = documentProgress(requirements.data, documents.data);
  const missing = progress.required - progress.done;

  return (
    <FormScroll>
      <SectionCard
        title="Your documents"
        description="Upload clear copies of each required verification document."
      >
        <View style={styles.row}>
          <Text variant="labelLarge">{progress.percent}% complete</Text>
          <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
            {progress.done} of {progress.required} required uploaded
          </Text>
        </View>
        <ProgressBar progress={progress.percent / 100} />
        <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
          {missing > 0
            ? `${missing} required document${missing === 1 ? '' : 's'} still missing.`
            : 'All required documents have been uploaded.'}
        </Text>
      </SectionCard>

      {requirements.data.map((requirement) => (
        <RequirementCard
          key={requirement.documentType}
          requirement={requirement}
          attempts={attempts.get(requirement.documentType) ?? []}
        />
      ))}

      <Button mode="contained" onPress={next.go} disabled={!progress.complete}>
        {next.label}
      </Button>
    </FormScroll>
  );
}

function RequirementCard({
  requirement,
  attempts,
}: {
  requirement: DocumentRequirement;
  attempts: WorkerDocument[];
}) {
  const theme = useAppTheme();
  const dispatch = useAppDispatch();
  const [requestUploadUrl] = useRequestDocumentUploadUrlMutation();
  const [completeUpload] = useCompleteDocumentUploadMutation();
  const [deleteDocument, deletion] = useDeleteWorkerDocumentMutation();
  const [getDownloadUrl, download] = useLazyGetDocumentDownloadUrlQuery();
  const [expiresAt, setExpiresAt] = useState(() => toDateOnly(defaultExpiryDate()));

  const title = requirement.name || documentTypeLabels[requirement.documentType];
  const latest = latestAttempt(attempts);
  const replace = requiresReplacement(latest);
  const history = attempts.filter((attempt) => attempt.id !== latest?.id);
  const status = latest
    ? replace
      ? { label: 'Action required', tone: 'error' as const }
      : reviewStatusChip(latest.status)
    : { label: 'Missing', tone: 'neutral' as const };
  const tomorrow = new Date();
  tomorrow.setDate(tomorrow.getDate() + 1);

  const upload = async (file: PickedFile, onProgress: (percent: number) => void) => {
    let documentId: number;
    let uploadUrl: string;
    try {
      ({ documentId, uploadUrl } = await requestUploadUrl({
        documentType: requirement.documentType,
        expiresAt,
        fileName: file.name,
        contentType: file.mimeType,
        fileSize: file.size,
      }).unwrap());
    } catch (error) {
      throw new Error(errorMessages(error, 'The upload could not be started.').join(' '));
    }
    await putFileToBlob(file, uploadUrl, onProgress);
    try {
      await completeUpload(documentId).unwrap();
    } catch (error) {
      throw new Error(
        errorMessages(error, 'The upload could not be confirmed. Please try again.').join(' '),
      );
    }
    dispatch(toastShown({ messages: [`${title} was submitted for review.`], severity: 'info' }));
  };

  const confirmDelete = (document: WorkerDocument) =>
    Alert.alert(`Delete ${title}?`, 'This cannot be undone.', [
      { text: 'Cancel', style: 'cancel' },
      {
        text: 'Delete',
        style: 'destructive',
        onPress: () => {
          deleteDocument(document.id)
            .unwrap()
            .then(() =>
              dispatch(
                toastShown({
                  messages: [`${title} was removed.`],
                  severity: 'info',
                }),
              ),
            )
            .catch(() => undefined);
        },
      },
    ]);

  const view = async (document: WorkerDocument) => {
    try {
      const { downloadUrl } = await getDownloadUrl(document.id).unwrap();
      await Linking.openURL(downloadUrl);
    } catch {
      // The base query already showed why.
    }
  };

  return (
    <SectionCard
      title={title}
      description={
        requirement.description ||
        (requirement.isRequired ? 'Required for verification.' : 'Optional supporting document.')
      }
      aside={<StatusChip label={status.label} tone={status.tone} />}
    >
      <StatusChip
        label={requirement.isRequired ? 'Required' : 'Optional'}
        tone={requirement.isRequired ? 'error' : 'neutral'}
      />

      {latest ? (
        <View style={[insetSurface(theme), styles.attempt]}>
          <View style={styles.row}>
            <View style={styles.flex}>
              <Text variant="bodyMedium" numberOfLines={1}>
                {latest.fileName}
              </Text>
              <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
                {formatFileSize(latest.size)} · submitted {formatDate(latest.submittedAt)}
              </Text>
              <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
                Expires: {formatDate(latest.expiresAt)}
              </Text>
            </View>
            <IconButton
              icon="eye-outline"
              onPress={() => view(latest)}
              disabled={download.isFetching}
              accessibilityLabel={`View ${title}`}
            />
            <IconButton
              icon="trash-can-outline"
              iconColor={theme.colors.error}
              onPress={() => confirmDelete(latest)}
              disabled={deletion.isLoading}
              accessibilityLabel={`Delete ${title}`}
            />
          </View>
          {latest.rejectionReason ? (
            <Text variant="bodySmall" style={{ color: theme.colors.error }}>
              Rejected: {latest.rejectionReason}
            </Text>
          ) : null}
          {latest.expiryNote ? (
            <Text variant="bodySmall" style={{ color: theme.colors.warning }}>
              Expired: {latest.expiryNote}
            </Text>
          ) : null}
          {replace ? (
            <Text variant="bodySmall" style={{ color: theme.colors.error }}>
              Upload a replacement for this document so review can continue.
            </Text>
          ) : null}
        </View>
      ) : null}

      {!latest || replace ? (
        <UploadPanel
          label={title}
          allowedTypes={requirement.allowedContentTypes}
          maxBytes={requirement.maxFileSizeBytes}
          upload={upload}
        >
          <DateField
            label="Expiry date"
            value={expiresAt}
            onChange={setExpiresAt}
            minimumDate={tomorrow}
          />
        </UploadPanel>
      ) : null}

      {history.length ? (
        <View style={styles.history}>
          <Text variant="labelMedium" style={{ color: theme.colors.onSurfaceVariant }}>
            PREVIOUS ATTEMPTS
          </Text>
          {history.map((attempt) => {
            const chip = reviewStatusChip(attempt.status);
            return (
              <View key={attempt.id} style={styles.row}>
                <Text
                  variant="bodySmall"
                  numberOfLines={1}
                  style={[styles.flex, { color: theme.colors.onSurfaceVariant }]}
                >
                  {attempt.fileName} · {formatDate(attempt.submittedAt)}
                </Text>
                <StatusChip label={chip.label} tone={chip.tone} />
              </View>
            );
          })}
        </View>
      ) : null}
    </SectionCard>
  );
}

const styles = StyleSheet.create({
  flex: { flex: 1 },
  row: { flexDirection: 'row', alignItems: 'center', gap: spacing(1) },
  attempt: { padding: spacing(1.5), gap: spacing(0.5) },
  history: { gap: spacing(0.75) },
});

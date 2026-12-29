import { router } from 'expo-router';
import { useState } from 'react';
import { Alert, Linking, StyleSheet, View } from 'react-native';
import { Button, List, Text, TextInput } from 'react-native-paper';

import { errorMessages } from '@/api';
import { DateField, formatDate, toDateOnly } from '@/components/DateField';
import { FormScroll } from '@/components/FormScroll';
import { ScreenState } from '@/components/ScreenState';
import { SectionCard } from '@/components/SectionCard';
import { StatusChip, type StatusTone } from '@/components/StatusChip';
import { toastShown } from '@/features/feedback/toastSlice';
import { useGetWorkerRequirementsQuery } from '@/features/onboarding/onboardingApi';
import { getRequirementCertificationDocuments } from '@/features/onboarding/certificationRequirements';
import type { CertificationType, RequirementLevel } from '@/features/onboarding/types';
import { useContinueAfter } from '@/features/onboarding/useOnboardingSteps';
import {
  useGetOccupationsQuery,
  useGetWorkerOccupationsQuery,
} from '@/features/occupations/occupationsApi';
import { toOccupationSlug } from '@/features/occupations/selection';
import {
  DEFAULT_ALLOWED_TYPES,
  putFileToBlob,
  type PickedFile,
} from '@/features/uploads/blobUpload';
import { UploadPanel } from '@/features/uploads/UploadPanel';
import { useAppDispatch } from '@/store';
import { spacing, useAppTheme } from '@/theme';
import { insetSurface } from '@/theme/surfaces';

import {
  useCompleteCertificationUploadMutation,
  useDeleteCertificationMutation,
  useLazyGetCertificationDownloadUrlQuery,
  useRequestCertificationUploadUrlMutation,
} from './certificationsApi';

const levelTone: Record<RequirementLevel, StatusTone> = {
  Required: 'error',
  Recommended: 'info',
  Optional: 'neutral',
};

const uploadedTone = (status: string | null): StatusTone =>
  status === 'Verified'
    ? 'success'
    : status === 'Rejected'
      ? 'error'
      : status === 'Expired'
        ? 'warning'
        : 'info';

const statusLegend: { label: string; tone: StatusTone }[] = [
  { label: 'Uploaded — awaiting review', tone: 'info' },
  { label: 'Verified', tone: 'success' },
  { label: 'Rejected', tone: 'error' },
  { label: 'Expired', tone: 'warning' },
];

/** Step 6: occupation certifications (Vettly-fe/src/pages/worker/certifications.tsx). */
export function CertificationsScreen() {
  const requirements = useGetWorkerRequirementsQuery(undefined, {
    refetchOnMountOrArgChange: true,
  });
  const selection = useGetWorkerOccupationsQuery();
  const occupations = useGetOccupationsQuery();
  const next = useContinueAfter('certifications');

  if (requirements.isLoading || selection.isLoading || occupations.isLoading) {
    return <ScreenState kind="loading" label="Loading certifications" />;
  }
  if (!requirements.data) {
    return (
      <ScreenState
        kind="error"
        title="We couldn’t load your certifications"
        onRetry={() => void requirements.refetch()}
      />
    );
  }

  const selectedIds = new Set(selection.data?.occupationIds ?? []);
  const selected = (occupations.data ?? []).filter((occupation) => selectedIds.has(occupation.id));
  const slugById = new Map(
    selected.map((occupation) => [occupation.id, toOccupationSlug(occupation.name)]),
  );
  const fallbackSlug = selected[0] ? toOccupationSlug(selected[0].name) : 'worker-shared';
  const slugFor = (type: CertificationType) =>
    (type.occupationId && slugById.get(type.occupationId)) || fallbackSlug;

  const types = getRequirementCertificationDocuments(requirements.data);
  const levels: RequirementLevel[] = ['Required', 'Recommended', 'Optional'];
  // Nothing required means the hub skips this step; Continue stays open.
  const canContinue = types
    .filter((type) => type.requirementLevel === 'Required')
    .every((type) => type.isUploaded);

  return (
    <FormScroll>
      <SectionCard
        title="Your certifications"
        description="Verified certifications increase your trust score and employer confidence."
      >
        <View style={styles.legend}>
          {statusLegend.map(({ label, tone }) => (
            <StatusChip key={label} label={label} tone={tone} />
          ))}
        </View>
        <Button mode="outlined" compact onPress={() => router.push('/capability')}>
          View capability profile
        </Button>
      </SectionCard>

      {types.length === 0 ? (
        <SectionCard
          title="No certifications required"
          description="Your selected occupations don't require any certifications. You can go on to submit your profile for verification."
        />
      ) : (
        levels.map((level) => {
          const items = types.filter((type) => type.requirementLevel === level);
          if (!items.length) return null;
          return (
            <LevelSection
              key={level}
              level={level}
              items={items}
              slugFor={slugFor}
              // Optional ones start closed, so the required uploads come first.
              defaultOpen={level !== 'Optional'}
            />
          );
        })
      )}

      <Button mode="contained" onPress={next.go} disabled={!canContinue}>
        {next.label}
      </Button>
    </FormScroll>
  );
}

/** One requirement level's certifications, collapsible (Vettly-fe GeneralCertificationSection). */
function LevelSection({
  level,
  items,
  slugFor,
  defaultOpen,
}: {
  level: RequirementLevel;
  items: CertificationType[];
  slugFor: (type: CertificationType) => string;
  defaultOpen: boolean;
}) {
  const theme = useAppTheme();
  const [open, setOpen] = useState(defaultOpen);
  const uploaded = items.filter((type) => type.isUploaded).length;

  return (
    <View style={styles.level}>
      <List.Item
        title={`${level} certifications`}
        description={`${uploaded} of ${items.length} uploaded`}
        right={(props) => <List.Icon {...props} icon={open ? 'chevron-up' : 'chevron-down'} />}
        onPress={() => setOpen((value) => !value)}
        style={styles.levelToggle}
        titleStyle={theme.fonts.titleMedium}
        accessibilityState={{ expanded: open }}
      />
      {open
        ? items.map((type) => (
            <CertificationCard key={type.code} type={type} occupationSlug={slugFor(type)} />
          ))
        : null}
    </View>
  );
}

function CertificationCard({
  type,
  occupationSlug,
}: {
  type: CertificationType;
  occupationSlug: string;
}) {
  const theme = useAppTheme();
  const dispatch = useAppDispatch();
  const [requestUploadUrl] = useRequestCertificationUploadUrlMutation();
  const [completeUpload] = useCompleteCertificationUploadMutation();
  const [deleteCertification, deletion] = useDeleteCertificationMutation();
  const [getDownloadUrl, download] = useLazyGetCertificationDownloadUrlQuery();
  const [certificateNumber, setCertificateNumber] = useState('');
  const [expiryDate, setExpiryDate] = useState(() => {
    const date = new Date();
    date.setFullYear(date.getFullYear() + 1);
    return toDateOnly(date);
  });

  const certificationId = type.uploadedCertificationId;
  const acceptedTypes = type.acceptedFileTypes
    .split(',')
    .map((item) => item.trim())
    .filter((item) => DEFAULT_ALLOWED_TYPES.includes(item));

  const upload = async (file: PickedFile, onProgress: (percent: number) => void) => {
    let documentId: number;
    let uploadUrl: string;
    try {
      ({ documentId, uploadUrl } = await requestUploadUrl({
        certificationTypeKey: type.code,
        occupationSlug,
        ...(type.requiresCertificateNumber && certificateNumber.trim()
          ? { certificateNumber: certificateNumber.trim() }
          : {}),
        ...(type.requiresExpiryDate ? { expiryDate } : {}),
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
    dispatch(toastShown({ messages: [`${type.name} uploaded for review.`], severity: 'info' }));
  };

  const remove = (id: number) =>
    Alert.alert(`Remove ${type.name}?`, 'You can upload it again afterwards.', [
      { text: 'Cancel', style: 'cancel' },
      {
        text: 'Remove',
        style: 'destructive',
        onPress: () => {
          deleteCertification(id)
            .unwrap()
            .then(() =>
              dispatch(
                toastShown({
                  messages: ['Certification removed.'],
                  severity: 'info',
                }),
              ),
            )
            .catch(() => undefined);
        },
      },
    ]);

  const view = async (id: number) => {
    try {
      const { downloadUrl } = await getDownloadUrl(id).unwrap();
      await Linking.openURL(downloadUrl);
    } catch {
      // The base query already showed why.
    }
  };

  return (
    <SectionCard
      title={type.name}
      description={type.description ?? undefined}
      aside={
        <Text variant="labelMedium" style={{ color: theme.colors.onSurfaceVariant }}>
          +{type.trustWeightPercent}%
        </Text>
      }
    >
      <View style={styles.chips}>
        <StatusChip label={type.requirementLevel} tone={levelTone[type.requirementLevel]} />
        {type.isUploaded ? (
          <StatusChip
            label={type.uploadedStatus ?? 'Uploaded'}
            tone={uploadedTone(type.uploadedStatus)}
          />
        ) : null}
      </View>

      {type.isUploaded ? (
        <View style={[insetSurface(theme), styles.uploaded]}>
          <Text variant="bodySmall" style={[styles.flex, { color: theme.colors.onSurfaceVariant }]}>
            {type.uploadedAt ? `Uploaded ${formatDate(type.uploadedAt)}` : 'Uploaded'}
          </Text>
          {certificationId ? (
            <>
              <Button compact onPress={() => view(certificationId)} disabled={download.isFetching}>
                View
              </Button>
              <Button
                compact
                textColor={theme.colors.error}
                onPress={() => remove(certificationId)}
                disabled={deletion.isLoading}
              >
                Remove
              </Button>
            </>
          ) : null}
        </View>
      ) : (
        <UploadPanel
          label={type.name}
          allowedTypes={acceptedTypes.length ? acceptedTypes : DEFAULT_ALLOWED_TYPES}
          upload={upload}
        >
          {type.requiresCertificateNumber ? (
            <TextInput
              mode="outlined"
              label="Certificate number"
              value={certificateNumber}
              onChangeText={setCertificateNumber}
              style={{ backgroundColor: theme.colors.surface }}
            />
          ) : null}
          {type.requiresExpiryDate ? (
            <DateField label="Expiry date" value={expiryDate} onChange={setExpiryDate} />
          ) : null}
        </UploadPanel>
      )}
    </SectionCard>
  );
}

const styles = StyleSheet.create({
  flex: { flex: 1 },
  level: { gap: spacing(1.5) },
  levelToggle: { paddingHorizontal: 0, paddingVertical: 0 },
  legend: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing(1) },
  chips: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing(1) },
  uploaded: {
    flexDirection: 'row',
    alignItems: 'center',
    paddingHorizontal: spacing(1.5),
    paddingVertical: spacing(0.5),
  },
});

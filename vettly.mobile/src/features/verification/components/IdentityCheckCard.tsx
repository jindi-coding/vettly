import { Image } from 'expo-image';
import { useState } from 'react';
import { StyleSheet, View } from 'react-native';
import { Button, HelperText, Icon, Text, TextInput } from 'react-native-paper';

import { errorMessages } from '@/api';
import { formatDate } from '@/components/DateField';
import { ErrorMessages } from '@/components/ErrorMessages';
import { SectionCard } from '@/components/SectionCard';
import { StatusChip } from '@/components/StatusChip';
import { spacing, useAppTheme } from '@/theme';
import { insetSurface } from '@/theme/surfaces';

import {
  checkDescription,
  identityMessage,
  isAcceptable,
  isDeceased,
  isProcessing,
  maskIdNumber,
  selfieMessage,
  statusChip,
  type IdentityCheckKey,
} from '../identityStatus';
import type { Selfie } from '../selfie';
import {
  useVerifyIdentityMutation,
  useVerifySelfieMutation,
  type VerifyIdentityResponse,
  type VerifySelfieResponse,
} from '../verificationApi';
import { SelfieCameraModal } from './SelfieCameraModal';

export interface IdentityState {
  saIdStatus: string | null;
  aliveDeathStatus: string | null;
  lifeStatus: string | null;
  deceasedDate: string | null;
  faceMatchStatus: string | null;
}

type Props = {
  profileId: number;
  initialIdNumber: string;
  state: IdentityState;
  onIdentityResult: (result: VerifyIdentityResponse) => void;
  onSelfieResult: (result: VerifySelfieResponse) => void;
  disabledReason: string | null;
  onRefresh: () => void;
  refreshing: boolean;
};

/**
 * South African ID check, then a selfie matched against the ID photo
 * (Vettly-fe WorkerIdentityVerificationForm, with the front camera replacing the webcam modal).
 */
export function IdentityCheckCard({
  profileId,
  initialIdNumber,
  state,
  onIdentityResult,
  onSelfieResult,
  disabledReason,
  onRefresh,
  refreshing,
}: Props) {
  const theme = useAppTheme();
  const [verifyIdentity, identity] = useVerifyIdentityMutation();
  const [verifySelfie, selfie] = useVerifySelfieMutation();
  const [idNumber, setIdNumber] = useState(initialIdNumber);
  const [submittedId, setSubmittedId] = useState<string | null>(null);
  const [cameraOpen, setCameraOpen] = useState(false);
  const [captured, setCaptured] = useState<Selfie | null>(null);
  const [errors, setErrors] = useState<string[]>([]);
  const [message, setMessage] = useState('');
  const [cached, setCached] = useState<Partial<Record<IdentityCheckKey, boolean>>>({});

  const idPassed = isAcceptable(state.saIdStatus);
  const selfieVerified = isAcceptable(state.faceMatchStatus);
  const deceased = isDeceased(state.lifeStatus);
  const aliveDeathProcessing = isProcessing(state.aliveDeathStatus);
  const processing = isProcessing(state.saIdStatus) || isProcessing(state.faceMatchStatus);
  const working = identity.isLoading || selfie.isLoading;
  const disabled = Boolean(disabledReason) || working || processing;
  const idValid = /^\d{13}$/.test(idNumber.trim());
  const recorded = state.deceasedDate ? ` (recorded ${formatDate(state.deceasedDate)})` : '';

  const checkId = async () => {
    setErrors([]);
    try {
      const result = await verifyIdentity({ profileId, idNumber: idNumber.trim() }).unwrap();
      setSubmittedId(idNumber.trim());
      setMessage(identityMessage(result));
      setCached((value) => ({
        ...value,
        'sa-id': result.usedCachedSaIdResult,
        'alive-death': result.usedCachedAliveDeathResult,
      }));
      onIdentityResult(result);
    } catch (error) {
      setErrors(errorMessages(error, 'We couldn’t check your ID.'));
    }
  };

  const matchSelfie = async () => {
    if (!captured) return;
    setErrors([]);
    try {
      const result = await verifySelfie({ profileId, selfieBase64: captured.dataUri }).unwrap();
      setMessage(selfieMessage(result));
      setCached((value) => ({ ...value, 'face-match': result.usedCachedResult }));
      onSelfieResult(result);
    } catch (error) {
      setErrors(errorMessages(error, 'We couldn’t match your selfie.'));
    }
  };

  const checks: { key: IdentityCheckKey; label: string; status: string | null }[] = [
    { key: 'sa-id', label: 'ID verified', status: state.saIdStatus },
    ...(idPassed
      ? [
          {
            key: 'alive-death' as const,
            label: 'Alive/death status',
            status: state.aliveDeathStatus,
          },
          { key: 'face-match' as const, label: 'Selfie matched', status: state.faceMatchStatus },
        ]
      : []),
  ];

  return (
    <SectionCard
      title="South African ID check"
      description="Verify the saved 13-digit South African ID number."
      aside={
        state.saIdStatus ? (
          <StatusChip
            label={idPassed ? 'ID verified' : statusChip(state.saIdStatus).label}
            tone={statusChip(state.saIdStatus).tone}
          />
        ) : null
      }
    >
      <ErrorMessages messages={errors} />

      {!idPassed ? (
        <View>
          <TextInput
            mode="outlined"
            label="South African ID number"
            keyboardType="number-pad"
            autoComplete="off"
            maxLength={13}
            value={idNumber}
            onChangeText={(text) => setIdNumber(text.replace(/\D/g, ''))}
            disabled={disabled}
            style={{ backgroundColor: theme.colors.surface }}
          />
          <HelperText type="error" visible={idNumber.length > 0 && !idValid}>
            ID number must be exactly 13 digits.
          </HelperText>
          <Button
            mode="contained"
            icon="shield-check-outline"
            onPress={checkId}
            loading={identity.isLoading}
            disabled={disabled || !idValid}
          >
            {identity.isLoading ? 'Checking' : 'Check ID'}
          </Button>
        </View>
      ) : null}

      {disabledReason ? (
        <Text variant="bodyMedium" style={{ color: theme.colors.onSurfaceVariant }}>
          {disabledReason}
        </Text>
      ) : null}

      {processing ? (
        <View style={styles.row}>
          <Text variant="bodySmall" style={[styles.flex, { color: theme.colors.onSurfaceVariant }]}>
            Your ID or selfie verification is still processing. Refresh the status before retrying.
          </Text>
          <Button
            compact
            mode="outlined"
            icon="refresh"
            onPress={onRefresh}
            loading={refreshing}
            disabled={refreshing}
          >
            {refreshing ? 'Refreshing' : 'Refresh status'}
          </Button>
        </View>
      ) : null}

      {submittedId ? (
        <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
          Submitted ID: {maskIdNumber(submittedId)}
        </Text>
      ) : null}

      {checks.map((check) => {
        const chip =
          check.key === 'alive-death' && deceased
            ? { label: 'Deceased', tone: 'error' as const }
            : statusChip(check.status);
        return (
          <View key={check.key} style={[insetSurface(theme), styles.check]}>
            <View style={styles.checkHeader}>
              <Text variant="bodyMedium" style={styles.flex}>
                {check.label}
              </Text>
              <StatusChip label={chip.label} tone={chip.tone} />
            </View>
            {check.key === 'alive-death' && deceased ? (
              <Text variant="bodySmall" style={{ color: theme.colors.error }}>
                Home Affairs holds a death record for this ID number{recorded}. This blocks overall
                verification even though the check itself completed successfully.
              </Text>
            ) : (
              <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
                {check.key === 'alive-death' && aliveDeathProcessing
                  ? 'Alive/death status can take a bit longer to process. You can continue with selfie verification and submit once ID and selfie are verified.'
                  : checkDescription[check.key]}
              </Text>
            )}
            {check.key === 'alive-death' && aliveDeathProcessing ? (
              <Button
                compact
                mode="outlined"
                icon="refresh"
                onPress={onRefresh}
                loading={refreshing}
                disabled={refreshing}
                style={styles.start}
              >
                {refreshing ? 'Refreshing' : 'Refresh status'}
              </Button>
            ) : null}
            {cached[check.key] ? (
              <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
                Verified recently
              </Text>
            ) : null}
          </View>
        );
      })}

      {idPassed && !selfieVerified ? (
        deceased ? (
          <Text variant="bodyMedium" style={{ color: theme.colors.error }}>
            This ID number is recorded as deceased with Home Affairs{recorded}. This profile cannot
            proceed to selfie verification.
          </Text>
        ) : (
          <View style={[insetSurface(theme), styles.selfie]}>
            <Text variant="titleSmall">Selfie verification</Text>
            <View style={styles.row}>
              {captured ? (
                <Image
                  source={{ uri: captured.uri }}
                  style={[styles.preview, { borderColor: theme.colors.primary }]}
                  accessibilityLabel="Captured selfie"
                />
              ) : (
                <View
                  style={[
                    styles.preview,
                    styles.placeholder,
                    { borderColor: theme.colors.outline },
                  ]}
                >
                  <Icon source="account-outline" size={28} color={theme.colors.onSurfaceVariant} />
                </View>
              )}
              <View style={styles.flex}>
                {captured ? (
                  <>
                    <Text variant="bodyMedium" style={{ color: theme.colors.success }}>
                      Selfie captured
                    </Text>
                    <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
                      Ready to match against your ID.
                    </Text>
                  </>
                ) : (
                  <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
                    Take a selfie to match against your ID photo.
                  </Text>
                )}
              </View>
            </View>
            <View style={styles.row}>
              <Button
                mode="outlined"
                icon="camera-outline"
                onPress={() => setCameraOpen(true)}
                disabled={disabled}
              >
                {captured ? 'Retake' : 'Take selfie'}
              </Button>
              <Button
                mode="contained"
                icon="face-recognition"
                onPress={matchSelfie}
                loading={selfie.isLoading}
                disabled={disabled || !captured}
              >
                {selfie.isLoading ? 'Matching…' : 'Match selfie'}
              </Button>
            </View>
          </View>
        )
      ) : null}

      {message ? (
        <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
          {message}
        </Text>
      ) : null}

      <SelfieCameraModal
        visible={cameraOpen}
        onClose={() => setCameraOpen(false)}
        onCaptured={(value) => {
          setCaptured(value);
          setCameraOpen(false);
        }}
      />
    </SectionCard>
  );
}

const styles = StyleSheet.create({
  flex: { flex: 1 },
  start: { alignSelf: 'flex-start' },
  row: { flexDirection: 'row', alignItems: 'center', gap: spacing(1), flexWrap: 'wrap' },
  check: { padding: spacing(1.5), gap: spacing(1) },
  checkHeader: { flexDirection: 'row', alignItems: 'center', gap: spacing(1) },
  selfie: { padding: spacing(1.5), gap: spacing(1.5) },
  preview: { width: 64, height: 64, borderRadius: 32, borderWidth: 2 },
  placeholder: { alignItems: 'center', justifyContent: 'center', borderStyle: 'dashed' },
});

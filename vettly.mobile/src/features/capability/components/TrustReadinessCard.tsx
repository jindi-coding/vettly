import { StyleSheet, View } from 'react-native';
import { ProgressBar, Text } from 'react-native-paper';

import { SectionCard } from '@/components/SectionCard';
import { StatusChip, type StatusTone } from '@/components/StatusChip';
import { spacing, useAppTheme } from '@/theme';

import type { CapabilityProfiles } from '../capabilityApi';
import {
  computeCapabilityReadiness,
  getReadinessBadge,
  readinessBadgeLabels,
  type ReadinessBadge,
} from '../capabilityConfig';

const badgeTone: Record<ReadinessBadge, StatusTone> = {
  'fully-ready': 'success',
  'mostly-ready': 'info',
  'getting-started': 'warning',
  incomplete: 'neutral',
};

/** How employers see a technical profile (Vettly-fe TrustReadinessCard). */
export function TrustReadinessCard({ profiles, certifications }: CapabilityProfiles) {
  const theme = useAppTheme();
  const profileCount = Object.keys(profiles).length;
  const certCount = certifications.length;
  const verifiedCount = certifications.filter((cert) => cert.status === 'Verified').length;
  // The web scores the first profile only.
  const first = Object.values(profiles)[0];
  const yearsExperience = first?.yearsExperience ?? 0;

  const score = computeCapabilityReadiness(
    profileCount > 0,
    certCount,
    verifiedCount,
    yearsExperience,
    first?.ownTools ?? false,
    first?.emergencyCallout ?? false,
    first?.experienceLevel ?? null,
  );
  const badge = getReadinessBadge(score);

  const missing: string[] = [];
  if (profileCount === 0) missing.push('Complete your capability profile');
  if (certCount === 0) missing.push('Upload at least one certification');
  if (verifiedCount === 0 && certCount > 0) missing.push('Certifications pending verification');
  if (yearsExperience < 3) missing.push('3+ years experience boosts your score');

  const muted = { color: theme.colors.onSurfaceVariant };

  return (
    <SectionCard
      title="Workforce readiness"
      description="How employers see your technical profile"
      aside={<StatusChip label={readinessBadgeLabels[badge]} tone={badgeTone[badge]} />}
    >
      <View style={styles.scoreRow}>
        <Text variant="bodySmall" style={muted}>
          Readiness score
        </Text>
        <Text variant="labelLarge">{score}%</Text>
      </View>
      <ProgressBar progress={score / 100} accessibilityLabel={`Readiness score ${score}%`} />

      {missing.length ? (
        <View style={styles.missing}>
          <Text variant="labelMedium" style={muted}>
            To improve your score:
          </Text>
          {missing.map((item) => (
            <Text key={item} variant="bodySmall" style={muted}>
              • {item}
            </Text>
          ))}
        </View>
      ) : null}

      <View style={[styles.stats, { borderTopColor: theme.colors.outlineVariant }]}>
        {[
          { label: 'Profiles', value: profileCount },
          { label: 'Certifications', value: certCount },
          { label: 'Verified', value: verifiedCount },
        ].map(({ label, value }) => (
          <View key={label} style={styles.stat}>
            <Text variant="titleMedium">{value}</Text>
            <Text variant="bodySmall" style={muted}>
              {label}
            </Text>
          </View>
        ))}
      </View>
    </SectionCard>
  );
}

const styles = StyleSheet.create({
  scoreRow: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center' },
  missing: { gap: spacing(0.5) },
  stats: {
    flexDirection: 'row',
    borderTopWidth: StyleSheet.hairlineWidth,
    paddingTop: spacing(1.5),
  },
  stat: { flex: 1, alignItems: 'center' },
});

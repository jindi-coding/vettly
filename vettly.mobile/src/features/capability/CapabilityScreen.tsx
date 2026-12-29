import { router } from 'expo-router';
import { StyleSheet, View } from 'react-native';
import { Button, Text } from 'react-native-paper';

import { isNotFound } from '@/api';
import { FormScroll } from '@/components/FormScroll';
import { ScreenState } from '@/components/ScreenState';
import { SectionCard } from '@/components/SectionCard';
import { StatusChip } from '@/components/StatusChip';
import { isCapabilityRequired } from '@/features/onboarding/capabilityRequirements';
import { useGetWorkerRequirementsQuery } from '@/features/onboarding/onboardingApi';
import { useContinueAfter } from '@/features/onboarding/useOnboardingSteps';
import {
  useGetOccupationsQuery,
  useGetWorkerOccupationsQuery,
} from '@/features/occupations/occupationsApi';
import { toOccupationSlug } from '@/features/occupations/selection';
import { spacing, useAppTheme } from '@/theme';

import { useGetCapabilityProfilesQuery } from './capabilityApi';
import { isTechnicalSlug, type TechnicalSlug } from './capabilityConfig';
import { GeneralProfileCard } from './components/GeneralProfileCard';
import { TechnicalProfileCard } from './components/TechnicalProfileCard';
import { TrustReadinessCard } from './components/TrustReadinessCard';

/** Step 5: capability profile per occupation (Vettly-fe/src/pages/worker/capability.tsx). */
export function CapabilityScreen() {
  const theme = useAppTheme();
  const capability = useGetCapabilityProfilesQuery(undefined, {
    refetchOnMountOrArgChange: true,
  });
  const selection = useGetWorkerOccupationsQuery();
  const occupations = useGetOccupationsQuery();
  const requirements = useGetWorkerRequirementsQuery();
  const next = useContinueAfter('capability');

  if (capability.isLoading || selection.isLoading || occupations.isLoading) {
    return <ScreenState kind="loading" label="Loading your capability profile" />;
  }
  if (capability.isError && !isNotFound(capability.error)) {
    return (
      <ScreenState
        kind="error"
        title="We couldn’t load your capability profile"
        onRetry={() => void capability.refetch()}
      />
    );
  }

  const profiles = capability.data?.profiles ?? {};
  const selectedIds = new Set(selection.data?.occupationIds ?? []);
  const selected = (occupations.data ?? []).filter((occupation) => selectedIds.has(occupation.id));
  const isTechnical = requirements.data
    ? requirements.data.occupationCategoryName?.toUpperCase() === 'TECHNICAL'
    : selected.some((occupation) => isTechnicalSlug(occupation.name.toLowerCase()));
  // Only shown as skipped in the hub; the worker can still fill it in.
  const required = !requirements.data || isCapabilityRequired(requirements.data);

  const technicalSlugs = isTechnical
    ? Array.from(
        new Set([
          ...selected.map((occupation) => occupation.name.toLowerCase()),
          ...Object.keys(profiles),
        ]),
      ).filter(isTechnicalSlug)
    : [];
  const general = isTechnical
    ? []
    : selected.filter((occupation) => !isTechnicalSlug(occupation.name.toLowerCase()));

  const slugs: string[] = isTechnical
    ? technicalSlugs
    : general.map((occupation) => toOccupationSlug(occupation.name));
  const complete = slugs.length > 0 && slugs.every((slug) => Boolean(profiles[slug]));

  // Licence type and PDP are entered once and shared across driving profiles.
  const specific = Object.values(profiles).map((profile) => profile.occupationSpecificData ?? {});
  const licenseType = specific
    .map((data) => data.licenseType)
    .find((value): value is string => typeof value === 'string' && !!value);
  const pdpValid = specific.some((data) => data.pdpValid === true);
  // The web only locks other profiles to a shared Code 8.
  const shared = { licenseType: licenseType === 'Code 8' ? licenseType : undefined, pdpValid };

  return (
    <FormScroll>
      <SectionCard
        title="Your capability profile"
        description={
          isTechnical
            ? 'Complete a profile for each technical occupation you work in. Employers see it alongside your verifications and certifications.'
            : 'Tell employers what you can do so Vettly can match you to the right opportunities.'
        }
        aside={required ? undefined : <StatusChip label="Optional" tone="neutral" />}
      />

      {isTechnical && capability.data ? <TrustReadinessCard {...capability.data} /> : null}

      {!isTechnical && (licenseType || pdpValid) ? (
        <SectionCard
          title="Shared driving details"
          description="These common driving fields are shared across matching occupation profiles."
        >
          <View style={styles.chips}>
            {licenseType ? (
              <StatusChip label={`License type: ${licenseType}`} tone="neutral" />
            ) : null}
            {pdpValid ? <StatusChip label="PDP valid" tone="neutral" /> : null}
          </View>
        </SectionCard>
      ) : null}

      {slugs.length === 0 ? (
        <SectionCard
          title={isTechnical ? 'No technical occupations selected' : 'No occupations selected'}
          description="Choose your occupations first to set up your capability details."
        >
          <Button mode="outlined" onPress={() => router.push('/occupations')}>
            Choose occupations
          </Button>
        </SectionCard>
      ) : (
        <>
          <Text variant="labelLarge" style={{ color: theme.colors.onSurfaceVariant }}>
            OCCUPATION PROFILES
          </Text>
          {isTechnical
            ? technicalSlugs.map((slug: TechnicalSlug) => (
                <TechnicalProfileCard key={slug} slug={slug} saved={profiles[slug]} />
              ))
            : general.map((occupation) => (
                <GeneralProfileCard
                  key={occupation.id}
                  occupation={occupation}
                  saved={profiles[toOccupationSlug(occupation.name)]}
                  shared={shared}
                />
              ))}
        </>
      )}

      <Button mode="contained" onPress={next.go} disabled={required && !complete}>
        {next.label}
      </Button>
    </FormScroll>
  );
}

const styles = StyleSheet.create({
  chips: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing(1) },
});

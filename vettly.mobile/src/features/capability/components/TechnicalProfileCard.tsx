import { useFormik } from 'formik';
import { useState } from 'react';
import { StyleSheet, View } from 'react-native';
import { Button, Divider, List } from 'react-native-paper';

import { errorMessages } from '@/api';
import { ErrorMessages } from '@/components/ErrorMessages';
import { SectionCard } from '@/components/SectionCard';
import { StatusChip } from '@/components/StatusChip';
import { toastShown } from '@/features/feedback/toastSlice';
import { useAppDispatch } from '@/store';
import { spacing, useAppTheme } from '@/theme';

import { useSaveCapabilityProfileMutation, type CapabilityProfile } from '../capabilityApi';
import { technicalFields, technicalLabels, type TechnicalSlug } from '../capabilityConfig';
import { technicalCapabilitySchemas, type TechnicalCapabilityValues } from '../schema';
import { CommonCapabilitySection } from './CommonCapabilitySection';
import { OccupationCapabilitySection } from './OccupationCapabilitySection';

const strings = (value: unknown) => (Array.isArray(value) ? value.map(String) : []);

/** One technical occupation's capability form (Vettly-fe CapabilityProfileCard). */
export function TechnicalProfileCard({
  slug,
  saved,
}: {
  slug: TechnicalSlug;
  saved?: CapabilityProfile;
}) {
  const theme = useAppTheme();
  const dispatch = useAppDispatch();
  const [saveProfile] = useSaveCapabilityProfileMutation();
  const config = technicalFields[slug];
  const [open, setOpen] = useState(!saved);
  const [apiErrors, setApiErrors] = useState<string[]>([]);

  const form = useFormik<TechnicalCapabilityValues>({
    initialValues: (() => {
      const specific = saved?.occupationSpecificData ?? {};
      return {
        yearsExperience: String(saved?.yearsExperience ?? 0),
        experienceLevel: saved?.experienceLevel || 'junior',
        workTypes: saved?.workTypes ?? [],
        emergencyCallout: saved?.emergencyCallout ?? false,
        ownTools: saved?.ownTools ?? false,
        ...Object.fromEntries(config.lists.map((list) => [list.key, strings(specific[list.key])])),
        ...Object.fromEntries(config.flags.map((flag) => [flag.key, specific[flag.key] === true])),
      };
    })(),
    validationSchema: technicalCapabilitySchemas[slug],
    onSubmit: async (values) => {
      setApiErrors([]);
      try {
        await saveProfile({
          occupationSlug: slug,
          yearsExperience: Number(values.yearsExperience) || 0,
          experienceLevel: values.experienceLevel,
          workTypes: values.workTypes,
          emergencyCallout: values.emergencyCallout,
          ownTools: values.ownTools,
          // The web sends these at the top level, where the API drops them; they belong here.
          occupationSpecificData: Object.fromEntries(
            [...config.lists, ...config.flags].map(({ key }) => [key, values[key]]),
          ),
        }).unwrap();
        dispatch(
          toastShown({
            messages: [`${technicalLabels[slug]} profile saved.`],
            severity: 'info',
          }),
        );
        setOpen(false);
      } catch (error) {
        setApiErrors(errorMessages(error, 'Your profile could not be saved.'));
      }
    },
  });

  const errorFor = (key: string) => {
    const error = (form.errors as Record<string, unknown>)[key];
    const shown = form.submitCount > 0 || (form.touched as Record<string, unknown>)[key];
    return shown && typeof error === 'string' ? error : undefined;
  };

  return (
    <SectionCard
      title={technicalLabels[slug]}
      description={saved ? 'Profile saved' : 'Profile not yet completed'}
      aside={
        <StatusChip label={saved ? 'Saved' : 'Incomplete'} tone={saved ? 'success' : 'warning'} />
      }
    >
      <List.Item
        title={open ? 'Hide details' : saved ? 'Update profile' : 'Complete profile'}
        right={(props) => <List.Icon {...props} icon={open ? 'chevron-up' : 'chevron-down'} />}
        onPress={() => setOpen((value) => !value)}
        style={styles.toggle}
        titleStyle={{ color: theme.colors.primary }}
      />
      {open ? (
        <View style={styles.form}>
          <ErrorMessages messages={apiErrors} />
          <CommonCapabilitySection form={form} errorFor={errorFor} />
          <Divider />
          <OccupationCapabilitySection slug={slug} form={form} errorFor={errorFor} />
          <Button
            mode="contained"
            onPress={() => form.handleSubmit()}
            loading={form.isSubmitting}
            disabled={form.isSubmitting}
          >
            Save {technicalLabels[slug].toLowerCase()} profile
          </Button>
        </View>
      ) : null}
    </SectionCard>
  );
}

const styles = StyleSheet.create({
  toggle: { paddingHorizontal: 0, paddingVertical: 0 },
  form: { gap: spacing(2) },
});

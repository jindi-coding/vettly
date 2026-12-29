import { router } from 'expo-router';
import { useFormik } from 'formik';
import { useMemo, useState } from 'react';
import { StyleSheet, View } from 'react-native';
import { Button, Checkbox, SegmentedButtons, Text } from 'react-native-paper';

import { errorMessages, isNotFound } from '@/api';
import { ErrorMessages } from '@/components/ErrorMessages';
import { FormScroll } from '@/components/FormScroll';
import { FormTextField, formikField } from '@/components/FormTextField';
import { ScreenState } from '@/components/ScreenState';
import { SectionCard } from '@/components/SectionCard';
import { SelectField } from '@/components/SelectField';
import { toastShown } from '@/features/feedback/toastSlice';
import { useAppDispatch } from '@/store';
import { spacing } from '@/theme';

import {
  useGetCountriesQuery,
  useGetWorkerProfileQuery,
  useSaveWorkerProfileMutation,
  type Country,
  type WorkerProfile,
} from './profileApi';
import {
  profileSchema,
  SOUTH_AFRICA_COUNTRY_CODE,
  SOUTH_AFRICA_COUNTRY_ID,
  type ProfileValues,
} from './schema';

/** Step 1: core profile (Vettly-fe/src/pages/worker/profile.tsx). */
export function ProfileScreen() {
  const profile = useGetWorkerProfileQuery(undefined, { refetchOnMountOrArgChange: true });
  const countries = useGetCountriesQuery();

  if (profile.isLoading || countries.isLoading) {
    return <ScreenState kind="loading" label="Loading your profile" />;
  }
  // A 404 just means nothing has been saved yet.
  if (profile.isError && !isNotFound(profile.error)) {
    return (
      <ScreenState
        kind="error"
        title="We couldn’t load your profile"
        onRetry={() => void profile.refetch()}
      />
    );
  }

  return (
    <ProfileForm
      saved={profile.data}
      countries={countries.data ?? []}
      countriesFailed={countries.isError}
    />
  );
}

type FormProps = {
  saved?: WorkerProfile;
  countries: Country[];
  /** The lookup failed, so only the South Africa fallback is offered. */
  countriesFailed: boolean;
};

function ProfileForm({ saved, countries, countriesFailed }: FormProps) {
  const dispatch = useAppDispatch();
  const [saveProfile] = useSaveWorkerProfileMutation();
  const [apiErrors, setApiErrors] = useState<string[]>([]);

  const southAfricaId =
    countries.find((country) => country.code?.toUpperCase() === SOUTH_AFRICA_COUNTRY_CODE)?.id ??
    SOUTH_AFRICA_COUNTRY_ID;
  const countryOptions = useMemo(
    () =>
      (countries.length
        ? countries
        : [{ id: SOUTH_AFRICA_COUNTRY_ID, name: 'South Africa' } as Country]
      ).map((country) => ({ value: country.id, label: country.name })),
    [countries],
  );

  const form = useFormik<ProfileValues>({
    initialValues: {
      firstName: saved?.firstName ?? '',
      lastName: saved?.lastName ?? '',
      phoneNumber: saved?.phoneNumber ?? '',
      yearsExperience: String(saved?.yearsExperience ?? 0),
      nationalityId: saved?.nationalityId || southAfricaId,
      currentCountryId: saved?.currentCountryId || southAfricaId,
      workCountryId: saved?.workCountryId || southAfricaId,
      // Like the web: a saved passport number means the worker has no South African ID.
      hasSouthAfricanId: saved ? !saved.passportNumber : true,
      identityNumber: saved?.identityNumber ?? '',
      passportNumber: saved?.passportNumber ?? '',
      isAvailable: saved?.isAvailable ?? true,
    },
    validationSchema: profileSchema,
    onSubmit: async (values) => {
      setApiErrors([]);
      try {
        // Invalidates 'Worker', which refetches the onboarding progress behind the hub.
        await saveProfile({
          nationalityId: values.nationalityId,
          currentCountryId: values.currentCountryId,
          workCountryId: values.workCountryId,
          hasSouthAfricanId: values.hasSouthAfricanId,
          firstName: values.firstName.trim(),
          lastName: values.lastName.trim(),
          phoneNumber: values.phoneNumber.trim(),
          identityNumber: values.hasSouthAfricanId ? values.identityNumber.trim() : '',
          passportNumber: values.hasSouthAfricanId ? '' : values.passportNumber.trim(),
          yearsExperience: Number(values.yearsExperience),
          isAvailable: values.isAvailable,
        }).unwrap();
        dispatch(toastShown({ messages: ['Your profile was saved.'], severity: 'info' }));
        router.dismissTo('/onboarding');
      } catch (error) {
        setApiErrors(errorMessages(error, 'Your profile could not be saved.'));
      }
    },
  });

  const fieldError = (name: 'nationalityId' | 'currentCountryId' | 'workCountryId') =>
    form.touched[name] && typeof form.errors[name] === 'string' ? form.errors[name] : undefined;

  return (
    <FormScroll>
      <SectionCard
        title="Core profile"
        description="These details identify your worker profile and help employers understand your availability."
      >
        <ErrorMessages messages={apiErrors} />
        <View>
          <FormTextField
            label="First name"
            autoComplete="given-name"
            textContentType="givenName"
            {...formikField(form, 'firstName')}
          />
          <FormTextField
            label="Last name"
            autoComplete="family-name"
            textContentType="familyName"
            {...formikField(form, 'lastName')}
          />
          <FormTextField
            label="Phone number"
            keyboardType="phone-pad"
            autoComplete="tel"
            textContentType="telephoneNumber"
            {...formikField(form, 'phoneNumber')}
          />
          <FormTextField
            label="Years of experience"
            keyboardType="number-pad"
            {...formikField(form, 'yearsExperience')}
          />
          <SelectField
            label={countriesFailed ? 'Nationality (fallback list)' : 'Nationality'}
            searchable
            value={form.values.nationalityId}
            options={countryOptions}
            onChange={(value) => form.setFieldValue('nationalityId', value)}
            errorText={fieldError('nationalityId')}
          />
          <SelectField
            label="Current country"
            searchable
            value={form.values.currentCountryId}
            options={countryOptions}
            onChange={(value) => form.setFieldValue('currentCountryId', value)}
            errorText={fieldError('currentCountryId')}
          />
          <SelectField
            label="Preferred work country"
            searchable
            value={form.values.workCountryId}
            options={countryOptions}
            onChange={(value) => form.setFieldValue('workCountryId', value)}
            errorText={fieldError('workCountryId')}
          />
        </View>

        <View style={styles.group}>
          <Text variant="labelLarge">Do you have a South African ID number?</Text>
          <SegmentedButtons
            value={form.values.hasSouthAfricanId ? 'yes' : 'no'}
            onValueChange={(value) => form.setFieldValue('hasSouthAfricanId', value === 'yes')}
            buttons={[
              { value: 'yes', label: 'Yes' },
              { value: 'no', label: 'No' },
            ]}
          />
        </View>
        {form.values.hasSouthAfricanId ? (
          <FormTextField
            label="South African ID number"
            keyboardType="number-pad"
            maxLength={13}
            {...formikField(form, 'identityNumber')}
          />
        ) : (
          <FormTextField
            label="Passport number"
            autoCapitalize="characters"
            {...formikField(form, 'passportNumber')}
          />
        )}

        <Checkbox.Item
          mode="android"
          label="Available for work"
          status={form.values.isAvailable ? 'checked' : 'unchecked'}
          onPress={() => form.setFieldValue('isAvailable', !form.values.isAvailable)}
          position="leading"
          style={styles.checkbox}
        />
      </SectionCard>

      <View style={styles.actions}>
        <Button
          mode="contained"
          onPress={() => form.handleSubmit()}
          loading={form.isSubmitting}
          disabled={form.isSubmitting}
        >
          Save
        </Button>
      </View>
    </FormScroll>
  );
}

const styles = StyleSheet.create({
  group: { gap: spacing(1) },
  checkbox: { paddingHorizontal: 0 },
  actions: { flexDirection: 'row', justifyContent: 'flex-end', gap: spacing(1) },
});

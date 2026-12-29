import { useState } from 'react';
import { StyleSheet, View } from 'react-native';
import {
  ActivityIndicator,
  Button,
  Checkbox,
  HelperText,
  List,
  Text,
  TextInput,
} from 'react-native-paper';

import { errorMessages } from '@/api';
import { ChoiceChips } from '@/components/ChoiceChips';
import { ErrorMessages } from '@/components/ErrorMessages';
import { SectionCard } from '@/components/SectionCard';
import { SelectField } from '@/components/SelectField';
import { StatusChip } from '@/components/StatusChip';
import { toastShown } from '@/features/feedback/toastSlice';
import type { Occupation } from '@/features/occupations/occupationsApi';
import { toOccupationSlug } from '@/features/occupations/selection';
import { useAppDispatch } from '@/store';
import { spacing, useAppTheme } from '@/theme';

import {
  useGetCapabilityFieldsQuery,
  useSaveCapabilityProfileMutation,
  type CapabilityField,
  type CapabilityProfile,
} from '../capabilityApi';
import {
  groupFields,
  initialGeneralValues,
  isFieldComplete,
  type GeneralValues,
} from '../capabilityConfig';
import { getGeneralCapabilityFields } from '../generalCapabilityConfig';

type Props = {
  occupation: Occupation;
  saved?: CapabilityProfile;
  /**
   * Driving details already saved on another profile. The web shares them across driving
   * occupations: a shared licence type locks this profile's, and a shared PDP is ticked here.
   */
  shared: { licenseType?: string; pdpValid?: boolean };
};

/** A general occupation's capability form, from its seeded fields or the web's config. */
export function GeneralProfileCard(props: Props) {
  const fields = useGetCapabilityFieldsQuery(props.occupation.id);

  if (fields.isLoading) {
    return (
      <SectionCard title={props.occupation.name}>
        <ActivityIndicator accessibilityLabel={`Loading ${props.occupation.name} fields`} />
      </SectionCard>
    );
  }

  return (
    <GeneralForm
      {...props}
      fields={fields.data?.length ? fields.data : getGeneralCapabilityFields(props.occupation.name)}
    />
  );
}

function GeneralForm({ occupation, saved, shared, fields }: Props & { fields: CapabilityField[] }) {
  const theme = useAppTheme();
  const dispatch = useAppDispatch();
  const [saveProfile, save] = useSaveCapabilityProfileMutation();
  const savedData = saved?.occupationSpecificData;
  const isSaved = Boolean(savedData && Object.keys(savedData).length);
  const [open, setOpen] = useState(!isSaved);
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const [values, setValues] = useState<GeneralValues>(() =>
    initialGeneralValues(fields, savedData),
  );

  const set = (key: string, value: GeneralValues[string]) =>
    setValues((current) => ({ ...current, [key]: value }));
  const completed = fields.filter((field) => isFieldComplete(field, values[field.fieldKey])).length;
  const selected = fields.filter(
    (field) =>
      (field.fieldType === 'checkbox' || field.fieldType === 'multiselect') &&
      isFieldComplete(field, values[field.fieldKey]),
  ).length;
  const licenseOptions = fields.find((field) => field.fieldKey === 'licenseType')?.options ?? [];
  const lockedLicense = shared.licenseType;
  const lockedLicenseFits = !!lockedLicense && licenseOptions.includes(lockedLicense);

  const submit = async () => {
    setApiErrors([]);
    const slug = toOccupationSlug(occupation.name);
    // The shared driving details win over this form's own, as on the web.
    const data: GeneralValues = {
      ...values,
      ...(lockedLicenseFits ? { licenseType: lockedLicense } : {}),
      ...(shared.pdpValid ? { pdpValid: true } : {}),
    };
    try {
      // The common columns are for technical occupations; general ones keep everything in
      // occupationSpecificData, with the same defaults the web sends.
      await saveProfile({
        occupationSlug: slug,
        yearsExperience: 0,
        experienceLevel: 'junior',
        workTypes: [],
        emergencyCallout: false,
        ownTools: false,
        occupationSpecificData: data,
      }).unwrap();
      dispatch(toastShown({ messages: [`${occupation.name} profile saved.`], severity: 'info' }));
      setOpen(false);
    } catch (error) {
      setApiErrors(errorMessages(error, 'Your profile could not be saved.'));
    }
  };

  const renderField = (field: CapabilityField) => {
    const value = values[field.fieldKey];
    switch (field.fieldType) {
      case 'checkbox': {
        const sharedPdp = field.fieldKey === 'pdpValid' && shared.pdpValid === true;
        return (
          <View key={field.fieldKey}>
            <Checkbox.Item
              mode="android"
              position="leading"
              label={field.label}
              status={sharedPdp || value === true ? 'checked' : 'unchecked'}
              onPress={() => set(field.fieldKey, value !== true)}
              disabled={sharedPdp}
              style={styles.checkbox}
            />
            {sharedPdp ? (
              <HelperText type="info">
                PDP valid is already captured and shared across driving profiles.
              </HelperText>
            ) : null}
          </View>
        );
      }
      case 'select': {
        const locked = field.fieldKey === 'licenseType' && !!lockedLicense;
        return (
          <SelectField
            key={field.fieldKey}
            label={field.label}
            value={locked ? lockedLicense : typeof value === 'string' && value ? value : null}
            options={(locked ? [lockedLicense] : (field.options ?? [])).map((option) => ({
              value: option,
              label: option,
            }))}
            onChange={(next) => set(field.fieldKey, next)}
            disabled={locked && !lockedLicenseFits}
            hint={
              !locked
                ? undefined
                : lockedLicenseFits
                  ? `License type locked to ${lockedLicense}.`
                  : `Your saved license type is ${lockedLicense}. This profile requires a different license type.`
            }
          />
        );
      }
      case 'multiselect':
        return (
          <ChoiceChips
            key={field.fieldKey}
            label={field.label}
            choices={(field.options ?? []).map((option) => ({
              value: option,
              label: option,
            }))}
            value={Array.isArray(value) ? value : []}
            onChange={(next) => set(field.fieldKey, next)}
          />
        );
      case 'number':
        return (
          <TextInput
            key={field.fieldKey}
            mode="outlined"
            label={field.label}
            keyboardType="number-pad"
            value={value ? String(value) : ''}
            onChangeText={(text) =>
              set(field.fieldKey, Math.min(60, Number(text.replace(/\D/g, '')) || 0))
            }
            style={{ backgroundColor: theme.colors.surface }}
          />
        );
      default:
        return null;
    }
  };

  return (
    <SectionCard
      title={occupation.name}
      description={`${completed}/${fields.length} fields · ${selected} selected · ${isSaved ? 'Profile saved' : 'Profile not yet completed'}`}
      aside={
        <StatusChip
          label={isSaved ? 'Saved' : 'Incomplete'}
          tone={isSaved ? 'success' : 'warning'}
        />
      }
    >
      <List.Item
        title={open ? 'Hide details' : isSaved ? 'Update profile' : 'Complete profile'}
        right={(props) => <List.Icon {...props} icon={open ? 'chevron-up' : 'chevron-down'} />}
        onPress={() => setOpen((current) => !current)}
        style={styles.toggle}
        titleStyle={{ color: theme.colors.primary }}
      />
      {open ? (
        <View style={styles.form}>
          <ErrorMessages messages={apiErrors} />
          {groupFields(fields).map((group) => (
            <View key={group.title} style={styles.group}>
              <View style={styles.groupHeader}>
                <Text variant="titleSmall" style={styles.flex}>
                  {group.title}
                </Text>
                <Text variant="labelMedium" style={{ color: theme.colors.onSurfaceVariant }}>
                  {
                    group.fields.filter((field) => isFieldComplete(field, values[field.fieldKey]))
                      .length
                  }
                  /{group.fields.length}
                </Text>
              </View>
              <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
                {group.description}
              </Text>
              {group.fields.map(renderField)}
            </View>
          ))}
          <Button
            mode="contained"
            onPress={submit}
            loading={save.isLoading}
            disabled={save.isLoading}
          >
            Save profile
          </Button>
        </View>
      ) : null}
    </SectionCard>
  );
}

const styles = StyleSheet.create({
  toggle: { paddingHorizontal: 0, paddingVertical: 0 },
  form: { gap: spacing(2) },
  group: { gap: spacing(1) },
  groupHeader: { flexDirection: 'row', alignItems: 'center', gap: spacing(1) },
  flex: { flex: 1 },
  checkbox: { paddingHorizontal: 0 },
});

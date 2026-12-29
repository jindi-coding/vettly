import type { FormikProps } from 'formik';
import { StyleSheet, View } from 'react-native';
import { Checkbox, Text } from 'react-native-paper';

import { ChoiceChips } from '@/components/ChoiceChips';
import { FormTextField } from '@/components/FormTextField';
import { SelectField } from '@/components/SelectField';
import { spacing } from '@/theme';

import { experienceLevels, workTypes } from '../capabilityConfig';
import type { TechnicalCapabilityValues } from '../schema';

export type SectionProps = {
  form: FormikProps<TechnicalCapabilityValues>;
  /** A field's error, once it has been touched or the form submitted. */
  errorFor: (key: string) => string | undefined;
};

/** Experience, work settings and tools, shared by every technical occupation. */
export function CommonCapabilitySection({ form, errorFor }: SectionProps) {
  const { values } = form;
  const toggle = (key: 'emergencyCallout' | 'ownTools') =>
    void form.setFieldValue(key, !values[key]);

  return (
    <View style={styles.section}>
      <FormTextField
        label="Years of experience"
        keyboardType="number-pad"
        value={values.yearsExperience}
        onChangeText={form.handleChange('yearsExperience')}
        onBlur={form.handleBlur('yearsExperience')}
        errorText={errorFor('yearsExperience')}
      />
      <SelectField
        label="Experience level"
        value={values.experienceLevel || null}
        options={experienceLevels}
        onChange={(value) => void form.setFieldValue('experienceLevel', value)}
        errorText={errorFor('experienceLevel')}
      />
      <ChoiceChips
        label="Work settings"
        choices={workTypes}
        value={values.workTypes}
        onChange={(value) => void form.setFieldValue('workTypes', value)}
        errorText={errorFor('workTypes')}
      />
      <View>
        <Text variant="labelLarge">Availability & tools</Text>
        <Checkbox.Item
          mode="android"
          position="leading"
          label="Available for emergency callouts"
          status={values.emergencyCallout ? 'checked' : 'unchecked'}
          onPress={() => toggle('emergencyCallout')}
          style={styles.checkbox}
        />
        <Checkbox.Item
          mode="android"
          position="leading"
          label="I have my own tools"
          status={values.ownTools ? 'checked' : 'unchecked'}
          onPress={() => toggle('ownTools')}
          style={styles.checkbox}
        />
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  section: { gap: spacing(1) },
  checkbox: { paddingHorizontal: 0 },
});

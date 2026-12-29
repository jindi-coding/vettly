import { StyleSheet, View } from 'react-native';
import { Checkbox, Text } from 'react-native-paper';

import { ChoiceChips } from '@/components/ChoiceChips';
import { spacing } from '@/theme';

import { technicalFields, type TechnicalSlug } from '../capabilityConfig';
import type { SectionProps } from './CommonCapabilitySection';

const strings = (value: unknown) => (Array.isArray(value) ? value.map(String) : []);

/**
 * One technical occupation's own fields (Vettly-fe Electrician/Plumber/Mechanic/
 * TechnicianProfileSection), from technicalFields.
 */
export function OccupationCapabilitySection({
  slug,
  form,
  errorFor,
}: SectionProps & { slug: TechnicalSlug }) {
  const config = technicalFields[slug];

  return (
    <View style={styles.section}>
      {config.lists.map((list) => (
        <ChoiceChips
          key={list.key}
          label={list.label}
          choices={list.choices}
          value={strings(form.values[list.key])}
          onChange={(value) => void form.setFieldValue(list.key, value)}
          errorText={errorFor(list.key)}
        />
      ))}
      {config.flags.length ? (
        <View>
          {config.flagsLabel ? <Text variant="labelLarge">{config.flagsLabel}</Text> : null}
          {config.flags.map((flag) => (
            <Checkbox.Item
              key={flag.key}
              mode="android"
              position="leading"
              label={flag.label}
              status={form.values[flag.key] === true ? 'checked' : 'unchecked'}
              onPress={() => void form.setFieldValue(flag.key, form.values[flag.key] !== true)}
              style={styles.checkbox}
            />
          ))}
        </View>
      ) : null}
    </View>
  );
}

const styles = StyleSheet.create({
  section: { gap: spacing(2) },
  checkbox: { paddingHorizontal: 0 },
});

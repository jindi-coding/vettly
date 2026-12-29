import { StyleSheet, View } from 'react-native';
import { Chip, HelperText, Text } from 'react-native-paper';

import { spacing } from '@/theme';

type Props = {
  label: string;
  choices: { value: string; label: string }[];
  value: string[];
  onChange: (value: string[]) => void;
  errorText?: string;
};

/** A labelled group of toggle chips for picking several options. */
export function ChoiceChips({ label, choices, value, onChange, errorText }: Props) {
  const toggle = (choice: string) =>
    onChange(value.includes(choice) ? value.filter((item) => item !== choice) : [...value, choice]);

  return (
    <View style={styles.group}>
      <Text variant="labelLarge">{label}</Text>
      <View style={styles.chips}>
        {choices.map((choice) => (
          <Chip
            key={choice.value}
            selected={value.includes(choice.value)}
            showSelectedCheck
            onPress={() => toggle(choice.value)}
            accessibilityState={{ checked: value.includes(choice.value) }}
          >
            {choice.label}
          </Chip>
        ))}
      </View>
      {errorText ? <HelperText type="error">{errorText}</HelperText> : null}
    </View>
  );
}

const styles = StyleSheet.create({
  group: { gap: spacing(1) },
  chips: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing(1) },
});

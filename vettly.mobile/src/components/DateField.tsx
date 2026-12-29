import DateTimePicker from '@react-native-community/datetimepicker';
import { useState } from 'react';
import { Platform, Pressable, View } from 'react-native';
import { HelperText, TextInput } from 'react-native-paper';

import { useAppTheme } from '@/theme';

/** yyyy-mm-dd in local time, the format date-only API fields take. */
export const toDateOnly = (date: Date) =>
  `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(
    date.getDate(),
  ).padStart(2, '0')}`;

export const fromDateOnly = (value: string) => {
  const [year, month, day] = value.split('-').map(Number);
  return new Date(year, month - 1, day);
};

export const formatDate = (value?: string | null) =>
  value
    ? new Intl.DateTimeFormat('en-ZA', {
        year: 'numeric',
        month: 'short',
        day: 'numeric',
      }).format(new Date(value))
    : 'Not set';

type Props = {
  label: string;
  /** yyyy-mm-dd */
  value: string;
  onChange: (value: string) => void;
  minimumDate?: Date;
  hint?: string;
  disabled?: boolean;
};

/** A date input that opens the platform date picker. */
export function DateField({ label, value, onChange, minimumDate, hint, disabled }: Props) {
  const theme = useAppTheme();
  const [open, setOpen] = useState(false);

  return (
    <View>
      <Pressable
        onPress={() => setOpen(true)}
        disabled={disabled}
        accessibilityRole="button"
        accessibilityLabel={`${label}: ${formatDate(value)}`}
      >
        <View pointerEvents="none">
          <TextInput
            mode="outlined"
            label={label}
            value={formatDate(value)}
            editable={false}
            disabled={disabled}
            style={{ backgroundColor: theme.colors.surface }}
            right={<TextInput.Icon icon="calendar" />}
          />
        </View>
      </Pressable>
      {hint ? <HelperText type="info">{hint}</HelperText> : null}
      {open ? (
        <DateTimePicker
          value={fromDateOnly(value)}
          mode="date"
          display={Platform.OS === 'ios' ? 'inline' : 'default'}
          minimumDate={minimumDate}
          onChange={(event, date) => {
            setOpen(Platform.OS === 'ios' && event.type !== 'dismissed');
            if (event.type === 'set' && date) {
              onChange(toDateOnly(date));
              setOpen(false);
            }
          }}
        />
      ) : null}
    </View>
  );
}

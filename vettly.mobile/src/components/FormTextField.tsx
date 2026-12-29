import type { FormikProps } from 'formik';
import { useState, type ComponentProps } from 'react';
import { View } from 'react-native';
import { HelperText, TextInput } from 'react-native-paper';
import { useAppTheme } from '@/theme';

type Props = Omit<ComponentProps<typeof TextInput>, 'error' | 'secureTextEntry'> & {
  errorText?: string;
  /** Shown under the field while there is no error. */
  hint?: string;
  /** A password field, with a show/hide toggle. */
  secure?: boolean;
};

/** Outlined Paper input with the error/hint line underneath, like MUI's TextField helperText. */
export function FormTextField({ errorText, hint, secure = false, style, ...input }: Props) {
  const [hidden, setHidden] = useState(true);
  const theme = useAppTheme();
  const helper = errorText ?? hint;

  return (
    <View>
      <TextInput
        mode="outlined"
        style={[{ backgroundColor: theme.colors.surface }, style]}
        error={!!errorText}
        secureTextEntry={secure && hidden}
        right={
          secure ? (
            <TextInput.Icon
              icon={hidden ? 'eye-outline' : 'eye-off-outline'}
              onPress={() => setHidden((value) => !value)}
              accessibilityLabel={hidden ? 'Show password' : 'Hide password'}
            />
          ) : undefined
        }
        {...input}
      />
      <HelperText type={errorText ? 'error' : 'info'} visible={!!helper}>
        {helper}
      </HelperText>
    </View>
  );
}

/** The keys of `Values` that hold strings. */
type StringField<Values> = {
  [Key in keyof Values]: Values[Key] extends string ? Key : never;
}[keyof Values] &
  string;

/** Binds a FormTextField to a Formik string field, showing its error once touched. */
export function formikField<Values extends object>(
  form: FormikProps<Values>,
  name: StringField<Values>,
) {
  const error = (form.errors as Record<string, unknown>)[name];
  return {
    value: form.values[name] as string,
    onChangeText: form.handleChange(name),
    onBlur: form.handleBlur(name),
    errorText:
      (form.touched as Record<string, unknown>)[name] && typeof error === 'string'
        ? error
        : undefined,
  };
}

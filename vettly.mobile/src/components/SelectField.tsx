import { useMemo, useState } from 'react';
import { FlatList, Modal, Pressable, StyleSheet, View } from 'react-native';
import { Appbar, HelperText, List, Searchbar, TextInput } from 'react-native-paper';
import { SafeAreaView } from 'react-native-safe-area-context';

import { useAppTheme } from '@/theme';

export interface SelectOption<T extends string | number> {
  value: T;
  label: string;
}

type Props<T extends string | number> = {
  label: string;
  value: T | null;
  options: SelectOption<T>[];
  onChange: (value: T) => void;
  errorText?: string;
  hint?: string;
  disabled?: boolean;
  /** Show a search box; worth it for long lists such as countries. */
  searchable?: boolean;
};

/** A read-only field that opens a full-screen list to pick one option. */
export function SelectField<T extends string | number>({
  label,
  value,
  options,
  onChange,
  errorText,
  hint,
  disabled,
  searchable = false,
}: Props<T>) {
  const theme = useAppTheme();
  const [open, setOpen] = useState(false);
  const [query, setQuery] = useState('');
  const selected = options.find((option) => option.value === value);
  const helper = errorText ?? hint;

  const visible = useMemo(() => {
    const needle = query.trim().toLowerCase();
    return needle
      ? options.filter((option) => option.label.toLowerCase().includes(needle))
      : options;
  }, [options, query]);

  const close = () => {
    setOpen(false);
    setQuery('');
  };

  return (
    <View>
      <Pressable
        onPress={() => setOpen(true)}
        disabled={disabled}
        accessibilityRole="button"
        accessibilityLabel={`${label}: ${selected?.label ?? 'not selected'}`}
      >
        <View pointerEvents="none">
          <TextInput
            mode="outlined"
            label={label}
            value={selected?.label ?? ''}
            editable={false}
            disabled={disabled}
            error={!!errorText}
            style={{ backgroundColor: theme.colors.surface }}
            right={<TextInput.Icon icon="menu-down" />}
          />
        </View>
      </Pressable>
      <HelperText type={errorText ? 'error' : 'info'} visible={!!helper}>
        {helper}
      </HelperText>

      <Modal visible={open} animationType="slide" onRequestClose={close}>
        <SafeAreaView style={[styles.flex, { backgroundColor: theme.colors.background }]}>
          <Appbar.Header statusBarHeight={0}>
            <Appbar.Action icon="close" onPress={close} accessibilityLabel="Close" />
            <Appbar.Content title={label} />
          </Appbar.Header>
          {searchable ? (
            <Searchbar
              placeholder="Search"
              value={query}
              onChangeText={setQuery}
              style={styles.search}
              autoFocus
            />
          ) : null}
          <FlatList
            data={visible}
            keyExtractor={(option) => String(option.value)}
            keyboardShouldPersistTaps="handled"
            renderItem={({ item }) => (
              <List.Item
                title={item.label}
                onPress={() => {
                  onChange(item.value);
                  close();
                }}
                right={(props) =>
                  item.value === value ? (
                    <List.Icon {...props} icon="check" color={theme.colors.primary} />
                  ) : null
                }
                accessibilityState={{ selected: item.value === value }}
              />
            )}
          />
        </SafeAreaView>
      </Modal>
    </View>
  );
}

const styles = StyleSheet.create({
  flex: { flex: 1 },
  search: { marginHorizontal: 16, marginBottom: 8 },
});

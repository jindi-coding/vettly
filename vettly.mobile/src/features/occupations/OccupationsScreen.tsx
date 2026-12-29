import { router } from 'expo-router';
import { useMemo, useState } from 'react';
import { StyleSheet, View } from 'react-native';
import { Button, Checkbox, Chip, List, Searchbar, Text } from 'react-native-paper';

import { errorMessages, isNotFound } from '@/api';
import { ErrorMessages } from '@/components/ErrorMessages';
import { FormScroll } from '@/components/FormScroll';
import { ScreenState } from '@/components/ScreenState';
import { SectionCard } from '@/components/SectionCard';
import { toastShown } from '@/features/feedback/toastSlice';
import { useAppDispatch } from '@/store';
import { spacing, useAppTheme } from '@/theme';

import {
  useGetOccupationsQuery,
  useGetWorkerOccupationsQuery,
  useSaveWorkerOccupationsMutation,
  type Occupation,
} from './occupationsApi';
import {
  categoryOf,
  filterGroups,
  groupByCategory,
  MAX_OCCUPATIONS,
  toggleOccupation,
  validateSelection,
} from './selection';

/** Step 3: occupations (Vettly-fe/src/pages/worker/occupations.tsx). */
export function OccupationsScreen() {
  const occupations = useGetOccupationsQuery();
  const saved = useGetWorkerOccupationsQuery(undefined, { refetchOnMountOrArgChange: true });

  if (occupations.isLoading || saved.isLoading) {
    return <ScreenState kind="loading" label="Loading occupations" />;
  }
  if (occupations.isError || (saved.isError && !isNotFound(saved.error))) {
    return (
      <ScreenState
        kind="error"
        title="We couldn’t load occupation options"
        onRetry={() => {
          void occupations.refetch();
          void saved.refetch();
        }}
      />
    );
  }

  return (
    <OccupationPicker
      occupations={occupations.data ?? []}
      initial={saved.data?.occupationIds ?? []}
    />
  );
}

function OccupationPicker({
  occupations,
  initial,
}: {
  occupations: Occupation[];
  initial: number[];
}) {
  const theme = useAppTheme();
  const dispatch = useAppDispatch();
  const [saveOccupations, save] = useSaveWorkerOccupationsMutation();
  const [selected, setSelected] = useState<number[]>(initial);
  const [errors, setErrors] = useState<string[]>([]);

  const [query, setQuery] = useState('');
  const groups = useMemo(() => groupByCategory(occupations), [occupations]);
  const visibleGroups = useMemo(() => filterGroups(groups, query), [groups, query]);
  const searching = query.trim().length > 0;
  const selectedOccupations = occupations.filter((occupation) => selected.includes(occupation.id));
  const selectedCategory = selectedOccupations[0] ? categoryOf(selectedOccupations[0]) : null;
  const [expanded, setExpanded] = useState<string | null>(selectedCategory);

  const toggle = (occupationId: number) => {
    const result = toggleOccupation(occupations, selected, occupationId);
    setSelected(result.ids);
    setErrors(result.error ? [result.error] : []);
  };

  const submit = async () => {
    const problems = validateSelection(occupations, selected);
    setErrors(problems);
    if (problems.length) return;
    try {
      await saveOccupations({ occupationIds: selected }).unwrap();
      dispatch(toastShown({ messages: ['Your occupations were saved.'], severity: 'info' }));
      router.replace('/documents');
    } catch (error) {
      setErrors(errorMessages(error, 'Your occupations could not be saved.'));
    }
  };

  return (
    <FormScroll>
      <SectionCard
        title="Selected occupations"
        description={
          selected.length
            ? `${selected.length} of ${MAX_OCCUPATIONS} selected in ${selectedCategory}`
            : 'Choose one category, then up to three occupations in it. You can change these later.'
        }
      >
        {selectedOccupations.length ? (
          <View style={styles.chips}>
            {selectedOccupations.map((occupation) => (
              <Chip
                key={occupation.id}
                onClose={() => toggle(occupation.id)}
                closeIconAccessibilityLabel={`Remove ${occupation.name}`}
              >
                {occupation.name}
              </Chip>
            ))}
          </View>
        ) : null}
        <ErrorMessages messages={errors} />
      </SectionCard>

      {groups.length === 0 ? (
        <SectionCard
          title="No occupation options configured"
          description="Occupation choices are loaded from Vettly's occupation lookup service."
        />
      ) : (
        <>
          <Searchbar
            placeholder="Search occupations"
            value={query}
            onChangeText={setQuery}
            autoCorrect={false}
          />
          {visibleGroups.length === 0 ? (
            <SectionCard
              title="No matching occupations"
              description={`Nothing matches “${query.trim()}”. Try another word or clear the search.`}
            />
          ) : (
            <SectionCard style={styles.list}>
              {visibleGroups.map(({ category, occupations: items }) => (
                <List.Accordion
                  key={category}
                  title={category}
                  description={
                    selectedCategory === category
                      ? 'Selected category'
                      : `${items.length} occupation${items.length === 1 ? '' : 's'}`
                  }
                  left={(props) => <List.Icon {...props} icon="briefcase-outline" />}
                  expanded={searching || expanded === category}
                  onPress={() => setExpanded((current) => (current === category ? null : category))}
                >
                  {items.map((occupation) => {
                    const isSelected = selected.includes(occupation.id);
                    const blocked =
                      !isSelected &&
                      ((selectedCategory !== null && selectedCategory !== category) ||
                        selected.length >= MAX_OCCUPATIONS);
                    return (
                      <View key={occupation.id} style={blocked ? styles.blocked : undefined}>
                        <Checkbox.Item
                          mode="android"
                          label={occupation.name}
                          status={isSelected ? 'checked' : 'unchecked'}
                          onPress={() => toggle(occupation.id)}
                          position="leading"
                        />
                        {occupation.description ? (
                          <Text
                            variant="bodySmall"
                            style={[styles.description, { color: theme.colors.onSurfaceVariant }]}
                          >
                            {occupation.description}
                          </Text>
                        ) : null}
                      </View>
                    );
                  })}
                </List.Accordion>
              ))}
            </SectionCard>
          )}
        </>
      )}

      <View style={styles.actions}>
        <Button
          mode="outlined"
          icon="restore"
          onPress={() => {
            setSelected([]);
            setErrors([]);
          }}
          disabled={!selected.length || save.isLoading}
        >
          Clear
        </Button>
        <Button
          mode="contained"
          onPress={submit}
          loading={save.isLoading}
          disabled={!selected.length || save.isLoading}
        >
          Save and continue
        </Button>
      </View>
    </FormScroll>
  );
}

const styles = StyleSheet.create({
  chips: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing(1) },
  list: { paddingHorizontal: 0, paddingVertical: spacing(0.5), overflow: 'hidden' },
  blocked: { opacity: 0.5 },
  description: { paddingLeft: spacing(9), paddingRight: spacing(2), marginTop: -spacing(1) },
  actions: { flexDirection: 'row', justifyContent: 'flex-end', gap: spacing(1) },
});

import { router } from 'expo-router';
import { useFormik } from 'formik';
import { useState } from 'react';
import { StyleSheet, View } from 'react-native';
import { Button } from 'react-native-paper';
import * as yup from 'yup';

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
  addressTypes,
  useGetWorkerAddressQuery,
  useSaveWorkerAddressMutation,
  type AddressType,
  type WorkerAddress,
} from './addressApi';

// Vettly-fe workerAddressSchema and WorkerAddressSetupRequestDtoValidator.
const addressSchema = yup.object({
  latitude: yup
    .number()
    .min(-90, 'Latitude must be at least -90')
    .max(90, 'Latitude must be 90 or less'),
  longitude: yup
    .number()
    .min(-180, 'Longitude must be at least -180')
    .max(180, 'Longitude must be 180 or less'),
  location: yup
    .string()
    .trim()
    .required('Location is required')
    .max(250, 'Location must be 250 characters or fewer'),
  city: yup.string().trim().max(100, 'City must be 100 characters or fewer'),
  province: yup.string().trim().max(100, 'Province must be 100 characters or fewer'),
  addressType: yup
    .mixed<AddressType>()
    .oneOf(addressTypes.map((type) => type.value))
    .required(),
});

/** Step 2: address (Vettly-fe/src/pages/worker/address.tsx), as a plain form. */
export function AddressScreen() {
  const address = useGetWorkerAddressQuery(undefined, { refetchOnMountOrArgChange: true });

  if (address.isLoading) return <ScreenState kind="loading" label="Loading your address" />;
  if (address.isError && !isNotFound(address.error)) {
    return (
      <ScreenState
        kind="error"
        title="We couldn’t load your address"
        onRetry={() => void address.refetch()}
      />
    );
  }
  return <AddressForm saved={address.data} />;
}

function AddressForm({ saved }: { saved?: WorkerAddress }) {
  const dispatch = useAppDispatch();
  const [saveAddress] = useSaveWorkerAddressMutation();
  const [apiErrors, setApiErrors] = useState<string[]>([]);

  const form = useFormik<WorkerAddress>({
    initialValues: {
      // No maps here: coordinates aren't editable, so the saved ones are sent back unchanged,
      // or 0,0 at first, which is what the web sends without Google Maps configured.
      latitude: Number(saved?.latitude ?? 0),
      longitude: Number(saved?.longitude ?? 0),
      location: saved?.location ?? '',
      city: saved?.city ?? '',
      province: saved?.province ?? '',
      addressType: saved?.addressType ?? 'Home',
    },
    validationSchema: addressSchema,
    onSubmit: async (values) => {
      setApiErrors([]);
      try {
        // Invalidates 'Worker', which refetches the onboarding progress behind the hub.
        await saveAddress({
          ...values,
          location: values.location.trim(),
          city: values.city.trim(),
          province: values.province.trim(),
        }).unwrap();
        dispatch(toastShown({ messages: ['Your address was saved.'], severity: 'info' }));
        router.dismissTo('/onboarding');
      } catch (error) {
        setApiErrors(errorMessages(error, 'Your address could not be saved.'));
      }
    },
  });

  return (
    <FormScroll>
      <SectionCard
        title="Address"
        description="Add the address or service area connected to your worker profile."
      >
        <ErrorMessages messages={apiErrors} />
        <View>
          <FormTextField
            label="Location"
            placeholder="Enter your address"
            autoComplete="street-address"
            textContentType="fullStreetAddress"
            multiline
            {...formikField(form, 'location')}
          />
          <SelectField
            label="Address type"
            value={form.values.addressType}
            options={addressTypes}
            onChange={(value) => form.setFieldValue('addressType', value)}
          />
          <FormTextField
            label="City"
            autoComplete="postal-address-locality"
            textContentType="addressCity"
            {...formikField(form, 'city')}
          />
          <FormTextField
            label="Province"
            autoComplete="postal-address-region"
            textContentType="addressState"
            {...formikField(form, 'province')}
          />
        </View>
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
  actions: { flexDirection: 'row', justifyContent: 'flex-end', gap: spacing(1) },
});

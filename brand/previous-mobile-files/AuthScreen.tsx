import { Redirect, router, useLocalSearchParams } from 'expo-router';
import { useFormik } from 'formik';
import { useState } from 'react';
import { KeyboardAvoidingView, Platform, ScrollView, StyleSheet, View } from 'react-native';
import { Button, Divider, Text } from 'react-native-paper';

import { startSession, type AuthResponse } from '@/api';
import { ErrorMessages } from '@/components/ErrorMessages';
import { FormTextField, formikField } from '@/components/FormTextField';
import { useAppDispatch, useAppSelector } from '@/store';
import { spacing, useAppTheme } from '@/theme';

import {
  useGoogleLoginMutation,
  useLoginMutation,
  useRegisterWorkerMutation,
  WORKER_USER_TYPE,
} from './authApi';
import { authErrorMessage, googleAuthErrorMessage } from './authErrors';
import { selectAuthStatus } from './authSlice';
import { isGoogleSignInAvailable, requestGoogleIdToken } from './google';
import { safeReturnTo } from './returnTo';
import { loginSchema, registerSchema, type LoginValues, type RegisterValues } from './schemas';

type Mode = 'signin' | 'register';

/**
 * Google, email sign-in and worker registration (Vettly-fe's LoginForm and RegisterPasswordForm).
 * All land on `returnTo` when RequireAuth sent the user here, otherwise on the onboarding
 * checklist, which is where the web sends a worker too. A non-worker account is let in and then
 * shown the "use the web app" screen by RequireAuth.
 */
export function AuthScreen({ initialMode = 'signin' }: { initialMode?: Mode }) {
  const theme = useAppTheme();
  const dispatch = useAppDispatch();
  const status = useAppSelector(selectAuthStatus);
  const { returnTo } = useLocalSearchParams<{ returnTo?: string }>();
  const destination = safeReturnTo(returnTo) ?? '/onboarding';

  const [mode, setMode] = useState<Mode>(initialMode);
  const [error, setError] = useState('');
  const [googleError, setGoogleError] = useState('');
  const [googleBusy, setGoogleBusy] = useState(false);
  // Set once sign-in succeeds, so the "already signed in" redirect below doesn't race the
  // navigation to the destination.
  const [completing, setCompleting] = useState(false);

  const [login] = useLoginMutation();
  const [registerWorker] = useRegisterWorkerMutation();
  const [googleLogin] = useGoogleLoginMutation();

  const completeAuthentication = async (tokens: AuthResponse) => {
    setCompleting(true);
    try {
      await startSession(dispatch, tokens);
    } catch (sessionError) {
      setCompleting(false);
      throw sessionError;
    }
    router.replace(destination);
  };

  const showError = (failure: unknown) => setError(authErrorMessage(failure));

  const signInForm = useFormik<LoginValues>({
    initialValues: { email: '', password: '' },
    validationSchema: loginSchema,
    onSubmit: async (values, helpers) => {
      setError('');
      try {
        const tokens = await login({
          email: values.email.trim(),
          password: values.password,
        }).unwrap();
        await completeAuthentication(tokens);
      } catch (failure) {
        showError(failure);
        helpers.setFieldValue('password', '', false);
      }
    },
  });

  const registerForm = useFormik<RegisterValues>({
    initialValues: {
      firstName: '',
      lastName: '',
      email: '',
      phoneNumber: '',
      password: '',
      confirmPassword: '',
    },
    validationSchema: registerSchema,
    onSubmit: async (values, helpers) => {
      setError('');
      try {
        const tokens = await registerWorker({
          firstName: values.firstName.trim(),
          lastName: values.lastName.trim(),
          email: values.email.trim(),
          phoneNumber: values.phoneNumber.trim() || undefined,
          password: values.password,
          confirmPassword: values.confirmPassword,
        }).unwrap();
        await completeAuthentication(tokens);
      } catch (failure) {
        showError(failure);
        helpers.setFieldValue('password', '', false);
        helpers.setFieldValue('confirmPassword', '', false);
      }
    },
  });

  const emailBusy = signInForm.isSubmitting || registerForm.isSubmitting;
  const busy = emailBusy || googleBusy;

  // Signs a new Google user up as a worker, or signs an existing account in.
  const continueWithGoogle = async () => {
    if (busy) return;
    setGoogleBusy(true);
    setGoogleError('');
    setError('');
    try {
      const idToken = await requestGoogleIdToken();
      if (!idToken) return; // The user closed the account picker.
      const tokens = await googleLogin({ idToken, userType: WORKER_USER_TYPE }).unwrap();
      await completeAuthentication(tokens);
    } catch (failure) {
      setGoogleError(googleAuthErrorMessage(failure));
    } finally {
      setGoogleBusy(false);
    }
  };

  const switchMode = (next: Mode) => {
    setMode(next);
    setError('');
    setGoogleError('');
  };

  if (status === 'authenticated' && !completing) return <Redirect href={destination} />;

  return (
    <KeyboardAvoidingView
      style={[styles.flex, { backgroundColor: theme.colors.background }]}
      behavior={Platform.OS === 'ios' ? 'padding' : undefined}
    >
      <ScrollView contentContainerStyle={styles.content} keyboardShouldPersistTaps="handled">
        <Text variant="displaySmall" style={{ color: theme.colors.primary }}>
          Vettly
        </Text>
        <Text variant="headlineMedium" accessibilityRole="header">
          {mode === 'signin' ? 'Welcome back' : 'Create your worker account'}
        </Text>
        <Text
          variant="bodyLarge"
          style={[styles.subtitle, { color: theme.colors.onSurfaceVariant }]}
        >
          {mode === 'signin'
            ? 'Sign in to continue your verification.'
            : 'Get verified once and let employers find you.'}
        </Text>

        {isGoogleSignInAvailable && (
          <>
            <ErrorMessages messages={googleError ? [googleError] : []} />
            <Button
              mode="outlined"
              icon="google"
              onPress={continueWithGoogle}
              loading={googleBusy}
              disabled={busy}
              contentStyle={styles.buttonContent}
            >
              Continue with Google
            </Button>
            <View style={styles.dividerRow}>
              <Divider style={styles.flex} />
              <Text variant="bodySmall" style={{ color: theme.colors.onSurfaceVariant }}>
                or continue with email
              </Text>
              <Divider style={styles.flex} />
            </View>
          </>
        )}

        <ErrorMessages messages={error ? [error] : []} />

        {mode === 'signin' ? (
          <View>
            <FormTextField
              label="Email"
              autoCapitalize="none"
              autoCorrect={false}
              autoComplete="email"
              textContentType="emailAddress"
              keyboardType="email-address"
              returnKeyType="next"
              {...formikField(signInForm, 'email')}
            />
            <FormTextField
              label="Password"
              secure
              autoComplete="current-password"
              textContentType="password"
              returnKeyType="go"
              onSubmitEditing={() => signInForm.handleSubmit()}
              {...formikField(signInForm, 'password')}
            />
            <Button
              mode="contained"
              onPress={() => signInForm.handleSubmit()}
              loading={emailBusy}
              disabled={busy}
              contentStyle={styles.buttonContent}
              accessibilityLabel="Sign in with email"
            >
              Sign in
            </Button>
            <View style={styles.switchRow}>
              <Text variant="bodyMedium" style={{ color: theme.colors.onSurfaceVariant }}>
                New to Vettly?
              </Text>
              <Button mode="text" compact onPress={() => switchMode('register')} disabled={busy}>
                Create account
              </Button>
            </View>
          </View>
        ) : (
          <View>
            <FormTextField
              label="First name"
              autoComplete="given-name"
              textContentType="givenName"
              returnKeyType="next"
              {...formikField(registerForm, 'firstName')}
            />
            <FormTextField
              label="Last name"
              autoComplete="family-name"
              textContentType="familyName"
              returnKeyType="next"
              {...formikField(registerForm, 'lastName')}
            />
            <FormTextField
              label="Email"
              autoCapitalize="none"
              autoCorrect={false}
              autoComplete="email"
              textContentType="emailAddress"
              keyboardType="email-address"
              returnKeyType="next"
              {...formikField(registerForm, 'email')}
            />
            <FormTextField
              label="Phone number (optional)"
              keyboardType="phone-pad"
              autoComplete="tel"
              textContentType="telephoneNumber"
              returnKeyType="next"
              {...formikField(registerForm, 'phoneNumber')}
            />
            <FormTextField
              label="Password"
              secure
              autoComplete="new-password"
              textContentType="newPassword"
              returnKeyType="next"
              hint="At least 8 characters, with an uppercase letter, a lowercase letter and a number."
              {...formikField(registerForm, 'password')}
            />
            <FormTextField
              label="Confirm password"
              secure
              autoComplete="new-password"
              textContentType="newPassword"
              returnKeyType="go"
              onSubmitEditing={() => registerForm.handleSubmit()}
              {...formikField(registerForm, 'confirmPassword')}
            />
            <Button
              mode="contained"
              onPress={() => registerForm.handleSubmit()}
              loading={emailBusy}
              disabled={busy}
              contentStyle={styles.buttonContent}
            >
              Create my account
            </Button>
            <View style={styles.switchRow}>
              <Text variant="bodyMedium" style={{ color: theme.colors.onSurfaceVariant }}>
                Already have an account?
              </Text>
              <Button mode="text" compact onPress={() => switchMode('signin')} disabled={busy}>
                Sign in
              </Button>
            </View>
          </View>
        )}

        <Text variant="bodySmall" style={[styles.terms, { color: theme.colors.onSurfaceVariant }]}>
          By continuing, you agree to Vettly&apos;s terms of use and privacy policy.
        </Text>
      </ScrollView>
    </KeyboardAvoidingView>
  );
}

const styles = StyleSheet.create({
  flex: { flex: 1 },
  content: {
    flexGrow: 1,
    justifyContent: 'center',
    gap: spacing(2),
    padding: spacing(3),
    width: '100%',
    maxWidth: 480,
    alignSelf: 'center',
  },
  subtitle: { marginTop: -spacing(1) },
  buttonContent: { minHeight: 48 },
  dividerRow: { flexDirection: 'row', alignItems: 'center', gap: spacing(1.5) },
  switchRow: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'center',
    flexWrap: 'wrap',
    marginTop: spacing(1),
  },
  terms: { textAlign: 'center', marginTop: spacing(1) },
});

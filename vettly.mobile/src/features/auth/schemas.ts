import * as yup from 'yup';

// Vettly-fe/src/features/auth/schemas only checks a minimum length, but ASP.NET Identity
// (DatabaseServiceExtension) also requires a digit, a lowercase and an uppercase letter, so
// those are checked here instead of failing on submit.

export const loginSchema = yup.object({
  email: yup.string().trim().email('Enter a valid email address').required('Email is required'),
  password: yup.string().required('Password is required'),
});

export const registerSchema = yup.object({
  firstName: yup.string().trim().required('First name is required'),
  lastName: yup.string().trim().required('Last name is required'),
  email: yup.string().trim().email('Enter a valid email address').required('Email is required'),
  phoneNumber: yup.string().trim().default(''),
  password: yup
    .string()
    .required('Password is required')
    .min(8, 'Use at least 8 characters')
    .matches(/[A-Z]/, 'Add an uppercase letter')
    .matches(/[a-z]/, 'Add a lowercase letter')
    .matches(/[0-9]/, 'Add a number'),
  confirmPassword: yup
    .string()
    .required('Confirm your password')
    .oneOf([yup.ref('password')], 'Passwords must match'),
});

export type LoginValues = yup.InferType<typeof loginSchema>;
export type RegisterValues = yup.InferType<typeof registerSchema>;

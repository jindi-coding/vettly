import { zodResolver } from "@hookform/resolvers/zod";
import { useRouter } from "next/router";
import { useForm } from "react-hook-form";

import { Button } from "@/components/ui/button";
import { FormField } from "@/components/forms/FormField";
import {
  useRegisterIndividualEmployerMutation,
  useRegisterWorkerMutation
} from "@/features/auth/api/authApi";
import { registerSchema, type RegisterFormValues } from "@/features/auth/schemas/register.schema";
import { authActions } from "@/features/auth/store/authSlice";
import type { SelectableAuthRole } from "@/features/auth/types/auth.types";
import { getRedirectForRoles } from "@/features/auth/utils/roleRedirects";
import { useAppDispatch } from "@/store/hooks";

type RegisterPasswordFormProps = {
  selectedRole: Exclude<SelectableAuthRole, "admin">;
};

export function RegisterPasswordForm({ selectedRole }: RegisterPasswordFormProps) {
  const router = useRouter();
  const dispatch = useAppDispatch();
  const [registerWorker, { isLoading: isRegisteringWorker, error: workerError }] =
    useRegisterWorkerMutation();
  const [registerIndividualEmployer, { isLoading: isRegisteringEmployer, error: employerError }] =
    useRegisterIndividualEmployerMutation();
  const isLoading = selectedRole === "worker" ? isRegisteringWorker : isRegisteringEmployer;
  const error = selectedRole === "worker" ? workerError : employerError;
  const {
    register,
    handleSubmit,
    formState: { errors }
  } = useForm<RegisterFormValues>({
    resolver: zodResolver(registerSchema),
    defaultValues: {
      firstName: "",
      lastName: "",
      email: "",
      phoneNumber: "",
      password: "",
      confirmPassword: ""
    }
  });

  const onSubmit = handleSubmit(async (values) => {
    const payload = {
      ...values,
      firstName: values.firstName.trim(),
      lastName: values.lastName.trim(),
      email: values.email.trim(),
      phoneNumber: values.phoneNumber?.trim() || undefined
    };

    try {
      const session = await (selectedRole === "worker"
        ? registerWorker(payload).unwrap()
        : registerIndividualEmployer(payload).unwrap());

      dispatch(authActions.setSession(session));
      await router.push(getRedirectForRoles([selectedRole]));
    } catch {
      // RTK Query exposes the generic UI error through the mutation state.
    }
  });

  return (
    <form className="space-y-4" onSubmit={onSubmit}>
      <div className="grid gap-3 sm:grid-cols-2">
        <FormField
          id="firstName"
          label="First name"
          error={errors.firstName}
          {...register("firstName")}
        />
        <FormField
          id="lastName"
          label="Last name"
          error={errors.lastName}
          {...register("lastName")}
        />
      </div>
      <FormField
        id="email"
        label="Email"
        type="email"
        error={errors.email}
        {...register("email")}
      />
      <FormField
        id="phoneNumber"
        label="Phone number"
        type="tel"
        error={errors.phoneNumber}
        {...register("phoneNumber")}
      />
      <FormField
        id="password"
        label="Password"
        type="password"
        error={errors.password}
        {...register("password")}
      />
      <FormField
        id="confirmPassword"
        label="Confirm password"
        type="password"
        error={errors.confirmPassword}
        {...register("confirmPassword")}
      />
      {error ? (
        <p className="text-sm text-destructive">
          Unable to create that account. Check the details and try again.
        </p>
      ) : null}
      <Button className="w-full" disabled={isLoading} type="submit">
        {isLoading ? "Creating account" : "Create account"}
      </Button>
    </form>
  );
}

import { zodResolver } from "@hookform/resolvers/zod";
import { useRouter } from "next/router";
import { useForm } from "react-hook-form";

import { Button } from "@/components/ui/button";
import { FormField } from "@/components/forms/FormField";
import { useLoginMutation } from "@/features/auth/api/authApi";
import { loginSchema, type LoginFormValues } from "@/features/auth/schemas/login.schema";
import { authActions } from "@/features/auth/store/authSlice";
import { getRedirectForRoles } from "@/features/auth/utils/roleRedirects";
import { useAppDispatch } from "@/store/hooks";

export function LoginForm() {
  const router = useRouter();
  const dispatch = useAppDispatch();
  const [login, { isLoading, error }] = useLoginMutation();
  const {
    register,
    handleSubmit,
    formState: { errors }
  } = useForm<LoginFormValues>({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      email: "",
      password: ""
    }
  });

  const onSubmit = handleSubmit(async (values) => {
    try {
      const session = await login({
        ...values,
        email: values.email.trim()
      }).unwrap();
      dispatch(authActions.setSession(session));
      await router.push(getRedirectForRoles(session.user.roles));
    } catch {
      // RTK Query exposes the generic UI error through the mutation state.
    }
  });

  return (
    <form className="space-y-4" onSubmit={onSubmit}>
      <FormField
        id="email"
        label="Email"
        type="email"
        error={errors.email}
        {...register("email")}
      />
      <FormField
        id="password"
        label="Password"
        type="password"
        error={errors.password}
        {...register("password")}
      />
      {error ? (
        <p className="text-sm text-destructive">Unable to sign in with those credentials.</p>
      ) : null}
      <Button className="w-full" disabled={isLoading} type="submit">
        {isLoading ? "Signing in" : "Sign in"}
      </Button>
    </form>
  );
}

"use client";

import { useState } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { useAuth, isApiError } from "@/lib/auth-context";
import { AuthShell } from "@/components/auth/AuthShell";
import { AuthField } from "@/components/auth/AuthField";
import { AuthButton } from "@/components/auth/AuthButton";
import { PasswordStrengthMeter } from "@/components/auth/PasswordStrengthMeter";
import { icons } from "@/lib/icons";

const schema = z.object({
  fullName: z.string().min(2, "Enter your full name.").max(50),
  email: z.string().email("Enter a valid email address."),
  password: z.string().min(10, "Password must be at least 10 characters."),
});
type FormValues = z.infer<typeof schema>;

export default function RegisterPage() {
  const { register: registerAccount, login } = useAuth();
  const router = useRouter();
  const [serverError, setServerError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  const {
    register,
    handleSubmit,
    watch,
    formState: { errors },
  } = useForm<FormValues>({ resolver: zodResolver(schema) });

  const password = watch("password", "");

  const onSubmit = async (values: FormValues) => {
    setServerError(null);
    setSubmitting(true);
    try {
      await registerAccount(values.email, values.fullName, values.password);
      await login(values.email, values.password);
      router.push("/dashboard");
    } catch (err) {
      setServerError(isApiError(err) ? Object.values(err.fieldErrors).flat().join(" ") || err.message : "Unable to create account.");
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <AuthShell
      eyebrow="Get started"
      title="Create your Bazaar account."
      subtitle="Browse the catalog, save a cart, and track every order from checkout to delivery."
    >
      <h2 className="font-[family-name:var(--font-display)] text-2xl font-medium tracking-tight">Create an account</h2>

      {serverError && (
        <div className="mt-5 rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">{serverError}</div>
      )}

      <form className="mt-6 flex flex-col gap-4" onSubmit={handleSubmit(onSubmit)}>
        <AuthField label="Full name" required icon={icons.account} error={errors.fullName?.message} {...register("fullName")} />
        <AuthField label="Email" type="email" required icon={icons.email} error={errors.email?.message} {...register("email")} />
        <div>
          <AuthField label="Password" type="password" required icon={icons.password} error={errors.password?.message} {...register("password")} />
          <div className="mt-2">
            <PasswordStrengthMeter password={password} />
          </div>
        </div>
        <AuthButton type="submit" loading={submitting} className="mt-2">
          Create account
        </AuthButton>
      </form>

      <p className="mt-8 text-sm text-[var(--mist)]">
        Already have an account?{" "}
        <Link href="/login" className="font-medium text-[var(--mint)] hover:underline">
          Sign in
        </Link>
      </p>
    </AuthShell>
  );
}

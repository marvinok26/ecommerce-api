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
import { icons } from "@/lib/icons";

const schema = z.object({
  email: z.string().email("Enter a valid email address."),
  password: z.string().min(1, "Password is required."),
});
type FormValues = z.infer<typeof schema>;

export default function LoginPage() {
  const { login } = useAuth();
  const router = useRouter();
  const [serverError, setServerError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<FormValues>({ resolver: zodResolver(schema) });

  const onSubmit = async (values: FormValues) => {
    setServerError(null);
    setSubmitting(true);
    try {
      await login(values.email, values.password);
      router.push("/dashboard");
    } catch (err) {
      setServerError(isApiError(err) ? err.message : "Unable to sign in.");
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <AuthShell
      eyebrow="Welcome back"
      title="Sign in to your Bazaar."
      subtitle="Your cart, your orders, your account — right where you left them."
    >
      <h2 className="font-[family-name:var(--font-display)] text-2xl font-medium tracking-tight">Sign in</h2>

      {serverError && (
        <div className="mt-5 rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">{serverError}</div>
      )}

      <form className="mt-6 flex flex-col gap-4" onSubmit={handleSubmit(onSubmit)}>
        <AuthField label="Email" type="email" required icon={icons.email} error={errors.email?.message} {...register("email")} />
        <AuthField label="Password" type="password" required icon={icons.password} error={errors.password?.message} {...register("password")} />
        <AuthButton type="submit" loading={submitting} className="mt-2">
          Sign in
        </AuthButton>
      </form>

      <p className="mt-8 text-sm text-[var(--mist)]">
        New to Bazaar?{" "}
        <Link href="/register" className="font-medium text-[var(--mint)] hover:underline">
          Create an account
        </Link>
      </p>
    </AuthShell>
  );
}

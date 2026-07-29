"use client";

import Link from "next/link";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { icons } from "@/lib/icons";
import { JourneyTrail } from "@/components/landing/JourneyTrail";

/** Shared split-screen scaffold for every auth page (login, register) — carries the same
 * ink/gold/mint "Bazaar" tokens and order-journey signature as the landing page. */
export function AuthShell({
  eyebrow,
  title,
  subtitle,
  children,
}: {
  eyebrow: string;
  title: string;
  subtitle: string;
  children: React.ReactNode;
}) {
  return (
    <div className="font-[family-name:var(--font-body)]">
      <div className="flex min-h-screen">
        <div className="relative hidden w-[42%] flex-col justify-between overflow-hidden bg-[var(--ink)] px-12 py-10 text-[var(--paper)] lg:flex">
          <Link href="/" className="flex items-center gap-2 font-[family-name:var(--font-display)] text-lg font-semibold">
            <FontAwesomeIcon icon={icons.brand} className="text-[var(--gold)]" />
            Bazaar
          </Link>

          <div>
            <p className="font-[family-name:var(--font-mono-ui)] text-xs font-medium uppercase tracking-[0.2em] text-[var(--gold)]">
              {eyebrow}
            </p>
            <h1 className="mt-4 max-w-sm font-[family-name:var(--font-display)] text-4xl font-medium leading-[1.1] tracking-tight">
              {title}
            </h1>
            <p className="mt-4 max-w-sm text-[var(--paper)]/70">{subtitle}</p>
            <div className="mt-8 max-w-[12rem] text-[var(--mint)]">
              <JourneyTrail className="h-14 w-full opacity-90" />
            </div>
          </div>

          <p className="font-[family-name:var(--font-mono-ui)] text-xs tracking-wide text-[var(--paper)]/50">
            15-min access tokens · idle-timeout auto sign-out
          </p>
        </div>

        <div className="flex flex-1 flex-col justify-center bg-[var(--paper)] px-6 py-16 text-[var(--ink)] sm:px-12">
          <div className="mx-auto w-full max-w-sm">
            <Link href="/" className="mb-8 flex items-center gap-2 font-[family-name:var(--font-display)] text-lg font-semibold lg:hidden">
              <FontAwesomeIcon icon={icons.brand} className="text-[var(--gold)]" />
              Bazaar
            </Link>
            {children}
          </div>
        </div>
      </div>
    </div>
  );
}

"use client";

import { useEffect } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { useAuth } from "@/lib/auth-context";
import { icons } from "@/lib/icons";
import { JourneyTrail } from "@/components/landing/JourneyTrail";

const features = [
  {
    eyebrow: "Catalog",
    title: "Browse, filter, and find it fast",
    body: "Products are searchable by name, category, and price range, with real-time stock shown on every listing — no surprises at checkout.",
    mock: <CatalogMock />,
  },
  {
    eyebrow: "Checkout",
    title: "One cart, one authenticated checkout",
    body: "Product management, cart, and payment all sit behind a single authenticated API. Stock is checked and reserved the moment an order is placed.",
    mock: <CheckoutMock />,
  },
  {
    eyebrow: "Order tracking",
    title: "Every order, tracked end to end",
    body: "Pending, paid, shipped, delivered — payments settle through a webhook built to be safe to retry, so a network hiccup never double-charges or double-ships.",
    mock: <TrackingMock />,
  },
];

const securityPoints = [
  "Role-based access control for Admin and Customer accounts",
  "15-minute access tokens with idle-timeout auto sign-out",
  "Rate limiting on login, checkout, and the payment webhook",
  "Product images stored in Azure Blob Storage, never on the API server",
  "Idempotent payment settlement — safe even if a webhook is retried",
];

function CatalogMock() {
  const items = [
    { name: "Wireless Headphones", price: "$149.99" },
    { name: "27\" 4K Monitor", price: "$329.00" },
    { name: "Mechanical Keyboard", price: "$89.50" },
  ];
  return (
    <div className="rounded-2xl border border-[var(--mist)]/20 bg-white p-5 shadow-[0_20px_50px_-25px_rgba(27,27,58,0.35)]">
      {items.map((item) => (
        <div key={item.name} className="flex items-center justify-between border-b border-[var(--mist)]/10 py-2.5 last:border-0">
          <span className="text-sm text-[var(--ink)]/80">{item.name}</span>
          <span className="text-sm font-medium text-[var(--ink)]">{item.price}</span>
        </div>
      ))}
    </div>
  );
}

function CheckoutMock() {
  return (
    <div className="rounded-2xl border border-[var(--mist)]/20 bg-white p-5 shadow-[0_20px_50px_-25px_rgba(27,27,58,0.35)]">
      <p className="mb-3 text-xs font-medium uppercase tracking-wider text-[var(--mist)]">Order summary</p>
      <div className="flex items-center justify-between text-sm">
        <span className="text-[var(--ink)]/70">Subtotal</span>
        <span className="font-medium text-[var(--ink)]">$268.49</span>
      </div>
      <div className="mt-3 rounded-lg bg-[var(--mint)]/10 px-3 py-2 text-xs font-medium text-[var(--mint)]">
        In stock — ready to ship
      </div>
    </div>
  );
}

function TrackingMock() {
  return (
    <div className="rounded-2xl border border-[var(--mist)]/20 bg-white p-6 shadow-[0_20px_50px_-25px_rgba(27,27,58,0.35)]">
      <div className="text-[var(--mint)]">
        <JourneyTrail className="h-16 w-full" />
      </div>
    </div>
  );
}

export default function LandingPage() {
  const { user, loading } = useAuth();
  const router = useRouter();

  useEffect(() => {
    if (!loading && user) router.replace("/dashboard");
  }, [loading, user, router]);

  return (
    <div className="bg-[var(--paper)] text-[var(--ink)]">
      <header className="mx-auto flex max-w-6xl items-center justify-between px-6 py-6">
        <div className="flex items-center gap-2 font-[family-name:var(--font-display)] text-lg font-semibold">
          <FontAwesomeIcon icon={icons.brand} className="text-[var(--gold)]" />
          Bazaar
        </div>
        <nav className="hidden items-center gap-8 text-sm text-[var(--ink)]/70 md:flex">
          <a href="#features" className="hover:text-[var(--ink)]">Features</a>
          <a href="#security" className="hover:text-[var(--ink)]">Security</a>
        </nav>
        <div className="flex items-center gap-3">
          <Link href="/login" className="text-sm font-medium text-[var(--ink)]/70 hover:text-[var(--ink)]">
            Log in
          </Link>
          <Link
            href="/register"
            className="rounded-full bg-[var(--ink)] px-5 py-2.5 text-sm font-medium text-[var(--paper)] transition-transform hover:scale-[1.03]"
          >
            Create account
          </Link>
        </div>
      </header>

      <section className="mx-auto max-w-4xl px-6 pb-20 pt-12 text-center sm:pt-20">
        <p className="font-[family-name:var(--font-mono-ui)] text-xs font-medium uppercase tracking-[0.2em] text-[var(--gold)]">
          A storefront that shows its work
        </p>
        <h1 className="mt-5 font-[family-name:var(--font-display)] text-5xl font-medium leading-[1.05] tracking-tight sm:text-6xl">
          From cart to doorstep,
          <br />tracked the whole way.
        </h1>

        <div className="mx-auto mt-8 max-w-[12rem] text-[var(--mint)]">
          <JourneyTrail className="h-14 w-full" />
        </div>

        <p className="mx-auto mt-6 max-w-xl text-lg text-[var(--mist)]">
          Product catalog, cart, and payment behind a single authenticated API — with stock
          checked at checkout and every order status visible in real time.
        </p>

        <div className="mt-9 flex flex-col items-center justify-center gap-3 sm:flex-row">
          <Link
            href="/register"
            className="w-full rounded-full bg-[var(--gold)] px-7 py-3.5 text-sm font-semibold text-[var(--ink)] shadow-[0_12px_30px_-10px_rgba(245,166,35,0.6)] transition-transform hover:scale-[1.03] sm:w-auto"
          >
            Start shopping
          </Link>
          <Link
            href="/login"
            className="w-full rounded-full border border-[var(--ink)]/15 px-7 py-3.5 text-sm font-medium text-[var(--ink)] transition-colors hover:bg-[var(--ink)]/5 sm:w-auto"
          >
            Log in
          </Link>
        </div>
      </section>

      <section id="features" className="mx-auto max-w-6xl px-6 py-24">
        <p className="font-[family-name:var(--font-mono-ui)] text-xs font-medium uppercase tracking-[0.2em] text-[var(--gold)]">Features</p>
        <h2 className="mt-3 max-w-lg font-[family-name:var(--font-display)] text-3xl font-medium tracking-tight sm:text-4xl">
          Everything a modern storefront needs
        </h2>

        <div className="mt-16 flex flex-col gap-20">
          {features.map((f, i) => (
            <div key={f.title} className={`flex flex-col items-center gap-10 md:flex-row ${i % 2 === 1 ? "md:flex-row-reverse" : ""}`}>
              <div className="flex-1">
                <p className="font-[family-name:var(--font-mono-ui)] text-xs font-medium uppercase tracking-[0.2em] text-[var(--mint)]">{f.eyebrow}</p>
                <h3 className="mt-3 font-[family-name:var(--font-display)] text-2xl font-medium tracking-tight sm:text-3xl">{f.title}</h3>
                <p className="mt-4 max-w-md text-[var(--mist)]">{f.body}</p>
              </div>
              <div className="w-full flex-1">{f.mock}</div>
            </div>
          ))}
        </div>
      </section>

      <section id="security" className="bg-[var(--ink)] py-24 text-[var(--paper)]">
        <div className="mx-auto max-w-4xl px-6 text-center">
          <p className="font-[family-name:var(--font-mono-ui)] text-xs font-medium uppercase tracking-[0.2em] text-[var(--gold)]">Security</p>
          <h2 className="mt-3 font-[family-name:var(--font-display)] text-3xl font-medium tracking-tight sm:text-4xl">
            Built in, not bolted on
          </h2>
          <ul className="mx-auto mt-10 flex max-w-xl flex-col gap-4 text-left">
            {securityPoints.map((point) => (
              <li key={point} className="flex items-start gap-3 rounded-xl border border-white/10 px-5 py-4">
                <FontAwesomeIcon icon={icons.admin} className="mt-0.5 shrink-0 text-[var(--gold)]" />
                <span className="text-[var(--paper)]/85">{point}</span>
              </li>
            ))}
          </ul>
        </div>
      </section>

      <section className="mx-auto max-w-3xl px-6 py-24 text-center">
        <h2 className="font-[family-name:var(--font-display)] text-3xl font-medium tracking-tight sm:text-4xl">
          Ready to start shopping?
        </h2>
        <div className="mt-8 flex flex-col items-center justify-center gap-3 sm:flex-row">
          <Link
            href="/register"
            className="w-full rounded-full bg-[var(--gold)] px-7 py-3.5 text-sm font-semibold text-[var(--ink)] shadow-[0_12px_30px_-10px_rgba(245,166,35,0.6)] transition-transform hover:scale-[1.03] sm:w-auto"
          >
            Create account
          </Link>
        </div>
      </section>

      <footer className="border-t border-[var(--ink)]/8 px-6 py-8 text-sm text-[var(--mist)]">
        <div className="mx-auto flex max-w-6xl flex-wrap items-center justify-between gap-4">
          <span>&copy; {new Date().getFullYear()} Bazaar</span>
          <div className="flex items-center gap-4">
            <a href="https://github.com" target="_blank" rel="noreferrer" aria-label="GitHub" className="hover:text-[var(--ink)]">
              <FontAwesomeIcon icon={icons.github} size="lg" />
            </a>
            <a href="https://linkedin.com" target="_blank" rel="noreferrer" aria-label="LinkedIn" className="hover:text-[var(--ink)]">
              <FontAwesomeIcon icon={icons.linkedin} size="lg" />
            </a>
            <a href="https://x.com" target="_blank" rel="noreferrer" aria-label="X (Twitter)" className="hover:text-[var(--ink)]">
              <FontAwesomeIcon icon={icons.twitter} size="lg" />
            </a>
          </div>
        </div>
      </footer>
    </div>
  );
}

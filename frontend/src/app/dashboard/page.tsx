"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { RequireAuth } from "@/components/RequireAuth";
import { AdminOverviewSection } from "@/components/admin/AdminOverviewSection";
import { useAuth } from "@/lib/auth-context";
import { api } from "@/lib/api-client";
import { icons } from "@/lib/icons";
import type { Cart, PagedResult } from "@/types/api";

function useOrderCount(status?: string) {
  const [count, setCount] = useState<number | null>(null);

  useEffect(() => {
    let cancelled = false;
    api
      .get<PagedResult<unknown>>("/api/v1/orders", { page: 1, pageSize: 1, status })
      .then((r) => !cancelled && setCount(r.totalCount))
      .catch(() => !cancelled && setCount(null));
    return () => {
      cancelled = true;
    };
  }, [status]);

  return count;
}

function DashboardHeader() {
  const { user } = useAuth();
  return (
    <div>
      <h1 className="text-xl font-semibold text-slate-900 dark:text-white">Welcome back, {user?.fullName}</h1>
      <p className="text-sm text-slate-500 dark:text-slate-400">Signed in as {user?.roles.join(", ")}</p>
    </div>
  );
}

function CustomerDashboard() {
  const [cart, setCart] = useState<Cart | null>(null);
  const orderCount = useOrderCount();

  useEffect(() => {
    api.get<Cart>("/api/v1/cart").then(setCart);
  }, []);

  const cards = [
    { label: "Items in cart", value: cart?.items.length ?? "—", icon: icons.cart, href: "/cart" },
    { label: "My orders", value: orderCount ?? "—", icon: icons.orders, href: "/orders" },
  ];

  return (
    <>
      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
        {cards.map((card) => (
          <Link
            key={card.label}
            href={card.href}
            className="flex items-center gap-4 rounded-2xl border border-slate-200 bg-white p-5 shadow-sm transition-shadow hover:shadow-md dark:border-slate-800 dark:bg-slate-900"
          >
            <div className="flex h-12 w-12 items-center justify-center rounded-xl bg-sky-50 text-sky-600 dark:bg-sky-500/10">
              <FontAwesomeIcon icon={card.icon} className="text-xl" />
            </div>
            <div>
              <p className="text-2xl font-semibold text-slate-900 dark:text-white">{card.value}</p>
              <p className="text-sm text-slate-500 dark:text-slate-400">{card.label}</p>
            </div>
          </Link>
        ))}
      </div>

      <div className="rounded-2xl border border-slate-200 bg-white p-5 dark:border-slate-800 dark:bg-slate-900">
        <h2 className="mb-3 text-sm font-semibold text-slate-700 dark:text-slate-200">Quick actions</h2>
        <div className="flex flex-wrap gap-3">
          <Link href="/products" className="rounded-lg bg-sky-600 px-4 py-2 text-sm font-medium text-white hover:bg-sky-700">
            Browse products
          </Link>
          <Link href="/orders" className="rounded-lg border border-slate-300 px-4 py-2 text-sm font-medium text-slate-700 hover:bg-slate-50 dark:border-slate-700 dark:text-slate-200 dark:hover:bg-slate-800">
            View order history
          </Link>
        </div>
      </div>
    </>
  );
}

function DashboardContent() {
  const { hasRole } = useAuth();

  return (
    <div className="flex flex-col gap-6">
      <DashboardHeader />
      {hasRole("Admin") ? <AdminOverviewSection /> : <CustomerDashboard />}
    </div>
  );
}

export default function DashboardPage() {
  return (
    <RequireAuth>
      <DashboardContent />
    </RequireAuth>
  );
}

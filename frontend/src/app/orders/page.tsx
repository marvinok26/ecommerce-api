"use client";

import { useCallback, useEffect, useState } from "react";
import Link from "next/link";
import { RequireAuth } from "@/components/RequireAuth";
import { Pagination } from "@/components/Pagination";
import { useAuth } from "@/lib/auth-context";
import { api } from "@/lib/api-client";
import type { Order, OrderStatus, PagedResult } from "@/types/api";

const ORDER_STATUSES: OrderStatus[] = ["Pending", "PaymentProcessing", "Paid", "PaymentFailed", "Shipped", "Delivered", "Cancelled"];

const statusStyles: Record<OrderStatus, string> = {
  Pending: "bg-amber-100 text-amber-700 dark:bg-amber-500/20 dark:text-amber-300",
  PaymentProcessing: "bg-sky-100 text-sky-700 dark:bg-sky-500/20 dark:text-sky-300",
  Paid: "bg-emerald-100 text-emerald-700 dark:bg-emerald-500/20 dark:text-emerald-300",
  PaymentFailed: "bg-red-100 text-red-700 dark:bg-red-500/20 dark:text-red-300",
  Shipped: "bg-purple-100 text-purple-700 dark:bg-purple-500/20 dark:text-purple-300",
  Delivered: "bg-emerald-100 text-emerald-700 dark:bg-emerald-500/20 dark:text-emerald-300",
  Cancelled: "bg-slate-200 text-slate-700 dark:bg-slate-700 dark:text-slate-300",
};

function OrdersContent() {
  const { hasRole } = useAuth();
  const [result, setResult] = useState<PagedResult<Order> | null>(null);
  const [status, setStatus] = useState<OrderStatus | "">("");
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(10);

  const load = useCallback(() => {
    api.get<PagedResult<Order>>("/api/v1/orders", { page, pageSize, status: status || undefined }).then(setResult);
  }, [page, pageSize, status]);

  useEffect(() => {
    load();
  }, [load]);

  return (
    <div className="flex flex-col gap-6">
      <h1 className="text-xl font-semibold text-slate-900 dark:text-white">{hasRole("Admin") ? "All orders" : "My orders"}</h1>

      <select
        className="w-fit rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm dark:border-slate-700 dark:bg-slate-900 dark:text-slate-100"
        value={status}
        onChange={(e) => {
          setPage(1);
          setStatus(e.target.value as OrderStatus | "");
        }}
      >
        <option value="">All statuses</option>
        {ORDER_STATUSES.map((s) => (
          <option key={s} value={s}>{s}</option>
        ))}
      </select>

      <div className="overflow-hidden rounded-xl border border-slate-200 bg-white dark:border-slate-800 dark:bg-slate-900">
        <div className="overflow-x-auto">
          <table className="w-full text-left text-sm">
            <thead className="border-b border-slate-200 bg-slate-50 text-xs uppercase text-slate-500 dark:border-slate-800 dark:bg-slate-800/50 dark:text-slate-400">
              <tr>
                <th className="px-4 py-3">Order</th>
                <th className="px-4 py-3">Placed</th>
                <th className="px-4 py-3">Items</th>
                <th className="px-4 py-3">Total</th>
                <th className="px-4 py-3">Status</th>
              </tr>
            </thead>
            <tbody>
              {result?.items.map((order) => (
                <tr key={order.id} className="border-b border-slate-100 last:border-0 dark:border-slate-800">
                  <td className="px-4 py-3">
                    <Link href={`/orders/${order.id}`} className="font-medium text-sky-600 hover:underline">
                      {order.orderNumber}
                    </Link>
                  </td>
                  <td className="px-4 py-3 text-slate-500 dark:text-slate-400">
                    {new Date(order.createdAtUtc).toLocaleDateString([], { dateStyle: "medium" })}
                  </td>
                  <td className="px-4 py-3 text-slate-500 dark:text-slate-400">{order.items.length}</td>
                  <td className="px-4 py-3 text-slate-700 dark:text-slate-200">${order.total.toFixed(2)}</td>
                  <td className="px-4 py-3">
                    <span className={`rounded-full px-2.5 py-1 text-xs font-medium ${statusStyles[order.status]}`}>{order.status}</span>
                  </td>
                </tr>
              ))}
              {result?.items.length === 0 && (
                <tr>
                  <td colSpan={5} className="px-4 py-8 text-center text-slate-400">
                    No orders found.
                  </td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
        {result && (
          <Pagination
            result={result}
            pageSize={pageSize}
            onPageChange={setPage}
            onPageSizeChange={(size) => {
              setPage(1);
              setPageSize(size);
            }}
          />
        )}
      </div>
    </div>
  );
}

export default function OrdersPage() {
  return (
    <RequireAuth crumbs={[{ label: "Orders" }]}>
      <OrdersContent />
    </RequireAuth>
  );
}

"use client";

import { useCallback, useEffect, useState } from "react";
import { useParams } from "next/navigation";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { RequireAuth } from "@/components/RequireAuth";
import { Button } from "@/components/Button";
import { JourneyTrail } from "@/components/landing/JourneyTrail";
import { useAuth } from "@/lib/auth-context";
import { useToast } from "@/lib/toast-context";
import { api, ApiError } from "@/lib/api-client";
import { icons } from "@/lib/icons";
import type { Order, OrderStatus, Payment } from "@/types/api";

const STATUS_LABEL: Record<OrderStatus, string> = {
  Pending: "Awaiting payment",
  PaymentProcessing: "Processing payment",
  Paid: "Payment received",
  PaymentFailed: "Payment failed",
  Shipped: "Shipped",
  Delivered: "Delivered",
  Cancelled: "Cancelled",
};

function OrderDetailContent() {
  const params = useParams<{ id: string }>();
  const { hasRole } = useAuth();
  const { notify } = useToast();
  const [order, setOrder] = useState<Order | null>(null);
  const [payment, setPayment] = useState<Payment | null>(null);
  const [busy, setBusy] = useState(false);

  const load = useCallback(() => {
    api.get<Order>(`/api/v1/orders/${params.id}`).then(setOrder);
    api.get<Payment>(`/api/v1/payments/by-order/${params.id}`).then(setPayment).catch(() => setPayment(null));
  }, [params.id]);

  useEffect(() => {
    load();
  }, [load]);

  const simulatePayment = async (succeeded: boolean) => {
    if (!payment) return;
    setBusy(true);
    try {
      const res = await fetch("/api/simulate-payment", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
          idempotencyKey: payment.idempotencyKey,
          succeeded,
          providerReference: `sim-${Date.now()}`,
          failureReason: succeeded ? null : "Simulated decline",
        }),
      });
      if (!res.ok) throw new Error("Payment simulation failed");
      notify(succeeded ? "Payment succeeded." : "Payment failed.", succeeded ? "success" : "error");
      load();
    } catch {
      notify("Unable to simulate payment.", "error");
    } finally {
      setBusy(false);
    }
  };

  const updateStatus = async (status: OrderStatus) => {
    setBusy(true);
    try {
      await api.patch(`/api/v1/orders/${params.id}/status`, { status });
      notify(`Order marked as ${status.toLowerCase()}.`, "success");
      load();
    } catch (err) {
      notify(err instanceof ApiError ? err.message : "Unable to update order.", "error");
    } finally {
      setBusy(false);
    }
  };

  if (!order) return <FontAwesomeIcon icon={icons.spinner} className="animate-spin text-2xl text-sky-600" />;

  return (
    <div className="flex flex-col gap-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-xl font-semibold text-slate-900 dark:text-white">{order.orderNumber}</h1>
          <p className="text-sm text-slate-500 dark:text-slate-400">
            Placed {new Date(order.createdAtUtc).toLocaleString([], { dateStyle: "medium", timeStyle: "short" })}
          </p>
        </div>
        <span className="rounded-full bg-slate-100 px-3 py-1.5 text-sm font-medium text-slate-700 dark:bg-slate-800 dark:text-slate-200">
          {STATUS_LABEL[order.status]}
        </span>
      </div>

      <div className="rounded-2xl border border-slate-200 bg-white p-6 dark:border-slate-800 dark:bg-slate-900">
        <div className="text-sky-600">
          <JourneyTrail className="h-12 w-full max-w-xs" />
        </div>
      </div>

      <div className="grid grid-cols-1 gap-6 lg:grid-cols-3">
        <div className="lg:col-span-2">
          <div className="overflow-hidden rounded-xl border border-slate-200 bg-white dark:border-slate-800 dark:bg-slate-900">
            <table className="w-full text-left text-sm">
              <thead className="border-b border-slate-200 bg-slate-50 text-xs uppercase text-slate-500 dark:border-slate-800 dark:bg-slate-800/50 dark:text-slate-400">
                <tr>
                  <th className="px-4 py-3">Product</th>
                  <th className="px-4 py-3">Unit price</th>
                  <th className="px-4 py-3">Quantity</th>
                  <th className="px-4 py-3">Line total</th>
                </tr>
              </thead>
              <tbody>
                {order.items.map((item) => (
                  <tr key={item.id} className="border-b border-slate-100 last:border-0 dark:border-slate-800">
                    <td className="px-4 py-3 text-slate-700 dark:text-slate-200">{item.productName}</td>
                    <td className="px-4 py-3 text-slate-500 dark:text-slate-400">${item.unitPrice.toFixed(2)}</td>
                    <td className="px-4 py-3 text-slate-500 dark:text-slate-400">{item.quantity}</td>
                    <td className="px-4 py-3 text-slate-700 dark:text-slate-200">${item.lineTotal.toFixed(2)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          {hasRole("Admin") && (
            <div className="mt-4 flex flex-wrap gap-2">
              {order.status === "Paid" && (
                <Button variant="secondary" icon={icons.shipping} onClick={() => updateStatus("Shipped")} loading={busy}>
                  Mark as shipped
                </Button>
              )}
              {order.status === "Shipped" && (
                <Button variant="secondary" icon={icons.confirm} onClick={() => updateStatus("Delivered")} loading={busy}>
                  Mark as delivered
                </Button>
              )}
            </div>
          )}
        </div>

        <div className="flex flex-col gap-4">
          <div className="rounded-2xl border border-slate-200 bg-white p-5 dark:border-slate-800 dark:bg-slate-900">
            <h2 className="mb-3 text-sm font-semibold text-slate-700 dark:text-slate-200">Shipping to</h2>
            <p className="text-sm text-slate-600 dark:text-slate-300">{order.shippingFullName}</p>
            <p className="text-sm text-slate-500 dark:text-slate-400">{order.shippingPhone}</p>
            <p className="text-sm text-slate-500 dark:text-slate-400">
              {order.shippingAddressLine1}
              {order.shippingAddressLine2 && `, ${order.shippingAddressLine2}`}
            </p>
            <p className="text-sm text-slate-500 dark:text-slate-400">{order.shippingCity}</p>
          </div>

          <div className="rounded-2xl border border-slate-200 bg-white p-5 dark:border-slate-800 dark:bg-slate-900">
            <h2 className="mb-3 text-sm font-semibold text-slate-700 dark:text-slate-200">Payment</h2>
            <div className="flex items-center justify-between text-sm">
              <span className="text-slate-500 dark:text-slate-400">Total</span>
              <span className="font-semibold text-slate-900 dark:text-white">${order.total.toFixed(2)}</span>
            </div>
            {payment && (
              <p className="mt-2 text-sm text-slate-500 dark:text-slate-400">Status: {payment.status}</p>
            )}
            {payment?.status === "Pending" && !hasRole("Admin") && (
              <div className="mt-4 flex flex-col gap-2">
                <p className="text-xs text-slate-400">
                  Demo checkout: simulate the payment gateway settling this charge.
                </p>
                <Button icon={icons.payment} loading={busy} onClick={() => simulatePayment(true)}>
                  Simulate successful payment
                </Button>
                <Button variant="secondary" loading={busy} onClick={() => simulatePayment(false)}>
                  Simulate declined payment
                </Button>
              </div>
            )}
            {payment?.status === "Failed" && (
              <p className="mt-2 text-xs text-red-600">{payment.failureReason}</p>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}

export default function OrderDetailPage() {
  return (
    <RequireAuth crumbs={[{ label: "Orders", href: "/orders" }, { label: "Order details" }]}>
      <OrderDetailContent />
    </RequireAuth>
  );
}

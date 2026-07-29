"use client";

import { useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import { RequireAuth } from "@/components/RequireAuth";
import { Button } from "@/components/Button";
import { Input } from "@/components/Input";
import { PhoneNumberField } from "@/components/PhoneNumberField";
import { useToast } from "@/lib/toast-context";
import { api, ApiError } from "@/lib/api-client";
import { icons } from "@/lib/icons";
import type { Cart, Order } from "@/types/api";

function CheckoutContent() {
  const { notify } = useToast();
  const router = useRouter();
  const [cart, setCart] = useState<Cart | null>(null);
  const [phone, setPhone] = useState<string | undefined>();
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [form, setForm] = useState({ shippingFullName: "", shippingAddressLine1: "", shippingAddressLine2: "", shippingCity: "" });

  useEffect(() => {
    api.get<Cart>("/api/v1/cart").then(setCart);
  }, []);

  const onSubmit = async () => {
    setSubmitting(true);
    setError(null);
    try {
      const order = await api.post<Order>("/api/v1/orders", {
        shippingFullName: form.shippingFullName,
        shippingPhone: phone,
        shippingAddressLine1: form.shippingAddressLine1,
        shippingAddressLine2: form.shippingAddressLine2 || null,
        shippingCity: form.shippingCity,
      });
      notify("Order placed.", "success");
      router.push(`/orders/${order.id}`);
    } catch (err) {
      setError(err instanceof ApiError ? Object.values(err.fieldErrors).flat().join(" ") || err.message : "Unable to place order.");
    } finally {
      setSubmitting(false);
    }
  };

  if (!cart) return null;

  if (cart.items.length === 0) {
    return (
      <div className="flex flex-col items-center gap-3 rounded-2xl border border-slate-200 bg-white py-16 text-center dark:border-slate-800 dark:bg-slate-900">
        <p className="text-slate-500 dark:text-slate-400">Your cart is empty — add something before checking out.</p>
      </div>
    );
  }

  return (
    <div className="grid grid-cols-1 gap-6 lg:grid-cols-3">
      <div className="lg:col-span-2">
        <h1 className="mb-4 text-xl font-semibold text-slate-900 dark:text-white">Shipping details</h1>
        {error && <div className="mb-4 rounded-lg bg-red-50 px-3 py-2 text-sm text-red-700 dark:bg-red-500/10 dark:text-red-300">{error}</div>}
        <div className="flex flex-col gap-4 rounded-2xl border border-slate-200 bg-white p-5 dark:border-slate-800 dark:bg-slate-900">
          <Input label="Full name" required icon={icons.account} value={form.shippingFullName} onChange={(e) => setForm({ ...form, shippingFullName: e.target.value })} />
          <PhoneNumberField label="Phone number" required value={phone} onChange={setPhone} />
          <Input label="Address line 1" required icon={icons.address} value={form.shippingAddressLine1} onChange={(e) => setForm({ ...form, shippingAddressLine1: e.target.value })} />
          <Input label="Address line 2 (optional)" value={form.shippingAddressLine2} onChange={(e) => setForm({ ...form, shippingAddressLine2: e.target.value })} />
          <Input label="City" required value={form.shippingCity} onChange={(e) => setForm({ ...form, shippingCity: e.target.value })} />
          <Button onClick={onSubmit} loading={submitting} className="mt-2">
            Place order
          </Button>
        </div>
      </div>

      <div className="h-fit rounded-2xl border border-slate-200 bg-white p-5 dark:border-slate-800 dark:bg-slate-900">
        <h2 className="mb-3 text-sm font-semibold text-slate-700 dark:text-slate-200">Order summary</h2>
        <ul className="flex flex-col gap-2">
          {cart.items.map((item) => (
            <li key={item.id} className="flex justify-between text-sm text-slate-600 dark:text-slate-300">
              <span>{item.productName} × {item.quantity}</span>
              <span>${item.lineTotal.toFixed(2)}</span>
            </li>
          ))}
        </ul>
        <div className="mt-3 flex items-center justify-between border-t border-slate-100 pt-3 text-sm font-semibold text-slate-900 dark:border-slate-800 dark:text-white">
          <span>Total</span>
          <span>${cart.subtotal.toFixed(2)}</span>
        </div>
      </div>
    </div>
  );
}

export default function CheckoutPage() {
  return (
    <RequireAuth roles={["Customer"]} crumbs={[{ label: "Cart", href: "/cart" }, { label: "Checkout" }]}>
      <CheckoutContent />
    </RequireAuth>
  );
}

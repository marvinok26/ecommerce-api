"use client";

import { useCallback, useEffect, useState } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { RequireAuth } from "@/components/RequireAuth";
import { Button } from "@/components/Button";
import { useToast } from "@/lib/toast-context";
import { api, ApiError } from "@/lib/api-client";
import { icons } from "@/lib/icons";
import type { Cart } from "@/types/api";

function CartContent() {
  const { notify } = useToast();
  const router = useRouter();
  const [cart, setCart] = useState<Cart | null>(null);
  const [busyItemId, setBusyItemId] = useState<string | null>(null);

  const load = useCallback(() => {
    api.get<Cart>("/api/v1/cart").then(setCart);
  }, []);

  useEffect(() => {
    load();
  }, [load]);

  const updateQuantity = async (cartItemId: string, quantity: number) => {
    if (quantity < 1) return;
    setBusyItemId(cartItemId);
    try {
      const updated = await api.patch<Cart>(`/api/v1/cart/items/${cartItemId}`, { quantity });
      setCart(updated);
    } catch (err) {
      notify(err instanceof ApiError ? err.message : "Unable to update quantity.", "error");
    } finally {
      setBusyItemId(null);
    }
  };

  const removeItem = async (cartItemId: string) => {
    setBusyItemId(cartItemId);
    try {
      await api.delete(`/api/v1/cart/items/${cartItemId}`);
      notify("Item removed.", "success");
      load();
    } catch (err) {
      notify(err instanceof ApiError ? err.message : "Unable to remove item.", "error");
    } finally {
      setBusyItemId(null);
    }
  };

  if (!cart) {
    return <FontAwesomeIcon icon={icons.spinner} className="animate-spin text-2xl text-sky-600" />;
  }

  return (
    <div className="flex flex-col gap-6">
      <h1 className="text-xl font-semibold text-slate-900 dark:text-white">Your cart</h1>

      {cart.items.length === 0 ? (
        <div className="flex flex-col items-center gap-3 rounded-2xl border border-slate-200 bg-white py-16 text-center dark:border-slate-800 dark:bg-slate-900">
          <FontAwesomeIcon icon={icons.cart} className="text-3xl text-slate-300" />
          <p className="text-slate-500 dark:text-slate-400">Your cart is empty.</p>
          <Link href="/products" className="text-sm font-medium text-sky-600 hover:underline">
            Browse products
          </Link>
        </div>
      ) : (
        <div className="grid grid-cols-1 gap-6 lg:grid-cols-3">
          <div className="flex flex-col gap-3 lg:col-span-2">
            {cart.items.map((item) => (
              <div
                key={item.id}
                className="flex items-center gap-4 rounded-xl border border-slate-200 bg-white p-4 dark:border-slate-800 dark:bg-slate-900"
              >
                <div className="flex h-16 w-16 shrink-0 items-center justify-center rounded-lg bg-slate-50 dark:bg-slate-800">
                  {item.productImageUrl ? (
                    // eslint-disable-next-line @next/next/no-img-element
                    <img src={item.productImageUrl} alt={item.productName} className="h-full w-full rounded-lg object-cover" />
                  ) : (
                    <FontAwesomeIcon icon={icons.image} className="text-slate-300" />
                  )}
                </div>
                <div className="flex-1">
                  <p className="font-medium text-slate-900 dark:text-white">{item.productName}</p>
                  <p className="text-sm text-slate-500 dark:text-slate-400">${item.unitPrice.toFixed(2)} each</p>
                </div>
                <div className="flex items-center gap-2">
                  <button
                    onClick={() => updateQuantity(item.id, item.quantity - 1)}
                    disabled={busyItemId === item.id || item.quantity <= 1}
                    className="h-7 w-7 rounded-md border border-slate-300 text-sm disabled:opacity-40 dark:border-slate-700"
                  >
                    −
                  </button>
                  <span className="w-6 text-center text-sm">{item.quantity}</span>
                  <button
                    onClick={() => updateQuantity(item.id, item.quantity + 1)}
                    disabled={busyItemId === item.id || item.quantity >= item.availableStock}
                    className="h-7 w-7 rounded-md border border-slate-300 text-sm disabled:opacity-40 dark:border-slate-700"
                  >
                    +
                  </button>
                </div>
                <p className="w-20 text-right font-medium text-slate-900 dark:text-white">${item.lineTotal.toFixed(2)}</p>
                <button
                  onClick={() => removeItem(item.id)}
                  disabled={busyItemId === item.id}
                  className="text-slate-400 hover:text-red-600"
                  aria-label="Remove item"
                >
                  <FontAwesomeIcon icon={icons.remove} />
                </button>
              </div>
            ))}
          </div>

          <div className="h-fit rounded-2xl border border-slate-200 bg-white p-5 dark:border-slate-800 dark:bg-slate-900">
            <h2 className="mb-3 text-sm font-semibold text-slate-700 dark:text-slate-200">Order summary</h2>
            <div className="flex items-center justify-between text-sm text-slate-600 dark:text-slate-300">
              <span>Subtotal</span>
              <span className="font-medium text-slate-900 dark:text-white">${cart.subtotal.toFixed(2)}</span>
            </div>
            <Button icon={icons.payment} className="mt-4 w-full" onClick={() => router.push("/checkout")}>
              Proceed to checkout
            </Button>
          </div>
        </div>
      )}
    </div>
  );
}

export default function CartPage() {
  return (
    <RequireAuth roles={["Customer"]} crumbs={[{ label: "Cart" }]}>
      <CartContent />
    </RequireAuth>
  );
}

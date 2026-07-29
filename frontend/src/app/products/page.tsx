"use client";

import { useCallback, useEffect, useState } from "react";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { RequireAuth } from "@/components/RequireAuth";
import { Button } from "@/components/Button";
import { Input } from "@/components/Input";
import { Pagination } from "@/components/Pagination";
import { useAuth } from "@/lib/auth-context";
import { useToast } from "@/lib/toast-context";
import { api, ApiError, getAccessToken } from "@/lib/api-client";
import { icons } from "@/lib/icons";
import type { Category, PagedResult, Product } from "@/types/api";

function CreateProductForm({ categories, onCreated }: { categories: Category[]; onCreated: () => void }) {
  const { notify } = useToast();
  const [open, setOpen] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [form, setForm] = useState({ sku: "", name: "", description: "", price: "", stockQuantity: "", categoryId: "" });

  const onSubmit = async () => {
    setSubmitting(true);
    setError(null);
    try {
      await api.post("/api/v1/products", {
        sku: form.sku,
        name: form.name,
        description: form.description,
        price: Number(form.price),
        stockQuantity: Number(form.stockQuantity),
        categoryId: form.categoryId,
      });
      notify("Product created.", "success");
      setForm({ sku: "", name: "", description: "", price: "", stockQuantity: "", categoryId: "" });
      setOpen(false);
      onCreated();
    } catch (err) {
      setError(err instanceof ApiError ? Object.values(err.fieldErrors).flat().join(" ") || err.message : "Unable to create product.");
    } finally {
      setSubmitting(false);
    }
  };

  if (!open) {
    return (
      <Button icon={icons.add} onClick={() => setOpen(true)}>
        Add product
      </Button>
    );
  }

  return (
    <div className="rounded-xl border border-slate-200 bg-white p-5 dark:border-slate-800 dark:bg-slate-900">
      <h2 className="mb-3 text-sm font-semibold text-slate-700 dark:text-slate-200">New product</h2>
      {error && <div className="mb-3 rounded-lg bg-red-50 px-3 py-2 text-sm text-red-700 dark:bg-red-500/10 dark:text-red-300">{error}</div>}
      <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
        <Input label="SKU" required value={form.sku} onChange={(e) => setForm({ ...form, sku: e.target.value })} />
        <Input label="Name" required value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} />
        <Input label="Price" type="number" required icon={icons.price} value={form.price} onChange={(e) => setForm({ ...form, price: e.target.value })} />
        <Input label="Stock quantity" type="number" required icon={icons.stock} value={form.stockQuantity} onChange={(e) => setForm({ ...form, stockQuantity: e.target.value })} />
        <label className="flex flex-col gap-1 sm:col-span-2">
          <span className="text-sm font-medium text-slate-700 dark:text-slate-200">Category</span>
          <select
            className="rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm dark:border-slate-700 dark:bg-slate-900 dark:text-slate-100"
            value={form.categoryId}
            onChange={(e) => setForm({ ...form, categoryId: e.target.value })}
          >
            <option value="">Select category</option>
            {categories.map((c) => (
              <option key={c.id} value={c.id}>{c.name}</option>
            ))}
          </select>
        </label>
        <div className="sm:col-span-2">
          <Input label="Description" required value={form.description} onChange={(e) => setForm({ ...form, description: e.target.value })} />
        </div>
      </div>
      <div className="mt-4 flex justify-end gap-2">
        <Button variant="secondary" onClick={() => setOpen(false)}>
          Cancel
        </Button>
        <Button onClick={onSubmit} loading={submitting}>
          Create
        </Button>
      </div>
    </div>
  );
}

function ImageUploadButton({ productId, onUploaded }: { productId: string; onUploaded: (url: string) => void }) {
  const { notify } = useToast();
  const [uploading, setUploading] = useState(false);

  const onChange = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file) return;
    setUploading(true);
    try {
      const formData = new FormData();
      formData.append("file", file);
      const apiUrl = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5002";
      const res = await fetch(`${apiUrl}/api/v1/products/${productId}/image`, {
        method: "POST",
        credentials: "include",
        headers: { Authorization: `Bearer ${getAccessToken() ?? ""}` },
        body: formData,
      });
      if (!res.ok) throw new Error("Upload failed");
      const data = await res.json();
      onUploaded(data.imageUrl);
      notify("Image uploaded.", "success");
    } catch {
      notify("Failed to upload image.", "error");
    } finally {
      setUploading(false);
    }
  };

  return (
    <label className="flex cursor-pointer items-center gap-1.5 rounded-lg border border-slate-300 px-2.5 py-1.5 text-xs font-medium text-slate-600 hover:bg-slate-50 dark:border-slate-700 dark:text-slate-300 dark:hover:bg-slate-800">
      <FontAwesomeIcon icon={uploading ? icons.spinner : icons.image} className={uploading ? "animate-spin" : ""} />
      Image
      <input type="file" accept="image/*" className="hidden" onChange={onChange} disabled={uploading} />
    </label>
  );
}

function ProductCard({ product, isAdmin, onAddToCart, onImageUploaded }: {
  product: Product;
  isAdmin: boolean;
  onAddToCart: (product: Product) => void;
  onImageUploaded: (id: string, url: string) => void;
}) {
  return (
    <div className="flex flex-col overflow-hidden rounded-2xl border border-slate-200 bg-white dark:border-slate-800 dark:bg-slate-900">
      <div className="flex h-40 items-center justify-center bg-slate-50 dark:bg-slate-800">
        {product.imageUrl ? (
          // eslint-disable-next-line @next/next/no-img-element
          <img src={product.imageUrl} alt={product.name} className="h-full w-full object-cover" />
        ) : (
          <FontAwesomeIcon icon={icons.image} className="text-3xl text-slate-300 dark:text-slate-600" />
        )}
      </div>
      <div className="flex flex-1 flex-col gap-2 p-4">
        <div className="flex items-start justify-between gap-2">
          <p className="font-medium text-slate-900 dark:text-white">{product.name}</p>
          {!product.isActive && (
            <span className="shrink-0 rounded-full bg-slate-200 px-2 py-0.5 text-xs font-medium text-slate-600 dark:bg-slate-700 dark:text-slate-300">
              Inactive
            </span>
          )}
        </div>
        <p className="line-clamp-2 text-sm text-slate-500 dark:text-slate-400">{product.description}</p>
        <p className="text-xs text-slate-400">{product.categoryName}</p>
        <div className="mt-auto flex items-center justify-between pt-2">
          <span className="text-lg font-semibold text-slate-900 dark:text-white">${product.price.toFixed(2)}</span>
          <span className={`text-xs ${product.stockQuantity > 0 ? "text-emerald-600" : "text-red-500"}`}>
            {product.stockQuantity > 0 ? `${product.stockQuantity} in stock` : "Out of stock"}
          </span>
        </div>
        {isAdmin ? (
          <ImageUploadButton productId={product.id} onUploaded={(url) => onImageUploaded(product.id, url)} />
        ) : (
          <Button
            icon={icons.cart}
            className="mt-1 w-full"
            disabled={product.stockQuantity === 0}
            onClick={() => onAddToCart(product)}
          >
            Add to cart
          </Button>
        )}
      </div>
    </div>
  );
}

function ProductsContent() {
  const { hasRole } = useAuth();
  const { notify } = useToast();
  const isAdmin = hasRole("Admin");
  const [result, setResult] = useState<PagedResult<Product> | null>(null);
  const [categories, setCategories] = useState<Category[]>([]);
  const [search, setSearch] = useState("");
  const [categoryId, setCategoryId] = useState("");
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(12);

  const load = useCallback(() => {
    api
      .get<PagedResult<Product>>("/api/v1/products", {
        page,
        pageSize,
        search: search || undefined,
        categoryId: categoryId || undefined,
        activeOnly: !isAdmin,
      })
      .then(setResult);
  }, [page, pageSize, search, categoryId, isAdmin]);

  useEffect(() => {
    load();
  }, [load]);

  useEffect(() => {
    api.get<PagedResult<Category>>("/api/v1/categories", { page: 1, pageSize: 50 }).then((r) => setCategories(r.items));
  }, []);

  const addToCart = async (product: Product) => {
    try {
      await api.post("/api/v1/cart/items", { productId: product.id, quantity: 1 });
      notify(`${product.name} added to cart.`, "success");
    } catch (err) {
      notify(err instanceof ApiError ? err.message : "Unable to add to cart.", "error");
    }
  };

  const onImageUploaded = (id: string, url: string) => {
    setResult((prev) => (prev ? { ...prev, items: prev.items.map((p) => (p.id === id ? { ...p, imageUrl: url } : p)) } : prev));
  };

  return (
    <div className="flex flex-col gap-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-xl font-semibold text-slate-900 dark:text-white">Products</h1>
        {isAdmin && <CreateProductForm categories={categories} onCreated={load} />}
      </div>

      <div className="flex flex-wrap gap-3">
        <Input
          icon={icons.search}
          placeholder="Search products"
          value={search}
          onChange={(e) => {
            setPage(1);
            setSearch(e.target.value);
          }}
          className="max-w-xs"
        />
        <select
          className="rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm dark:border-slate-700 dark:bg-slate-900 dark:text-slate-100"
          value={categoryId}
          onChange={(e) => {
            setPage(1);
            setCategoryId(e.target.value);
          }}
        >
          <option value="">All categories</option>
          {categories.map((c) => (
            <option key={c.id} value={c.id}>{c.name}</option>
          ))}
        </select>
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4">
        {result?.items.map((product) => (
          <ProductCard key={product.id} product={product} isAdmin={isAdmin} onAddToCart={addToCart} onImageUploaded={onImageUploaded} />
        ))}
        {result?.items.length === 0 && <p className="col-span-full text-sm text-slate-400">No products found.</p>}
      </div>

      {result && (
        <div className="rounded-xl border border-slate-200 bg-white dark:border-slate-800 dark:bg-slate-900">
          <Pagination
            result={result}
            pageSize={pageSize}
            onPageChange={setPage}
            onPageSizeChange={(size) => {
              setPage(1);
              setPageSize(size);
            }}
            pageSizeOptions={[8, 12, 24, 48]}
          />
        </div>
      )}
    </div>
  );
}

export default function ProductsPage() {
  return (
    <RequireAuth crumbs={[{ label: "Products" }]}>
      <ProductsContent />
    </RequireAuth>
  );
}

"use client";

import { useCallback, useEffect, useState } from "react";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { Button } from "@/components/Button";
import { Input } from "@/components/Input";
import { useToast } from "@/lib/toast-context";
import { api, ApiError } from "@/lib/api-client";
import { icons } from "@/lib/icons";
import type { Category, PagedResult } from "@/types/api";

function CreateCategoryForm({ onCreated }: { onCreated: () => void }) {
  const { notify } = useToast();
  const [open, setOpen] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [form, setForm] = useState({ name: "", description: "" });

  const onSubmit = async () => {
    setSubmitting(true);
    setError(null);
    try {
      await api.post("/api/v1/categories", { name: form.name, description: form.description || null });
      notify("Category created.", "success");
      setForm({ name: "", description: "" });
      setOpen(false);
      onCreated();
    } catch (err) {
      setError(err instanceof ApiError ? Object.values(err.fieldErrors).flat().join(" ") || err.message : "Unable to create category.");
    } finally {
      setSubmitting(false);
    }
  };

  if (!open) {
    return (
      <Button icon={icons.add} onClick={() => setOpen(true)}>
        Add category
      </Button>
    );
  }

  return (
    <div className="rounded-xl border border-slate-200 bg-white p-5 dark:border-slate-800 dark:bg-slate-900">
      <h2 className="mb-3 text-sm font-semibold text-slate-700 dark:text-slate-200">New category</h2>
      {error && <div className="mb-3 rounded-lg bg-red-50 px-3 py-2 text-sm text-red-700 dark:bg-red-500/10 dark:text-red-300">{error}</div>}
      <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
        <Input label="Name" required value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} />
        <Input label="Description (optional)" value={form.description} onChange={(e) => setForm({ ...form, description: e.target.value })} />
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

export default function AdminCategoriesPage() {
  const [categories, setCategories] = useState<Category[]>([]);

  const load = useCallback(() => {
    api.get<PagedResult<Category>>("/api/v1/categories", { page: 1, pageSize: 50 }).then((r) => setCategories(r.items));
  }, []);

  useEffect(() => {
    load();
  }, [load]);

  return (
    <div className="flex flex-col gap-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-xl font-semibold text-slate-900 dark:text-white">Categories</h1>
        <CreateCategoryForm onCreated={load} />
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
        {categories.map((c) => (
          <div key={c.id} className="rounded-2xl border border-slate-200 bg-white p-5 dark:border-slate-800 dark:bg-slate-900">
            <div className="flex items-center gap-3">
              <div className="flex h-10 w-10 items-center justify-center rounded-full bg-sky-50 text-sky-600 dark:bg-sky-500/10">
                <FontAwesomeIcon icon={icons.categories} />
              </div>
              <div>
                <p className="font-medium text-slate-900 dark:text-white">{c.name}</p>
                <p className="text-sm text-slate-500 dark:text-slate-400">{c.productCount} products</p>
              </div>
            </div>
            {c.description && <p className="mt-3 text-sm text-slate-500 dark:text-slate-400">{c.description}</p>}
          </div>
        ))}
        {categories.length === 0 && <p className="text-sm text-slate-400">No categories yet.</p>}
      </div>
    </div>
  );
}

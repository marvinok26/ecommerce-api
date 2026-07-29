"use client";

import { usePathname } from "next/navigation";
import { RequireAuth } from "@/components/RequireAuth";

const pageLabels: Record<string, string> = {
  "/admin/categories": "Categories",
  "/admin/users": "Users",
  "/admin/audit-log": "Audit log",
};

export default function AdminLayout({ children }: { children: React.ReactNode }) {
  const pathname = usePathname();
  const label = pageLabels[pathname];

  return (
    <RequireAuth roles={["Admin"]} crumbs={[{ label: "Admin" }, ...(label ? [{ label }] : [])]}>
      {children}
    </RequireAuth>
  );
}

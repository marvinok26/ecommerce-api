"use client";

import { createContext, useCallback, useContext, useEffect, useMemo, useState } from "react";
import { useRouter } from "next/navigation";
import { api, apiRequest, ApiError, registerSessionExpiredHandler, setAccessToken } from "@/lib/api-client";
import type { LoginResult, Role, UserProfile } from "@/types/api";

interface AuthContextValue {
  user: UserProfile | null;
  loading: boolean;
  login: (email: string, password: string) => Promise<UserProfile>;
  register: (email: string, fullName: string, password: string) => Promise<UserProfile>;
  logout: () => Promise<void>;
  hasRole: (...roles: Role[]) => boolean;
}

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [user, setUser] = useState<UserProfile | null>(null);
  const [loading, setLoading] = useState(true);
  const router = useRouter();

  const handleSessionExpired = useCallback(() => {
    setUser(null);
    router.push("/login");
  }, [router]);

  useEffect(() => {
    registerSessionExpiredHandler(handleSessionExpired);
  }, [handleSessionExpired]);

  useEffect(() => {
    (async () => {
      try {
        const refreshResult = await apiRequest<{ accessToken: string }>("/api/v1/auth/refresh", {
          method: "POST",
          skipAuthRetry: true,
        });
        setAccessToken(refreshResult.accessToken);
        const profile = await api.get<UserProfile>("/api/v1/auth/me").catch(() => null);
        if (profile) setUser(profile);
      } catch {
        // No valid session — the normal logged-out state, not an error to surface.
      } finally {
        setLoading(false);
      }
    })();
  }, []);

  const login = useCallback(async (email: string, password: string) => {
    const result = await api.post<LoginResult>("/api/v1/auth/login", { email, password });
    setAccessToken(result.accessToken);
    setUser(result.user);
    return result.user;
  }, []);

  const register = useCallback(async (email: string, fullName: string, password: string) => {
    const profile = await api.post<UserProfile>("/api/v1/auth/register", { email, fullName, password });
    return profile;
  }, []);

  const logout = useCallback(async () => {
    try {
      await api.post("/api/v1/auth/logout");
    } catch {
      // best-effort revoke; clear local state regardless
    }
    setAccessToken(null);
    setUser(null);
    router.push("/login");
  }, [router]);

  const hasRole = useCallback((...roles: Role[]) => !!user && roles.some((r) => user.roles.includes(r)), [user]);

  const value = useMemo(
    () => ({ user, loading, login, register, logout, hasRole }),
    [user, loading, login, register, logout, hasRole],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error("useAuth must be used within an AuthProvider");
  return ctx;
}

export function isApiError(err: unknown): err is ApiError {
  return err instanceof ApiError;
}

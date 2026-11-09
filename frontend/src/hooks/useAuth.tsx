import { createContext, useCallback, useContext, useMemo, useState, type ReactNode } from 'react';
import { AUTH_STORAGE_KEY } from '@/services/apiClient';
import { authService } from '@/services/authService';
import type { AuthResponse, Role, User } from '@/types/auth';

interface AuthContextValue {
  user: User | null;
  isAuthenticated: boolean;
  login: (userName: string, password: string) => Promise<void>;
  logout: () => void;
  hasRole: (...roles: Role[]) => boolean;
  /** Admin or Pharmacist: may change catalog, supply and stock data. */
  canManage: boolean;
}

const AuthContext = createContext<AuthContextValue | null>(null);

function readStoredSession(): AuthResponse | null {
  const raw = localStorage.getItem(AUTH_STORAGE_KEY);
  if (!raw) return null;
  try {
    const session = JSON.parse(raw) as AuthResponse;
    return new Date(session.expiresAt) > new Date() ? session : null;
  } catch {
    return null;
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<AuthResponse | null>(readStoredSession);

  const login = useCallback(async (userName: string, password: string) => {
    const response = await authService.login(userName, password);
    localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(response));
    setSession(response);
  }, []);

  const logout = useCallback(() => {
    localStorage.removeItem(AUTH_STORAGE_KEY);
    setSession(null);
  }, []);

  const value = useMemo<AuthContextValue>(() => {
    const user = session?.user ?? null;
    const hasRole = (...roles: Role[]) => !!user && roles.includes(user.role);
    return {
      user,
      isAuthenticated: !!user,
      login,
      logout,
      hasRole,
      canManage: hasRole('Admin', 'Pharmacist'),
    };
  }, [session, login, logout]);

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) throw new Error('useAuth must be used inside AuthProvider');
  return context;
}

import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';
import { api } from './api';
import type { CreatePlayerRequest, CurrentUser, LoginRequest, RegisterRequest } from './types';

interface AuthContextValue {
  /** Null when signed out. */
  user: CurrentUser | null;
  /** True until the first check of the auth cookie answers. */
  loading: boolean;
  login: (payload: LoginRequest) => Promise<void>;
  register: (payload: RegisterRequest) => Promise<void>;
  logout: () => Promise<void>;
  createPlayer: (payload: CreatePlayerRequest) => Promise<void>;
}

// Holds the signed-in user for the whole app. Use it through useAuth().
const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<CurrentUser | null>(null);
  const [loading, setLoading] = useState(true);

  // On startup, ask the server whether the auth cookie still belongs to a signed-in user.
  useEffect(() => {
    api
      .me()
      .then(setUser)
      .catch(() => setUser(null))
      .finally(() => setLoading(false));
  }, []);

  const login = useCallback(async (payload: LoginRequest) => setUser(await api.login(payload)), []);
  const register = useCallback(async (payload: RegisterRequest) => setUser(await api.register(payload)), []);
  const logout = useCallback(async () => {
    await api.logout();
    setUser(null);
  }, []);
  const createPlayer = useCallback(async (payload: CreatePlayerRequest) => {
    await api.createPlayer(payload);
    // Flip the flag locally instead of refetching: it's the only thing creating a character changes here.
    setUser((current) => current && { ...current, hasPlayer: true });
  }, []);

  const value = useMemo(
    () => ({ user, loading, login, register, logout, createPlayer }),
    [user, loading, login, register, logout, createPlayer],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used inside an AuthProvider');
  }
  return context;
}

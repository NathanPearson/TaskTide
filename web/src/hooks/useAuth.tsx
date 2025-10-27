import { useCallback, useState } from 'react';
import { login as apiLogin } from '../api/auth';
import type { LoginInput } from '../api/auth';

export function useAuth() {
  const [isAuthenticated, setIsAuthenticated] = useState<boolean>(() => {
    return Boolean(localStorage.getItem('tt:token'));
  });

  const login = useCallback(async (input: LoginInput) => {
    const res = await apiLogin(input);
    // backend TokenResponse.token
    localStorage.setItem('tt:token', res.token);
    setIsAuthenticated(true);
  }, []);

  const logout = useCallback(() => {
    localStorage.removeItem('tt:token');
    setIsAuthenticated(false);
  }, []);

  return { isAuthenticated, login, logout } as const;
}

export default useAuth;

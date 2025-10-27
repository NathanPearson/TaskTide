import type { TokenResponse } from '../models/auth';
import authFetch from './client';

export type LoginInput = { email: string; password: string };

async function toJson<T>(res: Response): Promise<T> {
  if (!res.ok) throw new Error(await res.text());
  try {
    return (await res.json()) as T;
  } catch {
    return {} as T;
  }
}

export async function login(input: LoginInput): Promise<TokenResponse> {
  const res = await authFetch('/api/auth/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(input),
  });

  return toJson<TokenResponse>(res);
}

export default { login };

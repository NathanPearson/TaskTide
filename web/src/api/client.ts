const base = import.meta.env.VITE_API_BASE ?? '';

export async function authFetch(input: RequestInfo, init?: RequestInit) {
  const token = localStorage.getItem('tt:token');
  const headers: Record<string, string> = {};
  if (init?.headers) {
    try {
      Object.assign(headers, init.headers as Record<string, string>);
    } catch {}
  }

  if (token) headers['Authorization'] = `Bearer ${token}`;

  const res = await fetch(`${base}${input}`, { ...init, headers });
  return res;
}

export default authFetch;

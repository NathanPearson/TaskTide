import type { Task, CreateTaskInput } from '../models/task';

const base = import.meta.env.VITE_API_BASE ?? '';

async function ensureOk(res: Response) {
  if (!res.ok) {
    let msg = '';
    try {
      msg = (await res.json())?.title ?? (await res.text());
    } catch {}
    throw new Error(`HTTP ${res.status}${msg ? `: ${msg}` : ''}`);
  }
  return res;
}

export async function listTasks(): Promise<Task[]> {
  const r = await fetch(`${base}/api/tasks`, { cache: 'no-store' });
  await ensureOk(r);
  return r.json();
}

export async function createTask(input: CreateTaskInput): Promise<Task> {
  const r = await fetch(`${base}/api/tasks`, {
    method: 'POST',
    headers: { 'content-type': 'application/json' },
    body: JSON.stringify(input),
  });
  await ensureOk(r);
  return r.json();
}

export async function completeTask(id: string): Promise<void> {
  const r = await fetch(`${base}/api/tasks/${id}/complete`, { method: 'POST' });
  await ensureOk(r);
}

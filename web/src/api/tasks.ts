import type { Task, CreateTaskInput } from '../models/task';

import authFetch from './client';

async function toJson<T>(res: Response): Promise<T> {
  if (!res.ok) throw new Error(await res.text());
  try {
    return (await res.json()) as T;
  } catch {
    return {} as T;
  }
}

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
  const r = await authFetch('/api/tasks', { cache: 'no-store' });
  await ensureOk(r);
  return r.json();
}

export async function createTask(input: CreateTaskInput): Promise<Task> {
  const r = await authFetch('/api/tasks', {
    method: 'POST',
    headers: { 'content-type': 'application/json' },
    body: JSON.stringify(input),
  });
  await ensureOk(r);
  return r.json();
}

export async function completeTask(id: string): Promise<void> {
  const r = await authFetch(`/api/tasks/${id}/complete`, { method: 'POST' });
  await ensureOk(r);
}

export async function softDeleteTask(id: string): Promise<void> {
  const res = await authFetch(`/api/tasks/${id}`, { method: 'DELETE' });
  await toJson<void>(res);
}

export async function moveTask(id: string, projectId: string): Promise<void> {
  const res = await authFetch(`/api/tasks/${id}/move`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ projectId }),
  });
  if (!res.ok) throw new Error(await res.text());
}

export async function listDeletedTasks(): Promise<Task[]> {
  const res = await authFetch('/api/tasks/deleted');
  if (!res.ok) throw new Error(await res.text());
  return res.json() as Promise<Task[]>;
}

export async function restoreTask(id: string): Promise<void> {
  const res = await authFetch(`/api/tasks/${id}/restore`, { method: 'POST' });
  await toJson<void>(res);
}

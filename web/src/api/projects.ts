import type { Project } from '../models/project';
import authFetch from './client';

async function toJson<T>(res: Response): Promise<T> {
  if (!res.ok) throw new Error(await res.text());
  try {
    return (await res.json()) as T;
  } catch {
    return {} as T;
  }
}

export async function listProjects(): Promise<Project[]> {
  const res = await authFetch('/api/projects');
  return toJson<Project[]>(res);
}

export type CreateProjectInput = { name: string; color: string };

export async function createProject(input: CreateProjectInput): Promise<Project> {
  const res = await authFetch('/api/projects', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(input),
  });
  return toJson<Project>(res);
}

export async function softDeleteProject(id: string): Promise<void> {
  const res = await authFetch(`/api/projects/${id}`, { method: 'DELETE' });
  await toJson<void>(res);
}

export async function restoreProject(id: string): Promise<void> {
  const res = await authFetch(`/api/projects/${id}/restore`, { method: 'POST' });
  await toJson<void>(res);
}

export async function listDeletedProjects(): Promise<Project[]> {
  const res = await authFetch('/api/projects/deleted');
  if (!res.ok) throw new Error(await res.text());
  return res.json() as Promise<Project[]>;
}

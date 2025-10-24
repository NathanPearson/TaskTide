export type TaskItem = {
  id: string;
  title: string;
  description?: string | null;
  dueUtc?: string | null;
  isCompleted: boolean;
};

export async function listTasks(): Promise<TaskItem[]> {
  const r = await fetch('/api/tasks');
  if (!r.ok) throw new Error(`HTTP ${r.status}`);
  return r.json();
}

export async function createTask(input: {
  title: string;
  description?: string;
  dueUtc?: string | null;
}) {
  const r = await fetch('/api/tasks', {
    method: 'POST',
    headers: { 'content-type': 'application/json' },
    body: JSON.stringify(input),
  });
  if (!r.ok) throw new Error(`HTTP ${r.status}`);
  return r.json() as Promise<TaskItem>;
}

export async function completeTask(id: string) {
  const r = await fetch(`/api/tasks/${id}/complete`, { method: 'POST' });
  if (!r.ok) throw new Error(`HTTP ${r.status}`);
}

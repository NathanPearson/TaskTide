import { useCallback, useEffect, useState } from 'react';
import { listTasks, createTask, completeTask, softDeleteTask, moveTask } from '../api/tasks';
import type { Task, CreateTaskInput } from '../models/task';

export function useTasks() {
  const [tasks, setTasks] = useState<Task[] | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  const refresh = useCallback(async () => {
    try {
      setError(null);
      setTasks(await listTasks());
    } catch (e) {
      setError(e instanceof Error ? e.message : String(e));
    }
  }, []);

  useEffect(() => {
    void refresh();
  }, [refresh]);

  const add = useCallback(
    async (input: CreateTaskInput) => {
      setBusy(true);
      try {
        const created = await createTask(input);
        setTasks(prev => (prev ? [created, ...prev] : [created]));
        await refresh();
      } catch (e) {
        setError(e instanceof Error ? e.message : String(e));
      } finally {
        setBusy(false);
      }
    },
    [refresh],
  );

  const complete = useCallback(
    async (id: string) => {
      setBusy(true);
      try {
        await completeTask(id);
        await refresh();
      } catch (e) {
        setError(e instanceof Error ? e.message : String(e));
      } finally {
        setBusy(false);
      }
    },
    [refresh],
  );

  const remove = useCallback(
    async (id: string) => {
      setBusy(true);
      try {
        setTasks(prev => (prev ? prev.filter(t => t.id !== id) : prev));
        await softDeleteTask(id);
        await refresh();
      } catch (e) {
        setError(e instanceof Error ? e.message : String(e));
        await refresh();
      } finally {
        setBusy(false);
      }
    },
    [refresh],
  );

  const move = useCallback(
    async (id: string, projectId: string) => {
      setBusy(true);
      try {
        await moveTask(id, projectId);
        await refresh();
      } catch (e) {
        setError(e instanceof Error ? e.message : String(e));
      } finally {
        setBusy(false);
      }
    },
    [refresh],
  );

  return { tasks, error, busy, add, complete, remove, move, refresh };
}

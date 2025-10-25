import { useCallback, useEffect, useState } from 'react';
import { listDeletedTasks, restoreTask } from '../api/tasks';
import type { Task } from '../models/task';

export function useDeletedTasks() {
  const [tasks, setTasks] = useState<Task[] | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  const refresh = useCallback(async () => {
    try {
      setError(null);
      setTasks(await listDeletedTasks());
    } catch (e) {
      setError(e instanceof Error ? e.message : String(e));
      setTasks([]);
    }
  }, []);

  useEffect(() => {
    void refresh();
  }, [refresh]);

  const restore = useCallback(
    async (id: string) => {
      setBusy(true);
      try {
        await restoreTask(id);
        await refresh();
      } catch (e) {
        setError(e instanceof Error ? e.message : String(e));
      } finally {
        setBusy(false);
      }
    },
    [refresh],
  );

  return { tasks, error, busy, restore, refresh };
}

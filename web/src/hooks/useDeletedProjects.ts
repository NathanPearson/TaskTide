import { useCallback, useEffect, useState } from 'react';
import type { Project } from '../models/project';
import { listDeletedProjects, restoreProject } from '../api/projects';

export function useDeletedProjects() {
  const [projects, setProjects] = useState<Project[] | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  const refresh = useCallback(async () => {
    try {
      setError(null);
      setProjects(await listDeletedProjects());
    } catch (e) {
      setError(e instanceof Error ? e.message : String(e));
      setProjects([]);
    }
  }, []);

  useEffect(() => {
    void refresh();
  }, [refresh]);

  const restore = useCallback(
    async (id: string) => {
      setBusy(true);
      try {
        await restoreProject(id);
        await refresh();
      } catch (e) {
        setError(e instanceof Error ? e.message : String(e));
      } finally {
        setBusy(false);
      }
    },
    [refresh],
  );

  return { projects, error, busy, restore, refresh };
}

import { useCallback, useEffect, useState } from 'react';
import type { Project } from '../models/project';
import { createProject, listProjects, restoreProject, softDeleteProject } from '../api/projects';

export function useProjects() {
  const [projects, setProjects] = useState<Project[] | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  const refresh = useCallback(async () => {
    try {
      setError(null);
      setProjects(await listProjects());
    } catch (e) {
      setError(e instanceof Error ? e.message : String(e));
      setProjects([]);
    }
  }, []);

  useEffect(() => {
    void refresh();
  }, [refresh]);

  const add = useCallback(
    async (input: { name: string; color: string }) => {
      setBusy(true);
      try {
        await createProject(input);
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
        setProjects(prev => prev?.filter(p => p.id !== id) ?? null);
        await softDeleteProject(id);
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

  return { projects, error, busy, add, remove, restore, refresh };
}

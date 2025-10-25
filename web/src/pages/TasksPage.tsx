import {
  Alert,
  CircularProgress,
  Stack,
  Accordion,
  AccordionSummary,
  AccordionDetails,
  Button,
  Select,
  MenuItem,
  Typography,
} from '@mui/material';

import ExpandMoreIcon from '@mui/icons-material/ExpandMore';
import { Link as RouterLink } from 'react-router-dom';
import { useMemo, useState } from 'react';

import { useTasks } from '../hooks/useTasks';
import { useProjects } from '../hooks/useProjects';
import { useDeletedTasks } from '../hooks/useDeletedTasks';
import { useDeletedProjects } from '../hooks/useDeletedProjects';

import TaskForm from '../components/TaskForm';
import TaskList from '../components/TaskList';
import DeletedTaskList from '../components/DeletedTaskList';
import DeletedProjectList from '../components/DeletedProjectList';

export default function TasksPage() {
  const { tasks, error, busy, add, complete, remove, move, refresh: refreshTasks } = useTasks();
  const { projects, error: projError, refresh: refreshProjects } = useProjects();

  const {
    tasks: deletedTasks,
    error: delTasksErr,
    restore: restoreDeletedTask,
    refresh: refreshDeletedTasks,
  } = useDeletedTasks();

  const {
    projects: deletedProjects,
    error: delProjErr,
    restore: restoreDeletedProject,
    refresh: refreshDeletedProjects,
  } = useDeletedProjects();

  const handleDeleteTask = async (id: string) => {
    await remove(id);
    await refreshDeletedTasks();
  };

  const handleRestoreDeletedTask = async (id: string) => {
    await restoreDeletedTask(id);
    await Promise.all([refreshTasks(), refreshDeletedTasks()]);
  };

  const handleRestoreDeletedProject = async (id: string) => {
    await restoreDeletedProject(id);
    await Promise.all([refreshProjects(), refreshDeletedProjects()]);
  };

  const [deletedTasksOpen, setDeletedTasksOpen] = useState(false);
  const [deletedProjectsOpen, setDeletedProjectsOpen] = useState(false);

  const onToggleDeletedTasks = async (_: unknown, expanded: boolean) => {
    setDeletedTasksOpen(expanded);
    if (expanded) await refreshDeletedTasks();
  };

  const onToggleDeletedProjects = async (_: unknown, expanded: boolean) => {
    setDeletedProjectsOpen(expanded);
    if (expanded) await refreshDeletedProjects();
  };

  const [selectedProjectId, setSelectedProjectId] = useState<string>('');
  const filteredTasks = useMemo(() => {
    if (!tasks) return [];
    if (!selectedProjectId) return tasks;
    return tasks.filter(t => t.projectId === selectedProjectId);
  }, [tasks, selectedProjectId]);

  const anyLoading =
    (!tasks && !error) ||
    (!projects && !projError) ||
    (deletedTasksOpen && !deletedTasks && !delTasksErr) ||
    (deletedProjectsOpen && !deletedProjects && !delProjErr);

  if (anyLoading) return <CircularProgress />;

  return (
    <Stack spacing={3}>
      {(error || projError || delTasksErr || delProjErr) && (
        <Alert severity="error">{error ?? projError ?? delTasksErr ?? delProjErr}</Alert>
      )}

      <Stack
        direction={{ xs: 'column', sm: 'row' }}
        spacing={2}
        alignItems={{ xs: 'stretch', sm: 'center' }}
      >
        <Typography variant="h5" sx={{ flexGrow: 1 }}>
          Tasks
        </Typography>
        <Select
          size="small"
          value={selectedProjectId}
          displayEmpty
          onChange={e => setSelectedProjectId(String(e.target.value))}
          sx={{ minWidth: 240 }}
        >
          <MenuItem value="">
            <em>All projects</em>
          </MenuItem>
          {(projects ?? []).map(p => (
            <MenuItem key={p.id} value={p.id}>
              {p.name}
            </MenuItem>
          ))}
        </Select>
        <Button component={RouterLink} to="/projects" variant="outlined">
          Manage Projects
        </Button>
      </Stack>

      <TaskForm
        onSubmit={add}
        busy={busy}
        projects={projects ?? []}
        defaultProjectId={selectedProjectId || undefined}
      />

      <TaskList
        tasks={filteredTasks}
        projects={projects ?? []}
        onComplete={complete}
        onDelete={handleDeleteTask}
        onMove={move}
        onFilterByProject={pid => setSelectedProjectId(pid)}
      />

      <Accordion expanded={deletedTasksOpen} onChange={onToggleDeletedTasks}>
        <AccordionSummary expandIcon={<ExpandMoreIcon />}>Deleted Tasks</AccordionSummary>
        <AccordionDetails>
          <DeletedTaskList tasks={deletedTasks ?? []} onRestore={handleRestoreDeletedTask} />
        </AccordionDetails>
      </Accordion>

      <Accordion expanded={deletedProjectsOpen} onChange={onToggleDeletedProjects}>
        <AccordionSummary expandIcon={<ExpandMoreIcon />}>Deleted Projects</AccordionSummary>
        <AccordionDetails>
          <DeletedProjectList
            projects={deletedProjects ?? []}
            onRestore={handleRestoreDeletedProject}
          />
        </AccordionDetails>
      </Accordion>
    </Stack>
  );
}

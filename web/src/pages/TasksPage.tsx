import { Alert, CircularProgress, Stack } from '@mui/material';
import { useTasks } from '../hooks/useTasks';
import TaskForm from '../components/TaskForm';
import TaskList from '../components/TaskList';

export default function TasksPage() {
  const { tasks, error, busy, add, complete } = useTasks();

  if (!tasks && !error) return <CircularProgress />;

  return (
    <Stack spacing={3}>
      {error && <Alert severity="error">{error}</Alert>}
      <TaskForm onSubmit={add} busy={busy} />
      <TaskList tasks={tasks ?? []} onComplete={complete} />
    </Stack>
  );
}

import {
  Paper,
  Typography,
  List,
  ListItem,
  ListItemText,
  Checkbox,
  IconButton,
  Tooltip,
  Stack,
  Chip,
} from '@mui/material';
import DeleteOutlineIcon from '@mui/icons-material/DeleteOutline';
import type { Task } from '../models/task';
import type { Project } from '../models/project';
import MoveTaskMenu from './MoveTaskMenu';

export default function TaskList({
  tasks,
  projects,
  onComplete,
  onDelete,
  onMove,
  onFilterByProject,
}: {
  tasks: Task[];
  projects: Project[];
  onComplete: (id: string) => Promise<void> | void;
  onDelete: (id: string) => Promise<void> | void;
  onMove: (id: string, projectId: string) => Promise<void> | void;
  onFilterByProject?: (projectId: string) => void;
}) {
  const projectName = (projectId?: string | null) =>
    projectId ? (projects.find(p => p.id === projectId)?.name ?? 'Unknown') : undefined;

  const projectColor = (projectId?: string | null) =>
    projectId ? (projects.find(p => p.id === projectId)?.color ?? '#9e9e9e') : '#9e9e9e';

  return (
    <Paper sx={{ p: 2 }}>
      <Typography variant="h6" gutterBottom>
        Tasks
      </Typography>
      <List>
        {tasks.map(t => (
          <ListItem
            key={t.id}
            secondaryAction={
              <Stack direction="row" spacing={1} alignItems="center">
                <Tooltip title="Complete">
                  <Checkbox edge="end" checked={t.isCompleted} onChange={() => onComplete(t.id)} />
                </Tooltip>
                <Tooltip title="Move to project">
                  <span>
                    <MoveTaskMenu projects={projects} onMove={pid => onMove(t.id, pid)} />
                  </span>
                </Tooltip>
                <Tooltip title="Soft delete">
                  <IconButton edge="end" onClick={() => onDelete(t.id)}>
                    <DeleteOutlineIcon />
                  </IconButton>
                </Tooltip>
              </Stack>
            }
          >
            <ListItemText
              primary={
                <Stack direction="row" gap={1} alignItems="center" flexWrap="wrap">
                  <Typography sx={{ textDecoration: t.isCompleted ? 'line-through' : 'none' }}>
                    {t.title}
                  </Typography>

                  {t.projectId && (
                    <Chip
                      size="small"
                      clickable={!!onFilterByProject}
                      onClick={
                        onFilterByProject ? () => onFilterByProject(t.projectId!) : undefined
                      }
                      title={
                        onFilterByProject
                          ? `Filter by ${projectName(t.projectId)}`
                          : projectName(t.projectId)
                      }
                      sx={{ bgcolor: projectColor(t.projectId), color: '#fff' }}
                      label={projectName(t.projectId)}
                    />
                  )}
                </Stack>
              }
              secondary={t.description ?? undefined}
            />
          </ListItem>
        ))}
        {tasks.length === 0 && <Typography variant="body2">No tasks yet.</Typography>}
      </List>
    </Paper>
  );
}

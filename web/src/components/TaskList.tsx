import { Paper, Typography, List, ListItem, ListItemText, Checkbox } from '@mui/material';
import type { Task } from '../models/task';

export default function TaskList({
  tasks,
  onComplete,
}: {
  tasks: Task[];
  onComplete: (id: string) => Promise<void> | void;
}) {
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
              <Checkbox edge="end" checked={t.isCompleted} onChange={() => onComplete(t.id)} />
            }
          >
            <ListItemText
              primary={t.title}
              secondary={t.description ?? undefined}
              sx={{ textDecoration: t.isCompleted ? 'line-through' : 'none' }}
            />
          </ListItem>
        ))}
        {tasks.length === 0 && <Typography variant="body2">No tasks yet.</Typography>}
      </List>
    </Paper>
  );
}

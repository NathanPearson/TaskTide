import {
  Paper,
  Typography,
  List,
  ListItem,
  ListItemText,
  IconButton,
  Tooltip,
} from '@mui/material';
import RestoreFromTrashIcon from '@mui/icons-material/RestoreFromTrash';
import type { Task } from '../models/task';

export default function DeletedTaskList({
  tasks,
  onRestore,
}: {
  tasks: Task[];
  onRestore: (id: string) => Promise<void> | void;
}) {
  return (
    <Paper sx={{ p: 2 }}>
      <Typography variant="h6" gutterBottom>
        Deleted Tasks
      </Typography>
      <List>
        {tasks.map(t => (
          <ListItem
            key={t.id}
            secondaryAction={
              <Tooltip title="Restore">
                <IconButton edge="end" onClick={() => onRestore(t.id)}>
                  <RestoreFromTrashIcon />
                </IconButton>
              </Tooltip>
            }
          >
            <ListItemText primary={t.title} secondary={t.description ?? undefined} />
          </ListItem>
        ))}
        {tasks.length === 0 && <Typography variant="body2">No deleted tasks.</Typography>}
      </List>
    </Paper>
  );
}

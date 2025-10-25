import {
  Chip,
  IconButton,
  List,
  ListItem,
  ListItemText,
  Paper,
  Tooltip,
  Typography,
} from '@mui/material';
import RestoreFromTrashIcon from '@mui/icons-material/RestoreFromTrash';
import type { Project } from '../models/project';

export default function DeletedProjectList({
  projects,
  onRestore,
}: {
  projects: Project[];
  onRestore: (id: string) => Promise<void> | void;
}) {
  return (
    <Paper sx={{ p: 2 }}>
      <Typography variant="h6" gutterBottom>
        Deleted Projects
      </Typography>
      <List>
        {projects.map(p => (
          <ListItem
            key={p.id}
            secondaryAction={
              <Tooltip title="Restore">
                <IconButton edge="end" onClick={() => onRestore(p.id)}>
                  <RestoreFromTrashIcon />
                </IconButton>
              </Tooltip>
            }
          >
            <ListItemText
              primary={
                <span style={{ display: 'inline-flex', gap: 8, alignItems: 'center' }}>
                  <span style={{ width: 12, height: 12, borderRadius: 3, background: p.color }} />
                  {p.name}
                </span>
              }
              secondary={<Chip size="small" label={`${p.taskCount} tasks`} />}
            />
          </ListItem>
        ))}
        {projects.length === 0 && <Typography variant="body2">No deleted projects.</Typography>}
      </List>
    </Paper>
  );
}

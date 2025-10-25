import {
  Chip,
  IconButton,
  List,
  ListItem,
  ListItemText,
  Paper,
  Stack,
  Tooltip,
  Typography,
} from '@mui/material';
import DeleteOutlineIcon from '@mui/icons-material/DeleteOutline';
import RestoreFromTrashIcon from '@mui/icons-material/RestoreFromTrash';
import VisibilityIcon from '@mui/icons-material/Visibility';
import { Link as RouterLink } from 'react-router-dom';
import type { Project } from '../models/project';

export default function ProjectList({
  projects,
  onDelete,
  onRestore,
}: {
  projects: Project[];
  onDelete: (id: string) => Promise<void> | void;
  onRestore: (id: string) => Promise<void> | void;
}) {
  return (
    <Paper sx={{ p: 2 }}>
      <Typography variant="h6" gutterBottom>
        Projects
      </Typography>
      <List>
        {projects.map(p => (
          <ListItem
            key={p.id}
            secondaryAction={
              <Stack direction="row" spacing={1}>
                <Tooltip title="View tasks">
                  <IconButton edge="end" component={RouterLink} to={`/?projectId=${p.id}`}>
                    <VisibilityIcon />
                  </IconButton>
                </Tooltip>
                <Tooltip title="Soft delete">
                  <IconButton edge="end" onClick={() => onDelete(p.id)}>
                    <DeleteOutlineIcon />
                  </IconButton>
                </Tooltip>
                <Tooltip title="Restore">
                  <IconButton edge="end" onClick={() => onRestore(p.id)}>
                    <RestoreFromTrashIcon />
                  </IconButton>
                </Tooltip>
              </Stack>
            }
          >
            <ListItemText
              primary={
                <RouterLink
                  to={`/?projectId=${p.id}`}
                  style={{ textDecoration: 'none', color: 'inherit' }}
                >
                  <span style={{ display: 'inline-flex', gap: 8, alignItems: 'center' }}>
                    <span
                      style={{
                        width: 12,
                        height: 12,
                        borderRadius: 3,
                        background: p.color,
                        display: 'inline-block',
                      }}
                    />
                    {p.name}
                  </span>
                </RouterLink>
              }
              secondary={<Chip size="small" label={`${p.taskCount} tasks`} />}
            />
          </ListItem>
        ))}
        {projects.length === 0 && <Typography variant="body2">No projects yet.</Typography>}
      </List>
    </Paper>
  );
}

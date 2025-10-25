import { IconButton, Menu, MenuItem, ListItemIcon, ListItemText } from '@mui/material';
import DriveFileMoveIcon from '@mui/icons-material/DriveFileMove';
import { useState } from 'react';
import type { Project } from '../models/project';

export default function MoveTaskMenu({
  projects,
  onMove,
}: {
  projects: Project[];
  onMove: (projectId: string) => void;
}) {
  const [anchorEl, setAnchorEl] = useState<null | HTMLElement>(null);

  return (
    <>
      <IconButton title="Move to project" onClick={e => setAnchorEl(e.currentTarget)}>
        <DriveFileMoveIcon />
      </IconButton>
      <Menu anchorEl={anchorEl} open={!!anchorEl} onClose={() => setAnchorEl(null)}>
        {projects.map(p => (
          <MenuItem
            key={p.id}
            onClick={() => {
              onMove(p.id);
              setAnchorEl(null);
            }}
          >
            <ListItemIcon>
              <span
                style={{
                  width: 12,
                  height: 12,
                  borderRadius: 3,
                  background: p.color,
                  display: 'inline-block',
                }}
              />
            </ListItemIcon>
            <ListItemText>{p.name}</ListItemText>
          </MenuItem>
        ))}
      </Menu>
    </>
  );
}

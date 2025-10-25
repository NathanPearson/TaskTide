import { Button, Paper, Stack, TextField, Typography, MenuItem, Select } from '@mui/material';
import { useState } from 'react';
import type { CreateTaskInput } from '../models/task';
import type { Project } from '../models/project';

export default function TaskForm({
  onSubmit,
  busy,
  projects,
  defaultProjectId,
}: {
  onSubmit: (input: CreateTaskInput) => Promise<void> | void;
  busy?: boolean;
  projects: Project[];
  defaultProjectId?: string;
}) {
  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [projectId, setProjectId] = useState<string>(defaultProjectId ?? '');

  const submit = async (e: React.FormEvent) => {
    e.preventDefault();
    await onSubmit({
      title: title.trim(),
      description: description ? description : undefined,
      projectId,
    });
    setTitle('');
    setDescription('');
  };

  return (
    <Paper sx={{ p: 2 }} component="form" onSubmit={submit}>
      <Typography variant="h6" gutterBottom>
        New Task
      </Typography>
      <Stack direction={{ xs: 'column', sm: 'row' }} spacing={2}>
        <TextField label="Title" value={title} onChange={e => setTitle(e.target.value)} fullWidth />
        <TextField
          label="Description"
          value={description}
          onChange={e => setDescription(e.target.value)}
          fullWidth
        />
        <Select
          displayEmpty
          value={projectId}
          onChange={e => setProjectId(String(e.target.value))}
          sx={{ minWidth: 220 }}
        >
          <MenuItem value="">
            <em>Select a project…</em>
          </MenuItem>
          {projects.map(p => (
            <MenuItem key={p.id} value={p.id}>
              {p.name}
            </MenuItem>
          ))}
        </Select>
        <Button type="submit" variant="contained" disabled={!title.trim() || !projectId || busy}>
          Create
        </Button>
      </Stack>
    </Paper>
  );
}

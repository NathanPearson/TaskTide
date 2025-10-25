import { useState } from 'react';
import { Paper, Stack, TextField, Button, Typography } from '@mui/material';
import type { CreateTaskInput } from '../models/task';

export default function TaskForm({
  onSubmit,
  busy,
}: {
  onSubmit: (t: CreateTaskInput) => Promise<void> | void;
  busy: boolean;
}) {
  const [title, setTitle] = useState('');
  const [desc, setDesc] = useState('');
  return (
    <Paper sx={{ p: 2 }}>
      <Typography variant="h6" gutterBottom>
        Add Task
      </Typography>
      <Stack direction={{ xs: 'column', sm: 'row' }} spacing={2}>
        <TextField label="Title" value={title} onChange={e => setTitle(e.target.value)} fullWidth />
        <TextField
          label="Description"
          value={desc}
          onChange={e => setDesc(e.target.value)}
          fullWidth
        />
        <Button
          variant="contained"
          disabled={!title.trim() || busy}
          onClick={async () => {
            await onSubmit({ title: title.trim(), description: desc || undefined });
            setTitle('');
            setDesc('');
          }}
        >
          Add
        </Button>
      </Stack>
    </Paper>
  );
}

import { Button, Paper, Stack, TextField, Typography } from '@mui/material';
import { useState } from 'react';

export default function ProjectForm({
  onSubmit,
  busy,
}: {
  onSubmit: (input: { name: string; color: string }) => Promise<void> | void;
  busy?: boolean;
}) {
  const [name, setName] = useState('');
  const [color, setColor] = useState('#1976d2');

  const submit = async (e: React.FormEvent) => {
    e.preventDefault();
    const trimmed = name.trim();
    if (!trimmed) return;
    await onSubmit({ name: trimmed, color });
    setName('');
  };

  return (
    <Paper sx={{ p: 2, width: '100%' }} component="form" onSubmit={submit}>
      <Typography variant="h6" gutterBottom>
        New Project
      </Typography>

      <Stack
        direction={{ xs: 'column', md: 'row' }}
        spacing={2}
        alignItems={{ xs: 'stretch', md: 'center' }}
        useFlexGap
        flexWrap={{ md: 'wrap' as const }}
      >
        <TextField
          label="Name"
          value={name}
          onChange={e => setName(e.target.value)}
          fullWidth
          sx={{ flex: { md: 1 } }}
        />

        <TextField
          type="color"
          label="Color"
          value={color}
          onChange={e => setColor(e.target.value)}
          InputLabelProps={{ shrink: true }}
          sx={{ width: { xs: '100%', md: 140 } }}
        />

        <Button
          type="submit"
          variant="contained"
          disabled={!name.trim() || busy}
          sx={{ whiteSpace: 'nowrap', alignSelf: { xs: 'stretch', md: 'center' } }}
        >
          Create
        </Button>
      </Stack>
    </Paper>
  );
}

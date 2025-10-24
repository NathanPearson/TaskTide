import { useEffect, useState } from 'react';
import {
  AppBar,
  Box,
  Container,
  IconButton,
  Toolbar,
  Typography,
  Button,
  Paper,
  Stack,
  TextField,
  Grid,
  List,
  ListItem,
  ListItemText,
  Checkbox,
} from '@mui/material';
import MenuIcon from '@mui/icons-material/Menu';
import { createTask, listTasks, completeTask, type TaskItem } from './api/tasks';

export default function App() {
  const [tasks, setTasks] = useState<TaskItem[]>([]);
  const [title, setTitle] = useState('');
  const [desc, setDesc] = useState('');

  const refresh = () => listTasks().then(setTasks);

  useEffect(() => {
    refresh().catch(console.error);
  }, []);

  async function onAdd(e: React.FormEvent) {
    e.preventDefault();
    if (!title.trim()) return;
    await createTask({ title: title.trim(), description: desc || undefined });
    setTitle('');
    setDesc('');
    await refresh();
  }

  async function onComplete(id: string) {
    await completeTask(id);
    await refresh();
  }

  return (
    <Box sx={{ minHeight: '100vh', bgcolor: 'background.default' }}>
      <AppBar position="static" color="primary">
        <Toolbar>
          <IconButton size="large" edge="start" color="inherit" sx={{ mr: 2 }}>
            <MenuIcon />
          </IconButton>
          <Typography variant="h6" sx={{ flexGrow: 1 }}>
            TaskTide
          </Typography>
          <Button color="inherit" href="http://localhost:5249/swagger" target="_blank">
            Swagger
          </Button>
        </Toolbar>
      </AppBar>

      <Container sx={{ py: 4 }}>
        <Stack spacing={3}>
          <Paper sx={{ p: 2 }}>
            <Typography variant="h6" gutterBottom>
              Add Task
            </Typography>
            <Box component="form" onSubmit={onAdd}>
              <Grid container spacing={2}>
                <Grid item xs={12} sm={6}>
                  <TextField
                    label="Title"
                    fullWidth
                    value={title}
                    onChange={e => setTitle(e.target.value)}
                  />
                </Grid>
                <Grid item xs={12} sm={6}>
                  <TextField
                    label="Description"
                    fullWidth
                    value={desc}
                    onChange={e => setDesc(e.target.value)}
                  />
                </Grid>
                <Grid item xs={12}>
                  <Button type="submit" variant="contained">
                    Add
                  </Button>
                </Grid>
              </Grid>
            </Box>
          </Paper>

          <Paper sx={{ p: 2 }}>
            <Typography variant="h6" gutterBottom>
              Tasks
            </Typography>
            <List>
              {tasks.map(t => (
                <ListItem
                  key={t.id}
                  secondaryAction={
                    <Checkbox
                      edge="end"
                      checked={t.isCompleted}
                      onChange={() => onComplete(t.id)}
                    />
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
        </Stack>
      </Container>
    </Box>
  );
}

import { useEffect, useState } from "react";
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
} from "@mui/material";
import MenuIcon from "@mui/icons-material/Menu";

type Health = { status: string };

export default function App() {
  const [health, setHealth] = useState<Health | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    fetch("/health")
      .then(async (r) => {
        if (!r.ok) throw new Error(`HTTP ${r.status}`);
        return r.json();
      })
      .then((data: Health) => setHealth(data))
      .catch((e) => setError(String(e)));
  }, []);

  return (
    <Box sx={{ minHeight: "100vh", bgcolor: "background.default" }}>
      <AppBar position="static" color="primary">
        <Toolbar>
          <IconButton size="large" edge="start" color="inherit" sx={{ mr: 2 }}>
            <MenuIcon />
          </IconButton>
          <Typography variant="h6" sx={{ flexGrow: 1 }}>
            TaskTide
          </Typography>
          <Button
            color="inherit"
            href="http://localhost:5249/swagger"
            target="_blank"
            rel="noreferrer"
          >
            Swagger
          </Button>
        </Toolbar>
      </AppBar>

      <Container sx={{ py: 4 }}>
        <Stack spacing={2}>
          <Typography variant="h4">Welcome 👋</Typography>
          <Paper sx={{ p: 2 }}>
            <Typography variant="subtitle1" gutterBottom>
              API Health
            </Typography>
            <Typography variant="body2" sx={{ fontFamily: "monospace" }}>
              {error
                ? `Error: ${error}`
                : JSON.stringify(health ?? { status: "loading..." })}
            </Typography>
          </Paper>
        </Stack>
      </Container>
    </Box>
  );
}

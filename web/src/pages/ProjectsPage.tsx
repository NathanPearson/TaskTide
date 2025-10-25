import {
  Alert,
  CircularProgress,
  Stack,
  Accordion,
  AccordionSummary,
  AccordionDetails,
  Button,
  Typography,
  Container,
} from '@mui/material';
import ExpandMoreIcon from '@mui/icons-material/ExpandMore';
import { Link as RouterLink } from 'react-router-dom';
import { useProjects } from '../hooks/useProjects';
import { useDeletedProjects } from '../hooks/useDeletedProjects';
import ProjectForm from '../components/ProjectForm';
import ProjectList from '../components/ProjectList';
import DeletedProjectList from '../components/DeletedProjectList';

export default function ProjectsPage() {
  const { projects, error, busy, add, remove, restore, refresh } = useProjects();
  const {
    projects: deleted,
    error: delError,
    restore: restoreDeleted,
    refresh: refreshDeleted,
  } = useDeletedProjects();

  if ((!projects && !error) || (!deleted && !delError)) return <CircularProgress />;

  const handleDelete = async (id: string) => {
    await remove(id);
    await Promise.all([refresh(), refreshDeleted()]);
  };

  const handleRestoreActive = async (id: string) => {
    await restore(id);
    await Promise.all([refresh(), refreshDeleted()]);
  };

  const handleRestoreDeleted = async (id: string) => {
    await restoreDeleted(id);
    await Promise.all([refresh(), refreshDeleted()]);
  };

  return (
    <Container sx={{ py: 3 }}>
      {(error || delError) && <Alert severity="error">{error ?? delError}</Alert>}

      <Stack
        direction={{ xs: 'column', sm: 'row' }}
        spacing={2}
        alignItems={{ xs: 'stretch', sm: 'center' }}
        sx={{ mb: 2 }}
      >
        <Typography variant="h5" sx={{ flexGrow: 1 }}>
          Projects
        </Typography>
        <Button component={RouterLink} to="/" variant="outlined">
          Back to Tasks
        </Button>
      </Stack>

      <Stack spacing={2}>
        <ProjectForm onSubmit={add} busy={busy} />

        <ProjectList
          projects={projects ?? []}
          onDelete={handleDelete}
          onRestore={handleRestoreActive}
        />

        <Accordion>
          <AccordionSummary expandIcon={<ExpandMoreIcon />}>Deleted Projects</AccordionSummary>
          <AccordionDetails>
            <DeletedProjectList projects={deleted ?? []} onRestore={handleRestoreDeleted} />
          </AccordionDetails>
        </Accordion>
      </Stack>
    </Container>
  );
}

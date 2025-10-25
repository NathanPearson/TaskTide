export type Task = {
  id: string;
  title: string;
  description?: string | null;
  dueUtc?: string | null;
  isCompleted: boolean;
  projectId?: string | null;
  isDeleted?: boolean;
};

export type CreateTaskInput = {
  title: string;
  description?: string | null;
  projectId: string;
  dueUtc?: string | null;
};

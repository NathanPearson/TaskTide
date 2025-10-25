export type Task = {
  id: string;
  title: string;
  description?: string | null;
  dueUtc?: string | null;
  isCompleted: boolean;
};

export type CreateTaskInput = {
  title: string;
  description?: string;
  dueUtc?: string | null;
};

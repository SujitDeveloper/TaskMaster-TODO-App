export interface Task {
  id: number;
  title: string;
  description?: string;
  completed: boolean;
  dueDate?: string;
  reminderTime?: string;
  created_at: string;
  updated_at: string;
}

export type TaskFilter = "all" | "active" | "completed";

export interface TaskFormData {
  title: string;
  description?: string;
  dueDate?: string;
  reminderTime?: string;
}

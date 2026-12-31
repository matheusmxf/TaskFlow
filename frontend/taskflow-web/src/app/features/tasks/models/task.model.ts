export interface Task {
  id: number;
  title: string;
  description: string | null;
  priority: number;
  status: number;
  dueDate: string | null;
  categoryId: number | null;
  createdAtUtc: string;
  updatedAtUtc: string;
  completedAtUtc: string | null;
}

export interface PagedResponse<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
}

export interface TaskFormData {
  title: string;
  description: string | null;
  priority: number;
  status: number;
  dueDate: string | null;
  categoryId: number | null;
}

export interface TaskQuery {
  search?: string;
  status?: number;
  priority?: number;
  categoryId?: number;
  page: number;
  pageSize: number;
}
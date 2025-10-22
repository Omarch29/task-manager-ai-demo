export interface Task {
  id: number;
  title: string;
  description: string;
  createdAt: string;
  isCompleted: boolean;
  completedAt?: string;
}

export interface CreateTaskRequest {
  title: string;
  description: string;
}

export interface CompletedTasksFilter {
  fromDate?: string;
  toDate?: string;
}

export interface SummaryResponse {
  summary: string;
}
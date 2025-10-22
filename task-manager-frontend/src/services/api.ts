import axios, { AxiosResponse } from 'axios';
import { Task, CreateTaskRequest, SummaryResponse, CompletedTasksFilter } from '../types/task';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'https://localhost:7001/api';

// Create axios instance with default configuration
const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Add response interceptor for error handling
apiClient.interceptors.response.use(
  (response: AxiosResponse) => response,
  (error) => {
    console.error('API Error:', error.response?.data || error.message);
    
    // Enhanced error handling for connection issues
    if (error.code === 'ERR_NETWORK' || error.code === 'ECONNREFUSED') {
      const baseUrl = API_BASE_URL.replace('/api', '');
      const errorMessage = `Could not connect to backend server at ${baseUrl}. Please ensure: 1) Backend is running on port 7001, or 2) Create task-manager-frontend/.env file with VITE_API_BASE_URL=${baseUrl}/api`;
      console.error('Connection Error:', errorMessage);
      error.userMessage = errorMessage;
    }
    
    return Promise.reject(error);
  }
);

export class ApiService {
  /**
   * Get all tasks from the server
   */
  static async getAllTasks(): Promise<Task[]> {
    try {
      const response = await apiClient.get<Task[]>('/tasks');
      return response.data;
    } catch (error: any) {
      console.error('Failed to fetch tasks:', error);
      if (error.userMessage) {
        throw new Error(error.userMessage);
      }
      throw new Error('Failed to fetch tasks from server');
    }
  }

  /**
   * Create a new task
   */
  static async createTask(taskData: CreateTaskRequest): Promise<Task> {
    try {
      const response = await apiClient.post<Task>('/tasks', taskData);
      return response.data;
    } catch (error: any) {
      console.error('Failed to create task:', error);
      if (error.userMessage) {
        throw new Error(error.userMessage);
      }
      throw new Error('Failed to create task');
    }
  }

  /**
   * Get AI-generated summary of all tasks
   */
  static async getSummary(): Promise<string> {
    try {
      const response = await apiClient.post<SummaryResponse>('/tasks/summarize');
      return response.data.summary;
    } catch (error: any) {
      console.error('Failed to get summary:', error);
      if (error.userMessage) {
        throw new Error(error.userMessage);
      }
      throw new Error('Failed to generate AI summary');
    }
  }

  /**
   * Mark a task as completed
   */
  static async completeTask(taskId: number): Promise<Task> {
    try {
      const response = await apiClient.put<Task>(`/tasks/${taskId}/complete`);
      return response.data;
    } catch (error: any) {
      console.error('Failed to complete task:', error);
      
      // Handle specific error cases
      if (error.response?.status === 404) {
        throw new Error('Task not found');
      }
      if (error.response?.status === 400) {
        throw new Error(error.response.data?.message || 'Task cannot be completed');
      }
      if (error.userMessage) {
        throw new Error(error.userMessage);
      }
      throw new Error('Failed to complete task');
    }
  }

  /**
   * Get completed tasks with optional date filtering
   */
  static async getCompletedTasks(filter?: CompletedTasksFilter): Promise<Task[]> {
    try {
      const params = new URLSearchParams();
      
      if (filter?.fromDate) {
        params.append('fromDate', filter.fromDate);
      }
      if (filter?.toDate) {
        params.append('toDate', filter.toDate);
      }

      const queryString = params.toString();
      const url = queryString ? `/tasks/completed?${queryString}` : '/tasks/completed';
      
      const response = await apiClient.get<Task[]>(url);
      return response.data;
    } catch (error: any) {
      console.error('Failed to fetch completed tasks:', error);
      
      // Handle specific error cases
      if (error.response?.status === 400) {
        throw new Error(error.response.data?.message || 'Invalid date range parameters');
      }
      if (error.userMessage) {
        throw new Error(error.userMessage);
      }
      throw new Error('Failed to fetch completed tasks');
    }
  }
}

export default ApiService;
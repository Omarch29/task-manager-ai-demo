import axios, { AxiosResponse } from 'axios';
import { Task, CreateTaskRequest, SummaryResponse } from '../types/task';

const API_BASE_URL = 'http://localhost:5000/api';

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
    } catch (error) {
      console.error('Failed to fetch tasks:', error);
      throw new Error('Failed to fetch tasks');
    }
  }

  /**
   * Create a new task
   */
  static async createTask(taskData: CreateTaskRequest): Promise<Task> {
    try {
      const response = await apiClient.post<Task>('/tasks', taskData);
      return response.data;
    } catch (error) {
      console.error('Failed to create task:', error);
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
    } catch (error) {
      console.error('Failed to get summary:', error);
      throw new Error('Failed to generate summary');
    }
  }
}

export default ApiService;
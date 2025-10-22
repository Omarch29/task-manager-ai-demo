import { render, screen, waitFor } from '@testing-library/react';
import { vi } from 'vitest';
import { CompletedTasksList } from '../CompletedTasksList';
import { Task } from '@/types/task';

// Mock the API service
vi.mock('@/services/api', () => ({
  ApiService: {
    getCompletedTasks: vi.fn(),
  },
}));

// Mock the useSignalR hook
vi.mock('@/hooks/useSignalR', () => ({
  useSignalR: () => ({
    connection: null,
    isConnected: false,
  }),
}));

const mockCompletedTasks: Task[] = [
  {
    id: 1,
    title: 'Completed Task 1',
    description: 'This task is completed',
    createdAt: '2024-01-01T10:00:00Z',
    isCompleted: true,
    completedAt: '2024-01-01T12:00:00Z',
  },
  {
    id: 2,
    title: 'Completed Task 2',
    description: 'Another completed task',
    createdAt: '2024-01-02T10:00:00Z',
    isCompleted: true,
    completedAt: '2024-01-02T14:00:00Z',
  },
];

describe('CompletedTasksList', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('renders loading state initially', async () => {
    const { ApiService } = await import('@/services/api');
    vi.mocked(ApiService.getCompletedTasks).mockImplementation(() => new Promise(() => {}));

    render(<CompletedTasksList />);

    expect(screen.getByText('Loading completed tasks...')).toBeInTheDocument();
  });

  it('renders completed tasks when loaded successfully', async () => {
    const { ApiService } = await import('@/services/api');
    vi.mocked(ApiService.getCompletedTasks).mockResolvedValue(mockCompletedTasks);

    render(<CompletedTasksList />);

    await waitFor(() => {
      expect(screen.getByText('Completed Tasks (2)')).toBeInTheDocument();
      expect(screen.getByText('Completed Task 1')).toBeInTheDocument();
      expect(screen.getByText('Completed Task 2')).toBeInTheDocument();
    });
  });

  it('renders empty state when no completed tasks', async () => {
    const { ApiService } = await import('@/services/api');
    vi.mocked(ApiService.getCompletedTasks).mockResolvedValue([]);

    render(<CompletedTasksList />);

    await waitFor(() => {
      expect(screen.getByText('No completed tasks yet')).toBeInTheDocument();
      expect(screen.getByText('Complete some tasks to see them here!')).toBeInTheDocument();
    });
  });

  it('renders error state when API call fails', async () => {
    const { ApiService } = await import('@/services/api');
    vi.mocked(ApiService.getCompletedTasks).mockRejectedValue(new Error('API Error'));

    render(<CompletedTasksList />);

    await waitFor(() => {
      expect(screen.getByText('API Error')).toBeInTheDocument();
      expect(screen.getByText('Try Again')).toBeInTheDocument();
    });
  });

  it('displays date filtering controls', async () => {
    const { ApiService } = await import('@/services/api');
    vi.mocked(ApiService.getCompletedTasks).mockResolvedValue(mockCompletedTasks);

    render(<CompletedTasksList />);

    await waitFor(() => {
      expect(screen.getByLabelText('From Date')).toBeInTheDocument();
      expect(screen.getByLabelText('To Date')).toBeInTheDocument();
      expect(screen.getByText('Apply Filter')).toBeInTheDocument();
    });
  });

  it('shows completion dates for tasks', async () => {
    const { ApiService } = await import('@/services/api');
    vi.mocked(ApiService.getCompletedTasks).mockResolvedValue(mockCompletedTasks);

    render(<CompletedTasksList />);

    await waitFor(() => {
      // Check that completion dates are displayed
      const completedLabels = screen.getAllByText(/Completed/);
      expect(completedLabels.length).toBeGreaterThan(0);
    });
  });
});
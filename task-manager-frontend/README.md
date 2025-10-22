# Task Manager Frontend

A modern React application built with Vite, TypeScript, and ShadCN UI components for real-time task management.

## 🚀 Technology Stack

- **React 18** - Modern UI library with hooks
- **Vite** - Fast build tool and development server
- **TypeScript** - Type-safe JavaScript development
- **ShadCN UI** - Beautiful and accessible component library
- **Tailwind CSS** - Utility-first CSS framework
- **SignalR Client** - Real-time communication with backend
- **Axios** - HTTP client for API requests
- **React Testing Library** - Component testing framework
- **Vitest** - Fast unit test runner

## 📁 Project Structure

```
task-manager-frontend/
├── src/
│   ├── components/           # React components
│   │   ├── ui/              # ShadCN UI components
│   │   ├── TaskForm.tsx     # Task creation form
│   │   ├── TaskList.tsx     # Task display list
│   │   ├── TaskSummary.tsx  # AI summary component
│   │   └── __tests__/       # Component tests
│   ├── hooks/               # Custom React hooks
│   │   ├── useSignalR.ts    # SignalR connection hook
│   │   └── __tests__/       # Hook tests
│   ├── services/            # API and external services
│   │   └── api.ts           # HTTP API client
│   ├── types/               # TypeScript type definitions
│   │   └── task.ts          # Task-related types
│   ├── lib/                 # Utility functions
│   │   └── utils.ts         # Helper utilities
│   ├── test/                # Test configuration
│   │   └── setup.ts         # Test setup file
│   ├── App.tsx              # Main application component
│   ├── main.tsx             # Application entry point
│   └── index.css            # Global styles
├── docs/                    # Docusaurus documentation
├── public/                  # Static assets
├── package.json             # Dependencies and scripts
├── vite.config.ts           # Vite configuration
├── vitest.config.ts         # Test configuration
├── tailwind.config.js       # Tailwind CSS configuration
└── tsconfig.json            # TypeScript configuration
```##
 🏗️ Component Architecture

```mermaid
graph TB
    subgraph "App Component"
        APP[App.tsx]
    end
    
    subgraph "Feature Components"
        TF[TaskForm]
        TL[TaskList]
        TS[TaskSummary]
    end
    
    subgraph "UI Components"
        BTN[Button]
        INP[Input]
        CRD[Card]
        TXT[Textarea]
    end
    
    subgraph "Custom Hooks"
        SR[useSignalR]
    end
    
    subgraph "Services"
        API[API Service]
        SRC[SignalR Client]
    end
    
    subgraph "External Systems"
        BE[Backend API]
        HUB[SignalR Hub]
    end
    
    APP --> TF
    APP --> TL
    APP --> TS
    TF --> BTN
    TF --> INP
    TF --> TXT
    TL --> CRD
    TS --> CRD
    TS --> BTN
    TF --> SR
    TL --> SR
    SR --> SRC
    TF --> API
    TL --> API
    TS --> API
    API --> BE
    SRC --> HUB
```

## 🛠️ Setup Instructions

### Prerequisites

- [Node.js 18+](https://nodejs.org/)
- [npm](https://www.npmjs.com/) or [yarn](https://yarnpkg.com/)

### Installation

1. **Navigate to frontend directory**
   ```bash
   cd task-manager-frontend
   ```

2. **Install dependencies**
   ```bash
   npm install
   ```

3. **Configure environment variables**
   Create a `.env` file in the root directory:
   ```env
   VITE_API_BASE_URL=https://localhost:7001
   ```

4. **Start development server**
   ```bash
   npm run dev
   ```

   The application will be available at `http://localhost:5173`

### Available Scripts

```bash
# Development
npm run dev          # Start development server with HMR
npm run build        # Build for production
npm run preview      # Preview production build locally

# Testing
npm test             # Run tests once
npm run test:watch   # Run tests in watch mode
npm run test:ui      # Run tests with UI interface

# Code Quality
npm run lint         # Run ESLint
npm run type-check   # Run TypeScript compiler check

# Documentation
npm run docs:dev     # Start Docusaurus development server
npm run docs:build   # Build documentation site
```##
 🧩 Core Components

### TaskForm Component

Creates new tasks with real-time validation and submission.

```typescript
interface TaskFormProps {
  onTaskCreated?: (task: Task) => void;
}

// Usage
<TaskForm onTaskCreated={(task) => console.log('New task:', task)} />
```

**Features:**
- Form validation with error messages
- Loading states during submission
- Real-time task broadcasting via SignalR
- ShadCN UI components (Input, Textarea, Button)
- Accessibility compliant

### TaskList Component

Displays all tasks with real-time updates.

```typescript
interface TaskListProps {
  className?: string;
}

// Usage
<TaskList className="custom-styles" />
```

**Features:**
- Real-time task updates via SignalR
- Responsive card-based layout
- Loading and empty states
- Automatic scrolling for new tasks
- ShadCN Card components

### TaskSummary Component

Generates and displays AI-powered task summaries.

```typescript
interface TaskSummaryProps {
  onSummaryGenerated?: (summary: string) => void;
}

// Usage
<TaskSummary onSummaryGenerated={(summary) => console.log(summary)} />
```

**Features:**
- AI-powered summarization
- Loading states with spinner
- Error handling with fallback messages
- ShadCN Alert and Button components
- Retry functionality

## 🎣 Custom Hooks

### useSignalR Hook

Manages SignalR connection and real-time events.

```typescript
interface UseSignalRReturn {
  connection: HubConnection | null;
  isConnected: boolean;
  error: string | null;
}

// Usage
const { connection, isConnected, error } = useSignalR('https://localhost:7001/taskHub');

// Listen for events
useEffect(() => {
  if (connection) {
    connection.on('TaskAdded', (task: Task) => {
      console.log('New task received:', task);
    });
  }
}, [connection]);
```

**Features:**
- Automatic connection management
- Reconnection with exponential backoff
- Connection state tracking
- Error handling and reporting
- Event listener management## 🌐 Service
s

### API Service

HTTP client for backend communication using Axios.

```typescript
class ApiService {
  async getTasks(): Promise<Task[]>
  async createTask(task: CreateTaskRequest): Promise<Task>
  async summarizeTasks(): Promise<{ summary: string }>
}

// Usage
import { apiService } from './services/api';

const tasks = await apiService.getTasks();
const newTask = await apiService.createTask({
  title: 'New Task',
  description: 'Task description'
});
```

**Features:**
- Type-safe API calls
- Error handling with custom exceptions
- Request/response interceptors
- Automatic JSON serialization
- Base URL configuration

## 📝 TypeScript Types

### Core Interfaces

```typescript
// Task entity
interface Task {
  id: number;
  title: string;
  description: string;
  createdAt: string;
}

// Task creation request
interface CreateTaskRequest {
  title: string;
  description: string;
}

// API response for summaries
interface SummaryResponse {
  summary: string;
}
```

## 🧪 Testing

### Component Testing

Tests use React Testing Library and Vitest for comprehensive coverage.

```bash
# Run all tests
npm test

# Run tests in watch mode
npm run test:watch

# Run tests with coverage
npm run test:coverage
```

### Test Structure

```
src/
├── components/__tests__/
│   ├── TaskForm.test.tsx
│   ├── TaskList.test.tsx
│   └── TaskSummary.test.tsx
└── hooks/__tests__/
    └── useSignalR.test.ts
```

### Example Test

```typescript
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { TaskForm } from '../TaskForm';

test('creates task when form is submitted', async () => {
  render(<TaskForm />);
  
  fireEvent.change(screen.getByLabelText(/title/i), {
    target: { value: 'Test Task' }
  });
  
  fireEvent.change(screen.getByLabelText(/description/i), {
    target: { value: 'Test Description' }
  });
  
  fireEvent.click(screen.getByRole('button', { name: /create task/i }));
  
  await waitFor(() => {
    expect(screen.getByText(/task created successfully/i)).toBeInTheDocument();
  });
});
```## 🎨
 Styling and UI

### ShadCN UI Components

The application uses ShadCN UI for consistent, accessible components:

- **Button** - Various styles and sizes
- **Input** - Text input with validation states
- **Textarea** - Multi-line text input
- **Card** - Content containers with headers and descriptions
- **Alert** - Status messages and notifications

### Tailwind CSS

Utility-first CSS framework for rapid UI development:

```css
/* Example component styles */
.task-card {
  @apply bg-white rounded-lg shadow-md p-6 mb-4 border border-gray-200;
}

.task-title {
  @apply text-lg font-semibold text-gray-900 mb-2;
}

.task-description {
  @apply text-gray-600 text-sm leading-relaxed;
}
```

### Responsive Design

The application is fully responsive with mobile-first design:

- **Mobile** (320px+) - Single column layout
- **Tablet** (768px+) - Two column layout
- **Desktop** (1024px+) - Three column layout with sidebar

## 🔧 Configuration

### Vite Configuration

```typescript
// vite.config.ts
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: 'https://localhost:7001',
        changeOrigin: true,
        secure: false
      }
    }
  }
});
```

### TypeScript Configuration

```json
{
  "compilerOptions": {
    "target": "ES2020",
    "lib": ["ES2020", "DOM", "DOM.Iterable"],
    "module": "ESNext",
    "skipLibCheck": true,
    "moduleResolution": "bundler",
    "allowImportingTsExtensions": true,
    "resolveJsonModule": true,
    "isolatedModules": true,
    "noEmit": true,
    "jsx": "react-jsx",
    "strict": true,
    "noUnusedLocals": true,
    "noUnusedParameters": true,
    "noFallthroughCasesInSwitch": true,
    "baseUrl": ".",
    "paths": {
      "@/*": ["./src/*"]
    }
  }
}
```

## 🚀 Production Build

### Building for Production

```bash
# Build the application
npm run build

# Preview the production build
npm run preview
```

### Deployment Options

**Static Hosting:**
- **Netlify** - Automatic deployments from Git
- **Vercel** - Zero-configuration deployments
- **GitHub Pages** - Free hosting for public repositories

**Cloud Platforms:**
- **Azure Static Web Apps** - Integrated with Azure services
- **AWS S3 + CloudFront** - Scalable static hosting
- **Google Cloud Storage** - Global CDN distribution### En
vironment Variables

```env
# Development
VITE_API_BASE_URL=https://localhost:7001

# Production
VITE_API_BASE_URL=https://your-api-domain.com
```

## 📚 Documentation

### Component Documentation

Comprehensive documentation is available using Docusaurus:

```bash
# Start documentation server
npm run docs:dev

# Build documentation
npm run docs:build
```

**Documentation includes:**
- Component API references
- Usage examples with code snippets
- Interactive component playground
- Hook documentation and examples
- Service integration guides

### Storybook (Future Enhancement)

Consider adding Storybook for component development:

```bash
# Install Storybook
npx storybook@latest init

# Run Storybook
npm run storybook
```

## 🔒 Security Considerations

### Input Validation

- Client-side validation for user experience
- Server-side validation for security
- XSS prevention through React's built-in protection
- CSRF protection via SameSite cookies

### API Security

- HTTPS enforcement in production
- API key management through environment variables
- CORS configuration for allowed origins
- Rate limiting on API endpoints

## 📊 Performance Optimization

### Code Splitting

Vite automatically handles code splitting for optimal loading:

```typescript
// Lazy loading components
const TaskList = lazy(() => import('./components/TaskList'));
const TaskSummary = lazy(() => import('./components/TaskSummary'));

// Usage with Suspense
<Suspense fallback={<div>Loading...</div>}>
  <TaskList />
</Suspense>
```

### Bundle Analysis

```bash
# Analyze bundle size
npm run build -- --analyze

# Check bundle with webpack-bundle-analyzer
npx webpack-bundle-analyzer dist/assets/*.js
```

## 🐛 Troubleshooting

### Common Issues

**Development Server Issues:**
```bash
# Clear Vite cache
rm -rf node_modules/.vite

# Restart development server
npm run dev
```

**SignalR Connection Issues:**
- Verify backend is running on correct port
- Check CORS configuration in backend
- Ensure WebSocket support in browser

**Build Issues:**
```bash
# Clear all caches and reinstall
rm -rf node_modules package-lock.json
npm install
```

### Debugging

**React DevTools:**
- Install React Developer Tools browser extension
- Inspect component state and props
- Profile component performance

**Network Debugging:**
- Use browser DevTools Network tab
- Monitor API requests and responses
- Check SignalR WebSocket connections

## 🤝 Contributing

1. Follow the existing code style and patterns
2. Write tests for new components and hooks
3. Update documentation for new features
4. Use TypeScript for type safety
5. Follow accessibility best practices
6. Test across different browsers and devices

## 📄 License

This project is licensed under the MIT License.
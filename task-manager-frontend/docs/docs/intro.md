# Task Manager Frontend Documentation

Welcome to the Task Manager Frontend documentation! This is a comprehensive guide to the React components, hooks, and services that power our real-time task management application.

## Overview

The Task Manager Frontend is built with modern React patterns and provides a real-time, responsive interface for managing tasks. The application features:

- **Real-time Updates**: Live synchronization across multiple clients using SignalR
- **Modern UI**: Built with ShadCN UI components and Tailwind CSS
- **Type Safety**: Full TypeScript implementation
- **Responsive Design**: Works seamlessly on desktop and mobile devices
- **AI Integration**: AI-powered task summarization capabilities

## Architecture

The frontend follows a clean, modular architecture:

```
src/
├── components/          # React components
│   ├── ui/             # ShadCN UI components
│   ├── TaskForm.tsx    # Task creation form
│   ├── TaskList.tsx    # Task display list
│   └── TaskSummary.tsx # AI summary component
├── hooks/              # Custom React hooks
│   └── useSignalR.ts   # SignalR connection management
├── services/           # API and external services
│   └── api.ts          # HTTP API client
└── types/              # TypeScript type definitions
    └── task.ts         # Task-related interfaces
```

## Technology Stack

- **React 18**: Modern React with hooks and functional components
- **TypeScript**: Full type safety and better developer experience
- **Vite**: Fast build tool and development server
- **ShadCN UI**: High-quality, accessible UI components
- **Tailwind CSS**: Utility-first CSS framework
- **SignalR**: Real-time communication with the backend
- **Axios**: HTTP client for API requests

## Getting Started

To get started with the documentation, explore the different sections:

- **[Components](./components/task-form.md)**: Learn about our React components
- **[Hooks](./hooks/use-signalr.md)**: Understand our custom hooks
- **[Services](./services/api.md)**: Explore our API services
- **[Types](./types/interfaces.md)**: Review TypeScript interfaces

## Development Setup

```bash
# Install dependencies
npm install

# Start development server
npm run dev

# Start documentation server
npm run docs:start

# Run tests
npm run test
```

## Key Features

### Real-time Updates
All task operations are synchronized in real-time across connected clients using SignalR WebSocket connections.

### Form Validation
Comprehensive client-side validation with user-friendly error messages and visual feedback.

### Error Handling
Robust error handling with fallback mechanisms and user-friendly error states.

### Loading States
Proper loading indicators and skeleton states for better user experience.

### Accessibility
All components follow accessibility best practices and are keyboard navigable.
# Real-Time Task Management System

A modern, full-stack web application built with Clean Architecture principles that enables real-time task management with AI-powered summarization capabilities.

## 🏗️ Architecture Overview

```mermaid
graph TB
    subgraph "Frontend Layer"
        RC[React + Vite]
        SRC[SignalR Client]
        UI[ShadCN Components]
    end
    
    subgraph "API Layer"
        API[.NET Core Minimal API]
        SRH[SignalR Hub]
    end
    
    subgraph "Application Layer"
        MED[MediatR]
        CMD[Commands]
        QRY[Queries]
        DTO[DTOs]
        MAP[AutoMapper Profiles]
        VAL[Validators]
    end
    
    subgraph "Domain Layer"
        ENT[Domain Entities]
        INT[Domain Interfaces]
        SRV[Domain Services]
    end
    
    subgraph "Infrastructure Layer"
        EF[Entity Framework Core]
        REPO[Repositories]
        DB[(SQL Database)]
        AI[AI Service Implementation]
    end
    
    RC --> API
    RC --> SRC
    SRC --> SRH
    API --> MED
    SRH --> MED
    MED --> CMD
    MED --> QRY
    CMD --> ENT
    QRY --> ENT
    MAP --> DTO
    EF --> REPO
    REPO --> DB
    AI --> DB
```

## 🚀 Technology Stack

### Backend
- **.NET 7** - Modern web API framework
- **MediatR** - CQRS pattern implementation
- **Entity Framework Core** - ORM for data access
- **AutoMapper** - Object-to-object mapping
- **FluentValidation** - Input validation
- **SignalR** - Real-time communication
- **SQLite** - Lightweight database

### Frontend
- **React 18** - Modern UI library
- **Vite** - Fast build tool and dev server
- **TypeScript** - Type-safe JavaScript
- **ShadCN UI** - Modern component library
- **Tailwind CSS** - Utility-first CSS framework
- **SignalR Client** - Real-time communication

## 📁 Project Structure

```
TaskManager/
├── TaskManager.API/              # Web API layer (Minimal APIs)
├── TaskManager.Application/      # Application layer (CQRS, DTOs)
├── TaskManager.Domain/          # Domain layer (Entities, Interfaces)
├── TaskManager.Infrastructure/  # Infrastructure layer (EF Core, Repositories)
├── TaskManager.API.Tests/       # API integration tests
├── TaskManager.Application.Tests/ # Application unit tests
├── TaskManager.Infrastructure.Tests/ # Infrastructure tests
├── task-manager-frontend/       # React frontend application
└── TaskManager.sln             # Solution file
```

## 🚀 Quick Start (Demo Setup)

For a quick demo setup, follow these steps:

1. **Get an OpenAI API Key**
   - Visit [OpenAI Platform](https://platform.openai.com/api-keys)
   - Create an account and generate an API key
   - Keep this key handy for step 4

2. **Clone and Setup**
   ```bash
   git clone <repository-url>
   cd TaskManager
   ```

3. **Configure API Key**
   ```bash
   cd TaskManager.API
   dotnet user-secrets set "AiService:ApiKey" "your-actual-openai-api-key"
   ```

4. **Configure Frontend Environment**
   ```bash
   cd task-manager-frontend
   cp .env.example .env
   ```
   
   The `.env` file contains the backend API URLs. Update if your backend runs on a different port.

5. **Run the Backend**
   ```bash
   dotnet restore
   dotnet build
   dotnet ef database update
   dotnet run --project TaskManager.API
   ```

6. **Run the Frontend** (in a new terminal)
   ```bash
   cd task-manager-frontend
   npm install
   npm run dev
   ```

7. **Access the Application**
   - Frontend: http://localhost:5173
   - API: https://localhost:7001
   - **API Documentation (Scalar)**: https://localhost:7001/docs
   - Swagger UI: https://localhost:7001/swagger

## 🛠️ Detailed Setup Instructions

### Prerequisites

- [.NET 7 SDK](https://dotnet.microsoft.com/download/dotnet/7.0)
- [Node.js 18+](https://nodejs.org/)
- [Git](https://git-scm.com/)
- [OpenAI API Key](https://platform.openai.com/api-keys) (for AI summarization features)

### Backend Setup

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd TaskManager
   ```

2. **Configure OpenAI API Key**
   
   For development, use .NET User Secrets (recommended):
   ```bash
   cd TaskManager.API
   dotnet user-secrets set "AiService:ApiKey" "your-openai-api-key-here"
   ```
   
   Alternatively, set environment variable:
   ```bash
   # Windows (Command Prompt)
   set AiService__ApiKey=your-openai-api-key-here
   
   # Windows (PowerShell)
   $env:AiService__ApiKey="your-openai-api-key-here"
   
   # macOS/Linux
   export AiService__ApiKey="your-openai-api-key-here"
   ```

3. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

4. **Build the solution**
   ```bash
   dotnet build
   ```

5. **Run database migrations**
   ```bash
   cd TaskManager.API
   dotnet ef database update
   ```

6. **Start the API server**
   ```bash
   dotnet run --project TaskManager.API
   ```

   The API will be available at `https://localhost:7001` and `http://localhost:5001`

### Frontend Setup

1. **Navigate to frontend directory**
   ```bash
   cd task-manager-frontend
   ```

2. **Create environment configuration**
   ```bash
   cp .env.example .env
   ```
   
   **Important**: The `.env` file is required and contains the backend API URLs. If your backend runs on a different port than 7001, update the URLs in this file.

3. **Install dependencies**
   ```bash
   npm install
   ```

4. **Start the development server**
   ```bash
   npm run dev
   ```

   The frontend will be available at `http://localhost:5173`

## 🧪 Testing

### Backend Tests

Run all backend tests:
```bash
dotnet test
```

Run specific test projects:
```bash
# Unit tests
dotnet test TaskManager.Application.Tests
dotnet test TaskManager.Infrastructure.Tests

# Integration tests
dotnet test TaskManager.API.Tests
```

### Frontend Tests

Run frontend tests:
```bash
cd task-manager-frontend
npm test
```

Run tests in watch mode:
```bash
npm run test:watch
```

## 🚀 Development Environment

### Backend Development

The API includes:
- **Swagger UI** at `/swagger` for API documentation
- **Hot reload** enabled for development
- **CORS** configured for frontend access
- **Global exception handling** middleware

### Frontend Development

The React app includes:
- **Hot Module Replacement (HMR)** for instant updates
- **TypeScript** for type safety
- **ESLint** and **Prettier** for code quality
- **Vite** for fast builds and development

### Real-time Features

- Tasks are synchronized in real-time across all connected clients
- SignalR handles automatic reconnection
- AI summarization provides intelligent task overviews

## 📦 Production Deployment

### Backend Deployment

1. **Publish the application**
   ```bash
   dotnet publish TaskManager.API -c Release -o ./publish
   ```

2. **Configure production database**
   - Update connection string in `appsettings.Production.json`
   - Run migrations: `dotnet ef database update --environment Production`

3. **Deploy to hosting platform**
   - Azure App Service
   - AWS Elastic Beanstalk
   - Docker containers

### Frontend Deployment

1. **Build for production**
   ```bash
   cd task-manager-frontend
   npm run build
   ```

2. **Deploy static files**
   - Netlify
   - Vercel
   - Azure Static Web Apps
   - AWS S3 + CloudFront

### Environment Variables

**Backend (`appsettings.json`)**:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=taskmanager.db"
  },
  "Cors": {
    "AllowedOrigins": ["http://localhost:5173"]
  },
  "AiService": {
    "Provider": "OpenAI",
    "BaseUrl": "https://api.openai.com/v1",
    "Model": "gpt-3.5-turbo",
    "MaxTokens": 150,
    "Temperature": 0.7,
    "TimeoutSeconds": 30,
    "MaxRetries": 3,
    "EnableFallback": true
  }
}
```

**Required Configuration:**
- `AiService:ApiKey` - Your OpenAI API key (set via user secrets or environment variables)

**For Production:**
Set the following environment variables:
- `AiService__ApiKey` - Your OpenAI API key
- `ConnectionStrings__DefaultConnection` - Your production database connection string

**Frontend (`.env`)**:
```env
VITE_API_BASE_URL=https://localhost:7001
```

## 🔧 Configuration

### Database Configuration

The application uses SQLite by default for development. For production:

1. **SQL Server**:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=server;Database=TaskManager;Trusted_Connection=true;"
   }
   ```

2. **PostgreSQL**:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Database=taskmanager;Username=user;Password=password"
   }
   ```

### SignalR Configuration

SignalR is configured for:
- **CORS** support for cross-origin requests
- **Automatic reconnection** with exponential backoff
- **Group-based messaging** for efficient broadcasting

## 📚 Documentation

- [API Documentation](TaskManager.API/README.md) - Detailed API endpoint documentation
- [Application Layer](TaskManager.Application/README.md) - CQRS patterns and business logic
- [Domain Layer](TaskManager.Domain/README.md) - Domain entities and interfaces
- [Infrastructure Layer](TaskManager.Infrastructure/README.md) - Data access and external services
- [Frontend Documentation](task-manager-frontend/README.md) - React components and architecture

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🤖 AI Features

This application includes AI-powered task summarization using OpenAI's GPT models. The AI service provides:

- **Intelligent task summaries** - Automatically generates concise overviews of your task lists
- **Pattern recognition** - Identifies themes and priorities across tasks
- **Smart recommendations** - Suggests next steps and areas of focus
- **Fallback support** - Graceful degradation when AI services are unavailable

## 📚 API Documentation & Testing

The API includes comprehensive documentation and testing capabilities:

- **Interactive API Documentation** - Modern Scalar UI at `/docs` for testing endpoints
- **Traditional Swagger UI** - Available at `/swagger` for OpenAPI specification
- **Health Check Endpoints** - Monitor system and AI service health at `/api/health`
- **Real-time Testing** - Test SignalR connections and real-time features
- **Comprehensive OpenAPI Spec** - Detailed endpoint documentation with examples

### AI Configuration Options

The AI service can be configured in `appsettings.json`:

```json
{
  "AiService": {
    "Provider": "OpenAI",
    "Model": "gpt-3.5-turbo",        // or "gpt-4" for better quality
    "MaxTokens": 150,                // Response length limit
    "Temperature": 0.7,              // Creativity level (0.0-2.0)
    "TimeoutSeconds": 30,            // Request timeout
    "MaxRetries": 3,                 // Retry attempts
    "EnableFallback": true           // Enable graceful degradation
  }
}
```

## 🆘 Troubleshooting

### Common Issues

**Backend Issues:**
- **Port conflicts**: Change ports in `launchSettings.json`
- **Database issues**: Delete `taskmanager.db` and run migrations again
- **CORS errors**: Verify frontend URL in CORS configuration
- **AI service errors**: Verify OpenAI API key is correctly configured

**OpenAI API Issues:**
- **Authentication errors**: Check that your API key is valid and properly set
- **Rate limiting**: The app includes automatic retry logic with exponential backoff
- **Quota exceeded**: Check your OpenAI account usage and billing status
- **Network timeouts**: Increase `TimeoutSeconds` in configuration if needed

**Frontend Issues:**
- **Missing .env file**: Copy `.env.example` to `.env` in the `task-manager-frontend` directory
- **API connection**: Check `VITE_API_BASE_URL` in your `.env` file matches your backend port
- **SignalR connection**: Ensure backend is running and `VITE_SIGNALR_URL` in `.env` is correct
- **Build errors**: Clear `node_modules` and reinstall dependencies

### Getting Help

- Check the [Issues](../../issues) page for known problems
- Review component documentation in the `docs/` folder
- Examine test files for usage examples
- For OpenAI API issues, check the [OpenAI Status Page](https://status.openai.com/)
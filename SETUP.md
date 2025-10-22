# Quick Setup Guide

This guide will help you get the TaskManager demo running locally in under 5 minutes.

## Prerequisites

- [.NET 7 SDK](https://dotnet.microsoft.com/download/dotnet/7.0)
- [Node.js 18+](https://nodejs.org/)
- [OpenAI API Key](https://platform.openai.com/api-keys)

## Step-by-Step Setup

### 1. Get OpenAI API Key
1. Visit https://platform.openai.com/api-keys
2. Sign up or log in to your OpenAI account
3. Click "Create new secret key"
4. Copy the key (starts with `sk-...`)

### 2. Clone Repository
```bash
git clone <repository-url>
cd TaskManager
```

### 3. Configure OpenAI API Key
```bash
cd TaskManager.API
dotnet user-secrets set "AiService:ApiKey" "sk-your-actual-api-key-here"
```

### 4. Setup Backend
```bash
# From TaskManager root directory
dotnet restore
dotnet build
cd TaskManager.API
dotnet ef database update
dotnet run
```

Keep this terminal open. The API will run on https://localhost:7001

### 5. Setup Frontend
Open a new terminal:
```bash
cd task-manager-frontend
cp .env.example .env
npm install
npm run dev
```

**Important**: The `.env` file is required for the frontend to connect to the backend.

The frontend will run on http://localhost:5173

## Verify Setup

1. **Frontend**: Open http://localhost:5173
2. **API Documentation**: Open https://localhost:7001/docs (Scalar UI - recommended)
3. **Alternative API Docs**: Open https://localhost:7001/swagger (Swagger UI)
4. **Test AI**: Create some tasks, then click "Generate Summary" to test AI integration

## Troubleshooting

### "Could not connect to backend server"
- Ensure you created the `.env` file: `cp .env.example .env` in `task-manager-frontend` directory
- Check that backend is running on https://localhost:7001
- If backend runs on different port, update `VITE_API_BASE_URL` in `.env` file

### "AI service authentication failed"
- Double-check your OpenAI API key is correct
- Ensure you have credits in your OpenAI account
- Verify the key was set correctly: `dotnet user-secrets list` (from TaskManager.API directory)

### "Port already in use"
- Kill any existing processes on ports 7001 or 5173
- Or change ports in `launchSettings.json` (backend) or update `.env` file (frontend)

### Database issues
- Delete `TaskManager.API/taskmanager.db` and run `dotnet ef database update` again

## What's Included

- ✅ Real-time task management
- ✅ AI-powered task summarization
- ✅ Clean Architecture (Domain, Application, Infrastructure layers)
- ✅ SignalR for real-time updates
- ✅ React frontend with TypeScript
- ✅ **Interactive API Documentation (Scalar UI)**
- ✅ Health check endpoints
- ✅ Comprehensive test suite
- ✅ SQLite database (no setup required)

## Next Steps

- Explore the Swagger UI at https://localhost:7001/swagger
- Check out the real-time features by opening multiple browser tabs
- Review the code architecture in the various project folders
- Run tests with `dotnet test`

Enjoy exploring the TaskManager demo! 🚀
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
npm install
npm run dev
```

The frontend will run on http://localhost:5173

## Verify Setup

1. **Frontend**: Open http://localhost:5173
2. **API**: Open https://localhost:7001/swagger
3. **Test AI**: Create some tasks, then click "Generate Summary" to test AI integration

## Troubleshooting

### "AI service authentication failed"
- Double-check your OpenAI API key is correct
- Ensure you have credits in your OpenAI account
- Verify the key was set correctly: `dotnet user-secrets list` (from TaskManager.API directory)

### "Port already in use"
- Kill any existing processes on ports 7001 or 5173
- Or change ports in `launchSettings.json` (backend) or `vite.config.ts` (frontend)

### Database issues
- Delete `TaskManager.API/taskmanager.db` and run `dotnet ef database update` again

## What's Included

- ✅ Real-time task management
- ✅ AI-powered task summarization
- ✅ Clean Architecture (Domain, Application, Infrastructure layers)
- ✅ SignalR for real-time updates
- ✅ React frontend with TypeScript
- ✅ Comprehensive test suite
- ✅ SQLite database (no setup required)

## Next Steps

- Explore the Swagger UI at https://localhost:7001/swagger
- Check out the real-time features by opening multiple browser tabs
- Review the code architecture in the various project folders
- Run tests with `dotnet test`

Enjoy exploring the TaskManager demo! 🚀
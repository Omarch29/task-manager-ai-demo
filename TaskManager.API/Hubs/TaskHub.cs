using Microsoft.AspNetCore.SignalR;

namespace TaskManager.API.Hubs;

public class TaskHub : Hub
{
    public async Task JoinTaskGroup()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "TaskUpdates");
    }

    public async Task JoinCompletedTasksGroup()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "CompletedTasks");
    }

    public override async Task OnConnectedAsync()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "TaskUpdates");
        await Groups.AddToGroupAsync(Context.ConnectionId, "CompletedTasks");
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, "TaskUpdates");
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, "CompletedTasks");
        await base.OnDisconnectedAsync(exception);
    }
}
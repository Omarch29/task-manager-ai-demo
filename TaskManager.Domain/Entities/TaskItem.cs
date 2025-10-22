namespace TaskManager.Domain.Entities;

public class TaskItem
{
    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    // Private constructor to enforce factory method usage
    private TaskItem() { }

    public static TaskItem Create(string title, string description)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));
        
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be empty", nameof(description));

        return new TaskItem
        {
            Title = title.Trim(),
            Description = description.Trim(),
            CreatedAt = DateTime.UtcNow
        };
    }

    // Method to validate the entity state
    public bool IsValid()
    {
        return !string.IsNullOrWhiteSpace(Title) && 
               !string.IsNullOrWhiteSpace(Description);
    }
}
using TaskApi.Models;

namespace TaskApi.Services;

public class TaskService
{
    private readonly List<TaskItem> _tasks = new()
    {
        new TaskItem
        {
            Title = "Prepare API scaffold",
            Description = "Initial project setup",
            Status = "Done",
            DueDate = DateTime.UtcNow.Date.AddDays(1)
        },
        new TaskItem
        {
            Title = "Implement task endpoint",
            Description = "Create and list tasks",
            Status = "InProgress",
            DueDate = DateTime.UtcNow.Date.AddDays(3)
        }
    };

    public IReadOnlyCollection<TaskItem> GetAll()
    {
        return _tasks.AsReadOnly();
    }

    public TaskItem Add(TaskItem task)
    {
        _tasks.Add(task);
        return task;
    }
}
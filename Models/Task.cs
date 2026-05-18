namespace TaskManagerApp.Models
{
    public enum TaskStatus
    {
        Pending,
        InProgress,
        Done
    }

    public enum Priority
    {
        Low,
        Medium,
        High
    }

    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public TaskStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public Priority Priority { get; set; }

        public TaskItem(int id, string title, string description, Priority priority)
        {
            Id = id;
            Title = title;
            Description = description;
            Status = TaskStatus.Pending;
            CreatedAt = DateTime.Now;
            Priority = priority;
        }
    }
}

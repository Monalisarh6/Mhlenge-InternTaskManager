namespace InternTaskManager.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Tittle { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public TaskItemStatus Status { get; set; } = TaskItemStatus.NotStarted;
        
    }
}

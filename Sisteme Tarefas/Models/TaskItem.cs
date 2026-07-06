namespace Sisteme_Tarefas.Models

{
    public class TaskItem
    {

        public int Id { get; set; }
        public required string Title { get; set; }

        public required string Description { get; set; }

        public DateTime DatePost { get; set; } = DateTime.UtcNow;

        public DateTime DateEnd { get; set; }

        public TaskStatus Status { get; set; } = TaskStatus.Pending;

        public int BoxId { get; set; }

        public Box Box { get; set; } = null!;

        public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    }
}

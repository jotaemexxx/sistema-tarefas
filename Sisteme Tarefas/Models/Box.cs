using System.ComponentModel.DataAnnotations;

namespace Sisteme_Tarefas.Models
{
    public class Box
    {

        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public required string Name { get; set; }

        [MaxLength(300)]
        public string? Description { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public ICollection<TaskItem> TaskItems { get; set; } = [];

    }
}

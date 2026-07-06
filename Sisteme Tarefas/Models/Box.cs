namespace Sisteme_Tarefas.Models
{
    public class Box
    {

        public int Id { get; set; }
        public required string Name { get; set; }
        public string Description { get; set; }
        public User UserId { get; set; }

        
    }
}

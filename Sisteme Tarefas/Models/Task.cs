namespace Sisteme_Tarefas.Models

{
    public class Task
    {

        public int Id { get; set; }
        public string Title { get; set; }

        public required string Description { get; set; }

        public DateTime DatePost { get; set; }

        public DateTime DateEnd { get; set; }


    }
}

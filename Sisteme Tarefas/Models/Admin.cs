using System.ComponentModel.DataAnnotations;

namespace Sisteme_Tarefas.Models
{
    public class Admin
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        public required EmailAddressAttribute Email { get; set; }

        public required string Password { get; set; f}

    }
}

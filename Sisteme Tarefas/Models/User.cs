using System.ComponentModel.DataAnnotations;

namespace Sisteme_Tarefas.Models
{
    public class User
    {

        public int Id { get; set; }

        public required string Name { get; set; }

        public required EmailAddressAttribute Email { get; set; }

        public required string Password { get; set; }


    }
}

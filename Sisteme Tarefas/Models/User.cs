using System.ComponentModel.DataAnnotations;

namespace Sisteme_Tarefas.Models
{
    public class User
    {

        public int Id { get; set; }

        public required string Name { get; set; }

        [EmailAddress]
        public required string Email { get; set; }

        public required string Password { get; set; }

        public ICollection<Box> Boxes { get; set; } = [];

        public UserRole Role { get; set; } = UserRole.user;

    }
}

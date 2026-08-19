using System.ComponentModel.DataAnnotations;

namespace VideoGameStoreAPI.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }

        public string Address { get; set; }

        public DateTime DateJoined { get; set; } = DateTime.Now;

        public Cart UserCart { get; set; } = new Cart();
    }
}

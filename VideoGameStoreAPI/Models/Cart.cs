using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VideoGameStoreAPI.Models
{
    public class Cart
    {
        [Key]
        public int CartId { get; set; }

        [ForeignKey("UserId")]
        public int UserId { get; set; }

        public User CartOwner { get; set; }

        public int TotalPrice { get; set; }

        public Collection<Item> Items { get; set; } = new Collection<Item>();
    }
}

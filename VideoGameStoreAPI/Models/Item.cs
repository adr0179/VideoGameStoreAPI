using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VideoGameStoreAPI.Models
{
    public class Item
    {
        [Key]
        public int ItemId { get; set; }
        public Collection<Cart> Carts { get; set; } = new Collection<Cart>();
        public string Name { get; set; }
        public decimal Price { get; set; }

        public string Type { get; set; } = string.Empty;

        public string Description { get; set; }
    }
}

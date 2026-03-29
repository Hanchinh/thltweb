using System.ComponentModel.DataAnnotations;

namespace Tien_Final_2237.Models
{
    public class CartDbItem
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
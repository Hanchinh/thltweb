using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace Tien_Final_2237.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; }

        [JsonIgnore] // 🔥 dòng quan trọng nhất
        public List<Product>? Products { get; set; }
    }
}

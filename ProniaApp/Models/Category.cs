using System.ComponentModel.DataAnnotations;

namespace ProniaApp.Models
{
    public class Category : BaseEntity
    {
        [MaxLength(20,ErrorMessage ="max 20 symbol!!!")]
        public string Name { get; set; }
        public List<Product>? Products { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace productcrudapp.Models
{
    public class Product
    {
        [Key]
        public int productId { get; set; }
        public string productCategory { get; set; }
        public string productName { get; set; }
        public int productPrice { get; set; }
    }
}

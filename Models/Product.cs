using System.ComponentModel.DataAnnotations.Schema;

namespace Super_Market.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } 
        public int Quantity { get; set; }
        public int Price { get; set; }

        public int CategoryId { get; set; }     
        [ForeignKey("CategoryId")]
        public Category Category { get; set; }   

    }
}

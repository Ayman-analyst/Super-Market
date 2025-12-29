using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations.Schema;

namespace Super_Market.Models
{
    public class OrderDetails
    {
        public int OrderDetailsId { get; set; }
        public int QuantitySold { get; set; }

        [BindNever]
        public int ItemsPrice { get; set; }

        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public Order order { get; set; }

        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product product { get; set; }

        public int? OrderDetailsParentId { get; set; }
        [ForeignKey("OrderDetailsParentId")]
        public OrderDetails orderDetails { get; set; }

        public ICollection<OrderDetails> ChildOrdersDetails { get; set; }

    }
}

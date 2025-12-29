using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Super_Market.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        public int TotalPrice { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderStatus { get; set; }
        
        public int? OrderParentId { get; set; }  
        [ForeignKey("OrderParentId")]
        public Order ParentOrder { get; set; }

        public ICollection<Order> ChildOrders { get; set; }

    }
}

using System.ComponentModel.DataAnnotations.Schema;

namespace Super_Market.Models
{
    public class Refund
    {
        public int RefundId { get; set; }
        public DateTime RefundTime { get; set; }
        public string RefundReason { get; set; }

        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public Order order { get; set; }
    }
}

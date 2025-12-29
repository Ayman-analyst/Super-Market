namespace Super_Market.Service
{
    public interface IOrderService
    {
        Task<AddItemResult> ValidateAddItem(OrderDetails orderDetails);
        Task<AddItemResult> FinishOrder(List<OrderDetails> items);
        Task<AddItemResult> RefundOrder(int orderId);
        Task<AddItemResult> RefundItem(int orderId, int productId, int Quantity);

    }
}

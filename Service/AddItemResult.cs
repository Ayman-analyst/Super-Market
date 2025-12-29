namespace Super_Market.Service
{
    public class AddItemResult
    {
        public bool Success { get; set; }
        public string ErrorField { get; set; }
        public string Message { get; set; }
        public Product Product { get; set; }
        public Order Order { get; set; }

        public static AddItemResult Fail(string message)
        {
            return new AddItemResult { Success = false, Message = message };
        }

        public static AddItemResult Successed(Order order)
        {
            return new AddItemResult { Success = true, Order = order };
        }

        public static AddItemResult Refund_Success(string message)
        {
            return new AddItemResult { Success = true, Message = message };
        }

    }
}

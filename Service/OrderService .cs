using AspNetCoreGeneratedDocument;
using System.Threading.Tasks;

namespace Super_Market.Service 
{
    public class OrderService:IOrderService
    {
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Order> _orderRepo;
        private readonly IRepository<OrderDetails> _detailsRepo;
        private readonly IRepository<Refund> _refundRepo;

        public OrderService(
            IRepository<Product> productRepository,
            IRepository<Order> orderRepo,
            IRepository<OrderDetails> detailsRepo,
            IRepository<Refund> refundRepo)
        {
            _productRepository = productRepository;
            _orderRepo = orderRepo;
            _detailsRepo = detailsRepo;
            _refundRepo = refundRepo;
        }

        public async Task<AddItemResult> ValidateAddItem(OrderDetails orderDetails)
        {
            var product = await _productRepository.GetById(orderDetails.ProductId);

            if (product == null)
                return new AddItemResult
                {
                    Success = false,
                    ErrorField = "ProductId",
                    Message = "Product not found."
                };

            if (orderDetails.QuantitySold > product.Quantity)
                return new AddItemResult
                {
                    Success = false,
                    ErrorField = "QuantitySold",
                    Message = $"You Must enter a valid Quantity"
                };

            if (orderDetails.QuantitySold < 1)
                return new AddItemResult
                {
                    Success = false,
                    ErrorField = "QuantitySold",
                    Message = "Enter a valid quantity"
                };

            return new AddItemResult
            {
                Success = true,
                Product = product
            };
        }

        public async Task<AddItemResult> FinishOrder(List<OrderDetails> items)
        {

            if (items == null || !items.Any())
                return AddItemResult.Fail("No items in order.");

            var order = new Order
            {
                OrderDate = DateTime.Now,
                TotalPrice = items.Sum(i => i.ItemsPrice * i.QuantitySold),
                OrderStatus = "Completed"
            };

            await _orderRepo.Add(order);
            await _orderRepo.Save();

            foreach (var item in items)
            {
                item.OrderId = order.OrderId;
                await _detailsRepo.Add(item);

                var product = await _productRepository.GetById(item.ProductId);
                product.Quantity -= item.QuantitySold;
            }

            _detailsRepo.Save();
            _productRepository.Save();

            return AddItemResult.Successed(order);
        }


        public async Task<AddItemResult> RefundOrder(int orderId)
        {
            var order = await _orderRepo.GetById(orderId);
            if (orderId <= 0 || order == null)
                return AddItemResult.Fail($"Order {orderId} not found.");

            if (order.OrderStatus != "Completed")
                return AddItemResult.Fail($"Order {orderId} is not completed or already refunded.");

            var orderItems = await _detailsRepo.GetWhere(od => od.OrderId == orderId);

            foreach (var item in orderItems)
            {
                var product = await _productRepository.GetById(item.ProductId);
                if (product != null)
                {
                    product.Quantity += item.QuantitySold; // return stock
                    _productRepository.Update(product);
                }
            }

            await _productRepository.Save();

            var refund = new Refund
            {
                RefundTime = DateTime.Now,
                OrderId = orderId,
                RefundReason = "Not Desired"
            };

            await _refundRepo.Add(refund);
            await _refundRepo.Save();

            order.OrderStatus = "Refunded";
            await _orderRepo.Save();

            return AddItemResult.Refund_Success($"Order {orderId} refunded successfully!");
        }

        public async Task<AddItemResult> RefundItem(int orderId, int productId, int Quantity)
        {
            var order = await _orderRepo.GetById(orderId);
            var orderDetails = (await _detailsRepo.GetAll())
                               .FirstOrDefault(d => d.OrderId == orderId && d.ProductId == productId);
            if (order == null || Quantity == null)
                return AddItemResult.Fail("not found");
            else if (order.OrderStatus == "Refunded")
                return AddItemResult.Fail($"Order {orderId} not found or already refunded.");
            else if (Quantity <= 0 || orderId <= 0 || productId <= 0)
                return AddItemResult.Fail("Ener Valid Quantity");
            else if (Quantity > orderDetails.QuantitySold )
                return AddItemResult.Fail($"Quantity {Quantity} is bigger than Sold Quantity.");


            var product = await _productRepository.GetById(productId);
            if (product != null)
            {
                product.Quantity += Quantity; // return stock
                _productRepository.Update(product);
            }
            await _productRepository.Save();

            var refund = new Refund
            {
                RefundTime = DateTime.Now,
                OrderId = orderId,
                RefundReason = "Not Desired"
            };
            await _refundRepo.Add(refund);
            await _refundRepo.Save();

            order.OrderStatus = "Item Refunded";
            _orderRepo.Save();

            var Refundedorder = new Order
            {
                OrderDate = DateTime.Now,
                TotalPrice = order.TotalPrice - (Quantity * product.Price),
                OrderStatus = "Completed",
                OrderParentId = orderId,
            };

            await _orderRepo.Add(Refundedorder);
            await _orderRepo.Save();

            var originalItems = await _detailsRepo.GetWhere(d => d.OrderId == orderId);
            var newItems = new List<OrderDetails>();
            foreach (var item in originalItems)
            {
                if (item.ProductId == productId)
                {
                    int newQty = item.QuantitySold - Quantity;
                    newItems.Add(new OrderDetails
                    {
                        OrderId = Refundedorder.OrderId,
                        ProductId = item.ProductId,
                        ItemsPrice = item.ItemsPrice,
                        QuantitySold = newQty,
                        OrderDetailsParentId = orderDetails.OrderDetailsId,
                    });

                }
                else
                {
                    newItems.Add(new OrderDetails
                    {
                        OrderId = Refundedorder.OrderId,
                        ProductId = item.ProductId,
                        ItemsPrice = item.ItemsPrice,
                        QuantitySold = item.QuantitySold,
                        OrderDetailsParentId = orderDetails.OrderDetailsId,

                    });
                }
            }
            foreach (var newItem in newItems)
            {
                await _detailsRepo.Add(newItem);
            }
            await _detailsRepo.Save();


            return AddItemResult.Refund_Success($"Order {orderId} Product {product.ProductName} refunded successfully!");
       
       }
    }
}

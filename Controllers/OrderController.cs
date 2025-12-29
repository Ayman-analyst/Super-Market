using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Super_Market.Models;
using Super_Market.Service;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Super_Market.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IRepository<Product> _productRepository;


        public OrderController(
            IOrderService orderService,
            IRepository<Product> productRepository)
        {
            _orderService = orderService;
            _productRepository = productRepository;
        }

        // ----------------------------------------------------------------------------------------------
        // Create Order
        // ----------------------------------------------------------------------------------------------
        [HttpGet]
        public async Task<ViewResult> AddItem()
        {
            var products = await _productRepository.GetAll();
            ViewBag.Products = new SelectList(products, "ProductId", "ProductName");
            return View(new OrderDetails());
        }

        [HttpPost]
        public async Task<IActionResult> AddItem(List<OrderDetails> OrderDetails, string action)
        {
            var products = await _productRepository.GetAll();
            ViewBag.Products = new SelectList(products, "ProductId", "ProductName");

            if (OrderDetails == null || !OrderDetails.Any())
            {
                ModelState.AddModelError("", "No items selected.");
                return View();
            }

            // Retrieve session cart
            var items = HttpContext.Session.GetObjectFromJson<List<OrderDetails>>("OrderItems")
                        ?? new List<OrderDetails>();

            // Loop through each submitted item
            foreach (var od in OrderDetails)
            {
                // Example: validate and set price
                var product = await _productRepository.GetById(od.ProductId);
                od.ItemsPrice = product!.Price;

                // Add to session
                items.Add(od);
            }

            HttpContext.Session.SetObjectAsJson("OrderItems", items);

            // Redirect logic
            return action == "AddMore" ? RedirectToAction("AddItem") : RedirectToAction("FinishOrder");
        }


        public async Task<ActionResult> FinishOrder()
        {
            var items = HttpContext.Session.GetObjectFromJson<List<OrderDetails>>("OrderItems");

            if (items == null || !items.Any())
            {
                TempData["Error"] = "No items in order.";
                return RedirectToAction("AddItem");
            }

            var result = await _orderService.FinishOrder(items);

            if (!result.Success)
            {
                TempData["Error"] = result.Message;
                return RedirectToAction("AddItem");
            }

            HttpContext.Session.Remove("OrderItems");
            return View(result.Order);
        }

        // GET: GetProductPrice (AJAX)
        [HttpGet]
        public async Task<JsonResult> GetProductPrice(int id)
        {
            var product = await _productRepository.GetById(id);
            // if Product does NOT exist then product = 0 
            // if Product exists the product.price = price
            return Json(new { price = product?.Price ?? 0 });
        }

        // ----------------------------------------------------------------------------------------------
        // Order Refund
        // ----------------------------------------------------------------------------------------------

        [HttpGet]
        public IActionResult Refund()
        {
            return View();
        }

        [HttpGet]
        public IActionResult RefundOrder()
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RefundOrder(int orderId)
        {
            var result =await _orderService.RefundOrder(orderId);

            TempData["Message"] = result.Message;

            return RedirectToAction("RefundOrder");
        }

        // ----------------------------------------------------------------------------------------------
        // item Refund
        // ----------------------------------------------------------------------------------------------

        [HttpGet]
        public IActionResult RefundItem()
        {

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> RefundItem(int orderId,int productId ,int Quantity)
        {
            var result =await _orderService.RefundItem(orderId, productId, Quantity);

            TempData["Message"] = result.Message;

            return RedirectToAction("RefundItem");
        }

    }
}
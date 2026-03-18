using Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace _22_Feb_2026.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly IOrderService _orderService;

        public OrderController(ApplicationDbContext context , IOrderService orderService)
        {
            _context = context;
            _orderService = orderService;
        }

        public IActionResult Index()
        {
            return View();
        }

        // User can place an order for a product

        [Authorize]
        public IActionResult PlaceOrder(int ProductId)
        {
            try
            {
                var product = _context.Products.Find(ProductId);
                if (product == null)
                {
                    return NotFound();
                }

                int UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

                var order = new Order
                {

                    UserId = UserId,
                    OrderDate = DateTime.Now,
                    TotalAmount = product.Price,
                    Status = "Pending"

                };
                _context.Orders.Add(order);
                _context.SaveChanges();

                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = product.Id,
                    Quantity = 1,
                    Price = product.Price
                };

                _context.OrderItems.Add(orderItem);
                _context.SaveChanges();
            }catch(Exception ex)
            {
                // Log the exception (ex) here as needed
                return BadRequest("An error occurred while placing the order. Please try again.");
            }

            return RedirectToAction("MyOrders");
        }

        // User can view their orders

        public IActionResult MyOrders()
        {
            int UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var orders = _context.Orders.Where(o => o.UserId == UserId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }


        // user can cancel their order if it is still pending

        [HttpPost]
        [Authorize]

        public IActionResult CancelOrder(int id)
        {
            int userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var order = _context.Orders.FirstOrDefault(o => o.Id == id && o.UserId == userid);

            if(order != null && order.Status == "Pending")
            {
                if(order.Status == "Shipped" || order.Status == "Delivered")
                {
                    return BadRequest("Cannot cancel the order as it has already been shipped or delivered.");
                }

                order.Status = "Cancelled";
                _context.SaveChanges();

                TempData["Message"] = "Order cancelled successfully.";

                return RedirectToAction("MyOrders");
            }


            if(order == null)
            {
                return NotFound();
            }

            return BadRequest("Unable to cancel the order. Please try again.");
        }


        public IActionResult Details(int id)
        {
            var order = _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // Admin can view all orders

        [Authorize(Roles = "Admin , Manager")]
        public IActionResult ManageOrder(string search , int pageNumber = 1 , int pageSize = 10)
        {
            var orders = _orderService.ManageOrder(search, pageNumber, pageSize, out int totalPages);
           


            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;
            ViewBag.Search = search;
            return View(orders);
        }

        // Update Order Status

        [HttpPost]
        [Authorize(Roles = "Admin , Manager")]
        public IActionResult UpdateStatus(int id, string status)
        {
            var order = _context.Orders.Find(id);

            if (order != null)
            {
                if (status == "Pending" || status == "Shipped" || status == "Delivered" || status == "Cancelled")
                {
                    order.Status = status;
                    _context.SaveChanges();
                }
            }
            return RedirectToAction("ManageOrder");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]

        public IActionResult Delete(int id)
        {
            var order = _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefault(o => o.Id == id);

            if(order != null)
            {
                _context.OrderItems.RemoveRange(order.OrderItems);
                _context.Orders.Remove(order);
                _context.SaveChanges();
            }

            return RedirectToAction("ManageOrder"); 
        }
    }
}

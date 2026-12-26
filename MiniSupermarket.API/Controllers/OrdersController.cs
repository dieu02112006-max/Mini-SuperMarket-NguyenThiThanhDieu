using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    public record CheckoutItem(int ProductId, int Quantity);
    public record CheckoutRequest(string CashierUsername, string? CustomerPhone, List<CheckoutItem> Items);

    [Authorize(Roles = "Admin,Cashier")]
    [Route("api/orders")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;
        public OrdersController(SupermarketDbContext context) => _context = context;

        // Danh sách đơn hàng, mới nhất trước
        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _context.Orders.AsNoTracking()
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderDate,
                    Cashier = o.User!.FullName,
                    Customer = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                    o.TotalAmount
                })
                .ToListAsync());

        // Chi tiết của một đơn hàng
        [HttpGet("{id:int}/details")]
        public async Task<IActionResult> GetDetails(int id)
            => Ok(await _context.OrderDetails.AsNoTracking()
                .Where(d => d.OrderId == id)
                .Select(d => new
                {
                    d.ProductId,
                    ProductName = d.Product!.ProductName,
                    d.Quantity,
                    d.UnitPrice,
                    TotalPrice = d.Quantity * d.UnitPrice
                })
                .ToListAsync());

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout(CheckoutRequest req)
        {
            var cashier = await _context.Users.FirstOrDefaultAsync(u => u.Username == req.CashierUsername);
            if (cashier == null || req.Items.Count == 0) return BadRequest(new { message = "Dữ liệu không hợp lệ!" });

            var order = new Order { UserId = cashier.UserId, OrderDate = DateTime.Now };
            foreach (var item in req.Items)
            {
                var p = await _context.Products.FindAsync(item.ProductId);
                if (p == null || item.Quantity <= 0 || p.StockQuantity < item.Quantity)
                    return BadRequest(new { message = "Sản phẩm không tồn tại hoặc không đủ hàng!" });

                p.StockQuantity -= item.Quantity;
                order.OrderDetails.Add(new OrderDetail { ProductId = p.ProductId, Quantity = item.Quantity, UnitPrice = p.Price });
                order.TotalAmount += p.Price * item.Quantity;
            }

            if (!string.IsNullOrWhiteSpace(req.CustomerPhone))
            {
                var customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == req.CustomerPhone);
                if (customer != null)
                {
                    order.CustomerId = customer.CustomerId;
                    customer.RewardPoints += (int)(order.TotalAmount / 10000); // 10.000đ = 1 điểm
                }
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync(); // lưu tất cả trong một giao dịch
            return Ok(new { order.OrderId, order.TotalAmount });
        }
    }
}
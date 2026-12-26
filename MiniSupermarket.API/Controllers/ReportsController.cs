using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/reports")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;
        public ReportsController(SupermarketDbContext context) => _context = context;

        [HttpGet("daily")]
        public async Task<IActionResult> Daily([FromQuery] DateTime date)
        {
            var from = date.Date;
            var to = from.AddDays(1);
            var orders = _context.Orders.Where(o => o.OrderDate >= from && o.OrderDate < to);

            var best = await _context.OrderDetails
                .Where(d => d.Order!.OrderDate >= from && d.Order.OrderDate < to)
                .GroupBy(d => d.Product!.ProductName)
                .Select(g => new { Name = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.Quantity)
                .FirstOrDefaultAsync();

            return Ok(new
            {
                TotalOrders = await orders.CountAsync(),
                TotalRevenue = await orders.SumAsync(o => o.TotalAmount),
                BestSeller = best == null ? "Chưa có" : $"{best.Name} ({best.Quantity})"
            });
        }
    }
}
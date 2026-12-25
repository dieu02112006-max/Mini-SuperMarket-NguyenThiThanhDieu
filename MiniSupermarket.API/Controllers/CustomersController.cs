using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Authorize] // giữ bảo mật JWT của Buổi 2
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public CustomersController(SupermarketDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _context.Customers.AsNoTracking().ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var c = await _context.Customers.FindAsync(id);
            if (c == null) return NotFound(new { message = "Không tìm thấy khách hàng!" });
            return Ok(c);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });

            var result = await _context.Customers.AsNoTracking()
                .Where(c => c.CustomerName.Contains(keyword) || c.PhoneNumber.Contains(keyword))
                .ToListAsync();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer customer)
        {
            customer.CustomerId = 0; // để SQL Server tự tăng
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, customer);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer input)
        {
            var c = await _context.Customers.FindAsync(id);
            if (c == null) return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });

            c.CustomerName = input.CustomerName;
            c.PhoneNumber = input.PhoneNumber;
            c.Address = input.Address;
            c.RewardPoints = input.RewardPoints;
            c.MembershipRank = input.MembershipRank;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var c = await _context.Customers.FindAsync(id);
            if (c == null) return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });

            _context.Customers.Remove(c);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
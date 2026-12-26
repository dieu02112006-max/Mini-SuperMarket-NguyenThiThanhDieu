using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Authorize]
    [Route("api/products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;
        public ProductsController(SupermarketDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _context.Products.AsNoTracking().ToListAsync());

        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var p = await _context.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Barcode == barcode);
            return p == null ? NotFound() : Ok(p);
        }

        [Authorize(Roles = "Admin,Warehouse")]
        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            product.ProductId = 0;
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }

        [Authorize(Roles = "Admin,Warehouse")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Product input)
        {
            var p = await _context.Products.FindAsync(id);
            if (p == null) return NotFound();
            p.Barcode = input.Barcode;
            p.ProductName = input.ProductName;
            p.Price = input.Price;
            p.StockQuantity = input.StockQuantity;
            p.CategoryId = input.CategoryId;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [Authorize(Roles = "Admin,Warehouse")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _context.Products.FindAsync(id);
            if (p == null) return NotFound();
            if (await _context.OrderDetails.AnyAsync(d => d.ProductId == id))
                return BadRequest(new { message = "Sản phẩm đã có trong hóa đơn, không thể xóa!" });
            _context.Products.Remove(p);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
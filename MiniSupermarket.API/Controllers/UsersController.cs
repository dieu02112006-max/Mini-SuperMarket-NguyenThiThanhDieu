using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    public record NewUserRequest(string Username, string Password, string FullName, string Role);

    [Authorize(Roles = "Admin")]
    [Route("api/users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;
        public UsersController(SupermarketDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _context.Users.Select(u => new
            {
                Id = u.UserId,
                u.Username,
                u.FullName,
                u.Role,
                IsActive = true
            }).ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Create(NewUserRequest req)
        {
            if (await _context.Users.AnyAsync(u => u.Username == req.Username))
                return Conflict(new { message = "Tên đăng nhập đã tồn tại!" });

            // Bảng Users đã seed mã 1-15 nên mã mới do SQL Server tự tăng
            _context.Users.Add(new User
            {
                Username = req.Username,
                PasswordHash = SeedData.Hash(req.Password),
                FullName = req.FullName,
                Role = req.Role
            });
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
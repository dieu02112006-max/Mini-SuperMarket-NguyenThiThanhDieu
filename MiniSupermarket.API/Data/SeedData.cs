using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    public static class SeedData
    {
        public static string Hash(string text)
            => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

        public static void SeedSales(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();

            modelBuilder.Entity<Order>().HasOne(o => o.User).WithMany()
                .HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Order>().HasOne(o => o.Customer).WithMany()
                .HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<OrderDetail>().HasOne(d => d.Product).WithMany()
                .HasForeignKey(d => d.ProductId).OnDelete(DeleteBehavior.Restrict);

            string password = Hash("123456");

            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin01", PasswordHash = password, FullName = "Nguyễn Quản Trị", Role = "Admin", PermissionScope = "Toàn quyền toàn hệ thống" },
                new User { UserId = 2, Username = "admin02", PasswordHash = password, FullName = "Trần Giám Đốc", Role = "Admin", PermissionScope = "Toàn quyền toàn hệ thống" },
                new User { UserId = 3, Username = "cashier01", PasswordHash = password, FullName = "Lê Thu Ngân", Role = "Cashier", PermissionScope = "Màn hình POS, hóa đơn, khách hàng" },
                new User { UserId = 4, Username = "cashier02", PasswordHash = password, FullName = "Phạm Bán Hàng", Role = "Cashier", PermissionScope = "Màn hình POS, hóa đơn, khách hàng" },
                new User { UserId = 5, Username = "cashier03", PasswordHash = password, FullName = "Hoàng Thu Ngân", Role = "Cashier", PermissionScope = "Màn hình POS, hóa đơn, khách hàng" },
                new User { UserId = 6, Username = "cashier04", PasswordHash = password, FullName = "Vũ Thị Quầy", Role = "Cashier", PermissionScope = "Màn hình POS, hóa đơn, khách hàng" },
                new User { UserId = 7, Username = "cashier05", PasswordHash = password, FullName = "Đỗ Bán Lẻ", Role = "Cashier", PermissionScope = "Màn hình POS, hóa đơn, khách hàng" },
                new User { UserId = 8, Username = "ware01", PasswordHash = password, FullName = "Ngô Quản Kho", Role = "Warehouse", PermissionScope = "Sản phẩm, Nhóm hàng, kho" },
                new User { UserId = 9, Username = "ware02", PasswordHash = password, FullName = "Bùi Kiểm Kê", Role = "Warehouse", PermissionScope = "Sản phẩm, Nhóm hàng, kho" },
                new User { UserId = 10, Username = "ware03", PasswordHash = password, FullName = "Dương Thủ Kho", Role = "Warehouse", PermissionScope = "Sản phẩm, Nhóm hàng, kho" },
                new User { UserId = 11, Username = "ware04", PasswordHash = password, FullName = "Lý Nhập Hàng", Role = "Warehouse", PermissionScope = "Sản phẩm, Nhóm hàng, kho" },
                new User { UserId = 12, Username = "admin_backup", PasswordHash = password, FullName = "Đặng Hỗ Trợ", Role = "Admin", PermissionScope = "Toàn quyền toàn hệ thống" },
                new User { UserId = 13, Username = "cashier06", PasswordHash = password, FullName = "Hồ Ca Chiều", Role = "Cashier", PermissionScope = "Màn hình POS, hóa đơn, khách hàng" },
                new User { UserId = 14, Username = "ware05", PasswordHash = password, FullName = "Trương Vận Chuyển", Role = "Warehouse", PermissionScope = "Sản phẩm, Nhóm hàng, kho" },
                new User { UserId = 15, Username = "supervisor", PasswordHash = password, FullName = "Mai Giám Sát", Role = "Admin", PermissionScope = "Toàn quyền toàn hệ thống" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8930000000001", ProductName = "Snack khoai tây", Price = 12000, StockQuantity = 100, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8930000000002", ProductName = "Bánh quy bơ", Price = 45000, StockQuantity = 100, CategoryId = 1 },
                new Product { ProductId = 3, Barcode = "8930000000003", ProductName = "Kẹo dẻo trái cây", Price = 18000, StockQuantity = 100, CategoryId = 1 },
                new Product { ProductId = 4, Barcode = "8930000000004", ProductName = "Nước ngọt Cola lon", Price = 10000, StockQuantity = 100, CategoryId = 2 },
                new Product { ProductId = 5, Barcode = "8930000000005", ProductName = "Nước khoáng 500ml", Price = 6000, StockQuantity = 100, CategoryId = 2 },
                new Product { ProductId = 6, Barcode = "8930000000006", ProductName = "Trà xanh đóng chai", Price = 11000, StockQuantity = 100, CategoryId = 2 },
                new Product { ProductId = 7, Barcode = "8930000000007", ProductName = "Sữa tươi 1L", Price = 34000, StockQuantity = 100, CategoryId = 3 },
                new Product { ProductId = 8, Barcode = "8930000000008", ProductName = "Sữa chua lốc 4", Price = 26000, StockQuantity = 100, CategoryId = 3 },
                new Product { ProductId = 9, Barcode = "8930000000009", ProductName = "Phô mai miếng", Price = 39000, StockQuantity = 100, CategoryId = 3 },
                new Product { ProductId = 10, Barcode = "8930000000010", ProductName = "Mì gói tôm chua cay", Price = 5000, StockQuantity = 100, CategoryId = 4 },
                new Product { ProductId = 11, Barcode = "8930000000011", ProductName = "Phở bò ăn liền", Price = 9000, StockQuantity = 100, CategoryId = 4 },
                new Product { ProductId = 12, Barcode = "8930000000012", ProductName = "Cháo gói thịt bằm", Price = 7000, StockQuantity = 100, CategoryId = 4 },
                new Product { ProductId = 13, Barcode = "8930000000013", ProductName = "Nước mắm 500ml", Price = 32000, StockQuantity = 100, CategoryId = 5 },
                new Product { ProductId = 14, Barcode = "8930000000014", ProductName = "Hạt nêm 400g", Price = 36000, StockQuantity = 100, CategoryId = 5 },
                new Product { ProductId = 15, Barcode = "8930000000015", ProductName = "Dầu ăn 1L", Price = 52000, StockQuantity = 100, CategoryId = 5 }
            );

            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderDate = new DateTime(2026, 12, 1, 9, 0, 0), UserId = 3, CustomerId = 1, TotalAmount = 24000 },
                new Order { OrderId = 2, OrderDate = new DateTime(2026, 12, 2, 9, 0, 0), UserId = 4, CustomerId = 2, TotalAmount = 135000 },
                new Order { OrderId = 3, OrderDate = new DateTime(2026, 12, 3, 9, 0, 0), UserId = 5, CustomerId = 3, TotalAmount = 72000 },
                new Order { OrderId = 4, OrderDate = new DateTime(2026, 12, 4, 9, 0, 0), UserId = 6, CustomerId = null, TotalAmount = 10000 },
                new Order { OrderId = 5, OrderDate = new DateTime(2026, 12, 5, 9, 0, 0), UserId = 7, CustomerId = 2, TotalAmount = 12000 },
                new Order { OrderId = 6, OrderDate = new DateTime(2026, 12, 6, 9, 0, 0), UserId = 13, CustomerId = 3, TotalAmount = 33000 },
                new Order { OrderId = 7, OrderDate = new DateTime(2026, 12, 7, 9, 0, 0), UserId = 3, CustomerId = 1, TotalAmount = 136000 },
                new Order { OrderId = 8, OrderDate = new DateTime(2026, 12, 8, 9, 0, 0), UserId = 4, CustomerId = null, TotalAmount = 26000 },
                new Order { OrderId = 9, OrderDate = new DateTime(2026, 12, 9, 9, 0, 0), UserId = 5, CustomerId = 3, TotalAmount = 78000 },
                new Order { OrderId = 10, OrderDate = new DateTime(2026, 12, 10, 9, 0, 0), UserId = 6, CustomerId = 1, TotalAmount = 15000 },
                new Order { OrderId = 11, OrderDate = new DateTime(2026, 12, 11, 9, 0, 0), UserId = 7, CustomerId = 2, TotalAmount = 36000 },
                new Order { OrderId = 12, OrderDate = new DateTime(2026, 12, 12, 9, 0, 0), UserId = 13, CustomerId = null, TotalAmount = 7000 },
                new Order { OrderId = 13, OrderDate = new DateTime(2026, 12, 13, 9, 0, 0), UserId = 3, CustomerId = 1, TotalAmount = 64000 },
                new Order { OrderId = 14, OrderDate = new DateTime(2026, 12, 14, 9, 0, 0), UserId = 4, CustomerId = 2, TotalAmount = 108000 },
                new Order { OrderId = 15, OrderDate = new DateTime(2026, 12, 15, 9, 0, 0), UserId = 5, CustomerId = 3, TotalAmount = 208000 }
            );

            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 12000 },
                new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 2, Quantity = 3, UnitPrice = 45000 },
                new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 3, Quantity = 4, UnitPrice = 18000 },
                new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 4, Quantity = 1, UnitPrice = 10000 },
                new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 5, Quantity = 2, UnitPrice = 6000 },
                new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 6, Quantity = 3, UnitPrice = 11000 },
                new OrderDetail { OrderDetailId = 7, OrderId = 7, ProductId = 7, Quantity = 4, UnitPrice = 34000 },
                new OrderDetail { OrderDetailId = 8, OrderId = 8, ProductId = 8, Quantity = 1, UnitPrice = 26000 },
                new OrderDetail { OrderDetailId = 9, OrderId = 9, ProductId = 9, Quantity = 2, UnitPrice = 39000 },
                new OrderDetail { OrderDetailId = 10, OrderId = 10, ProductId = 10, Quantity = 3, UnitPrice = 5000 },
                new OrderDetail { OrderDetailId = 11, OrderId = 11, ProductId = 11, Quantity = 4, UnitPrice = 9000 },
                new OrderDetail { OrderDetailId = 12, OrderId = 12, ProductId = 12, Quantity = 1, UnitPrice = 7000 },
                new OrderDetail { OrderDetailId = 13, OrderId = 13, ProductId = 13, Quantity = 2, UnitPrice = 32000 },
                new OrderDetail { OrderDetailId = 14, OrderId = 14, ProductId = 14, Quantity = 3, UnitPrice = 36000 },
                new OrderDetail { OrderDetailId = 15, OrderId = 15, ProductId = 15, Quantity = 4, UnitPrice = 52000 }
            );
        }
    }
}
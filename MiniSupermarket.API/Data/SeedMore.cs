using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    public static class SeedMore
    {
        // Thêm 10 nhóm hàng (6-15) và 12 khách hàng (4-15), đủ 15 dòng mỗi bảng
        public static void SeedExtra(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 6, CategoryName = "Đồ gia dụng", Description = "Chén, ly, hộp đựng, dụng cụ bếp" },
                new Category { CategoryId = 7, CategoryName = "Hóa mỹ phẩm", Description = "Dầu gội, sữa tắm, kem đánh răng" },
                new Category { CategoryId = 8, CategoryName = "Thực phẩm đông lạnh", Description = "Xúc xích, chả giò, há cảo" },
                new Category { CategoryId = 9, CategoryName = "Rau củ & Trái cây", Description = "Rau xanh, củ quả, trái cây tươi" },
                new Category { CategoryId = 10, CategoryName = "Văn phòng phẩm", Description = "Tập vở, bút, băng keo" },
                new Category { CategoryId = 11, CategoryName = "Đồ dùng vệ sinh", Description = "Khăn giấy, nước lau sàn, nước rửa chén" },
                new Category { CategoryId = 12, CategoryName = "Đồ cho mẹ và bé", Description = "Tã, sữa bột, khăn ướt" },
                new Category { CategoryId = 13, CategoryName = "Đồ uống có cồn", Description = "Bia, rượu vang" },
                new Category { CategoryId = 14, CategoryName = "Gạo & Ngũ cốc", Description = "Gạo, yến mạch, đậu các loại" },
                new Category { CategoryId = 15, CategoryName = "Đồ hộp", Description = "Cá hộp, pate, thịt hộp" }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 4, CustomerName = "Phạm Minh Duy", PhoneNumber = "0902233445", Address = "Quận 1, TP.HCM", MembershipRank = "Chuẩn", RewardPoints = 20 },
                new Customer { CustomerId = 5, CustomerName = "Hoàng Thị Lan", PhoneNumber = "0913344556", Address = "Quận 3, TP.HCM", MembershipRank = "Bạc", RewardPoints = 70 },
                new Customer { CustomerId = 6, CustomerName = "Võ Quốc Huy", PhoneNumber = "0934455667", Address = "Quận 5, TP.HCM", MembershipRank = "Vàng", RewardPoints = 210 },
                new Customer { CustomerId = 7, CustomerName = "Đặng Thu Hà", PhoneNumber = "0945566778", Address = "Quận 7, TP.HCM", MembershipRank = "Chuẩn", RewardPoints = 5 },
                new Customer { CustomerId = 8, CustomerName = "Bùi Anh Tuấn", PhoneNumber = "0966677889", Address = "Quận 10, TP.HCM", MembershipRank = "Bạc", RewardPoints = 90 },
                new Customer { CustomerId = 9, CustomerName = "Ngô Ngọc Mai", PhoneNumber = "0977788990", Address = "Gò Vấp, TP.HCM", MembershipRank = "Vàng", RewardPoints = 180 },
                new Customer { CustomerId = 10, CustomerName = "Đỗ Gia Bảo", PhoneNumber = "0988899001", Address = "Thủ Đức, TP.HCM", MembershipRank = "Chuẩn", RewardPoints = 0 },
                new Customer { CustomerId = 11, CustomerName = "Lý Thanh Tùng", PhoneNumber = "0903112233", Address = "Bình Thạnh, TP.HCM", MembershipRank = "Bạc", RewardPoints = 60 },
                new Customer { CustomerId = 12, CustomerName = "Mai Hồng Nhung", PhoneNumber = "0914223344", Address = "Tân Bình, TP.HCM", MembershipRank = "Vàng", RewardPoints = 250 },
                new Customer { CustomerId = 13, CustomerName = "Trương Hoài Nam", PhoneNumber = "0935334455", Address = "Phú Nhuận, TP.HCM", MembershipRank = "Chuẩn", RewardPoints = 15 },
                new Customer { CustomerId = 14, CustomerName = "Phan Khánh Vy", PhoneNumber = "0946445566", Address = "Quận 4, TP.HCM", MembershipRank = "Bạc", RewardPoints = 85 },
                new Customer { CustomerId = 15, CustomerName = "Dương Đức Long", PhoneNumber = "0967556677", Address = "Quận 8, TP.HCM", MembershipRank = "Chuẩn", RewardPoints = 30 }
            );
        }
    }
}
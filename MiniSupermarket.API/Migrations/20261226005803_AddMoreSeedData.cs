using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 6, "Đồ gia dụng", "Chén, ly, hộp đựng, dụng cụ bếp" },
                    { 7, "Hóa mỹ phẩm", "Dầu gội, sữa tắm, kem đánh răng" },
                    { 8, "Thực phẩm đông lạnh", "Xúc xích, chả giò, há cảo" },
                    { 9, "Rau củ & Trái cây", "Rau xanh, củ quả, trái cây tươi" },
                    { 10, "Văn phòng phẩm", "Tập vở, bút, băng keo" },
                    { 11, "Đồ dùng vệ sinh", "Khăn giấy, nước lau sàn, nước rửa chén" },
                    { 12, "Đồ cho mẹ và bé", "Tã, sữa bột, khăn ướt" },
                    { 13, "Đồ uống có cồn", "Bia, rượu vang" },
                    { 14, "Gạo & Ngũ cốc", "Gạo, yến mạch, đậu các loại" },
                    { 15, "Đồ hộp", "Cá hộp, pate, thịt hộp" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 4, "Quận 1, TP.HCM", "Phạm Minh Duy", "Chuẩn", "0902233445", 20 },
                    { 5, "Quận 3, TP.HCM", "Hoàng Thị Lan", "Bạc", "0913344556", 70 },
                    { 6, "Quận 5, TP.HCM", "Võ Quốc Huy", "Vàng", "0934455667", 210 },
                    { 7, "Quận 7, TP.HCM", "Đặng Thu Hà", "Chuẩn", "0945566778", 5 },
                    { 8, "Quận 10, TP.HCM", "Bùi Anh Tuấn", "Bạc", "0966677889", 90 },
                    { 9, "Gò Vấp, TP.HCM", "Ngô Ngọc Mai", "Vàng", "0977788990", 180 }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber" },
                values: new object[] { 10, "Thủ Đức, TP.HCM", "Đỗ Gia Bảo", "Chuẩn", "0988899001" });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 11, "Bình Thạnh, TP.HCM", "Lý Thanh Tùng", "Bạc", "0903112233", 60 },
                    { 12, "Tân Bình, TP.HCM", "Mai Hồng Nhung", "Vàng", "0914223344", 250 },
                    { 13, "Phú Nhuận, TP.HCM", "Trương Hoài Nam", "Chuẩn", "0935334455", 15 },
                    { 14, "Quận 4, TP.HCM", "Phan Khánh Vy", "Bạc", "0946445566", 85 },
                    { 15, "Quận 8, TP.HCM", "Dương Đức Long", "Chuẩn", "0967556677", 30 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);
        }
    }
}

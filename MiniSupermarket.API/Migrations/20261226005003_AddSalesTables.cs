using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class AddSalesTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PermissionScope = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "8930000000001", 1, 12000m, "Snack khoai tây", 100 },
                    { 2, "8930000000002", 1, 45000m, "Bánh quy bơ", 100 },
                    { 3, "8930000000003", 1, 18000m, "Kẹo dẻo trái cây", 100 },
                    { 4, "8930000000004", 2, 10000m, "Nước ngọt Cola lon", 100 },
                    { 5, "8930000000005", 2, 6000m, "Nước khoáng 500ml", 100 },
                    { 6, "8930000000006", 2, 11000m, "Trà xanh đóng chai", 100 },
                    { 7, "8930000000007", 3, 34000m, "Sữa tươi 1L", 100 },
                    { 8, "8930000000008", 3, 26000m, "Sữa chua lốc 4", 100 },
                    { 9, "8930000000009", 3, 39000m, "Phô mai miếng", 100 },
                    { 10, "8930000000010", 4, 5000m, "Mì gói tôm chua cay", 100 },
                    { 11, "8930000000011", 4, 9000m, "Phở bò ăn liền", 100 },
                    { 12, "8930000000012", 4, 7000m, "Cháo gói thịt bằm", 100 },
                    { 13, "8930000000013", 5, 32000m, "Nước mắm 500ml", 100 },
                    { 14, "8930000000014", 5, 36000m, "Hạt nêm 400g", 100 },
                    { 15, "8930000000015", 5, 52000m, "Dầu ăn 1L", 100 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "PasswordHash", "PermissionScope", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Quản Trị", "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92", "Toàn quyền toàn hệ thống", "Admin", "admin01" },
                    { 2, "Trần Giám Đốc", "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92", "Toàn quyền toàn hệ thống", "Admin", "admin02" },
                    { 3, "Lê Thu Ngân", "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92", "Màn hình POS, hóa đơn, khách hàng", "Cashier", "cashier01" },
                    { 4, "Phạm Bán Hàng", "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92", "Màn hình POS, hóa đơn, khách hàng", "Cashier", "cashier02" },
                    { 5, "Hoàng Thu Ngân", "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92", "Màn hình POS, hóa đơn, khách hàng", "Cashier", "cashier03" },
                    { 6, "Vũ Thị Quầy", "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92", "Màn hình POS, hóa đơn, khách hàng", "Cashier", "cashier04" },
                    { 7, "Đỗ Bán Lẻ", "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92", "Màn hình POS, hóa đơn, khách hàng", "Cashier", "cashier05" },
                    { 8, "Ngô Quản Kho", "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92", "Sản phẩm, Nhóm hàng, kho", "Warehouse", "ware01" },
                    { 9, "Bùi Kiểm Kê", "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92", "Sản phẩm, Nhóm hàng, kho", "Warehouse", "ware02" },
                    { 10, "Dương Thủ Kho", "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92", "Sản phẩm, Nhóm hàng, kho", "Warehouse", "ware03" },
                    { 11, "Lý Nhập Hàng", "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92", "Sản phẩm, Nhóm hàng, kho", "Warehouse", "ware04" },
                    { 12, "Đặng Hỗ Trợ", "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92", "Toàn quyền toàn hệ thống", "Admin", "admin_backup" },
                    { 13, "Hồ Ca Chiều", "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92", "Màn hình POS, hóa đơn, khách hàng", "Cashier", "cashier06" },
                    { 14, "Trương Vận Chuyển", "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92", "Sản phẩm, Nhóm hàng, kho", "Warehouse", "ware05" },
                    { 15, "Mai Giám Sát", "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92", "Toàn quyền toàn hệ thống", "Admin", "supervisor" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "OrderDate", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), 24000m, 3 },
                    { 2, 2, new DateTime(2026, 12, 2, 9, 0, 0, 0, DateTimeKind.Unspecified), 135000m, 4 },
                    { 3, 3, new DateTime(2026, 12, 3, 9, 0, 0, 0, DateTimeKind.Unspecified), 72000m, 5 },
                    { 4, null, new DateTime(2026, 12, 4, 9, 0, 0, 0, DateTimeKind.Unspecified), 10000m, 6 },
                    { 5, 2, new DateTime(2026, 12, 5, 9, 0, 0, 0, DateTimeKind.Unspecified), 12000m, 7 },
                    { 6, 3, new DateTime(2026, 12, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), 33000m, 13 },
                    { 7, 1, new DateTime(2026, 12, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), 136000m, 3 },
                    { 8, null, new DateTime(2026, 12, 8, 9, 0, 0, 0, DateTimeKind.Unspecified), 26000m, 4 },
                    { 9, 3, new DateTime(2026, 12, 9, 9, 0, 0, 0, DateTimeKind.Unspecified), 78000m, 5 },
                    { 10, 1, new DateTime(2026, 12, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 15000m, 6 },
                    { 11, 2, new DateTime(2026, 12, 11, 9, 0, 0, 0, DateTimeKind.Unspecified), 36000m, 7 },
                    { 12, null, new DateTime(2026, 12, 12, 9, 0, 0, 0, DateTimeKind.Unspecified), 7000m, 13 },
                    { 13, 1, new DateTime(2026, 12, 13, 9, 0, 0, 0, DateTimeKind.Unspecified), 64000m, 3 },
                    { 14, 2, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), 108000m, 4 },
                    { 15, 3, new DateTime(2026, 12, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), 208000m, 5 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 1, 2, 12000m },
                    { 2, 2, 2, 3, 45000m },
                    { 3, 3, 3, 4, 18000m },
                    { 4, 4, 4, 1, 10000m },
                    { 5, 5, 5, 2, 6000m },
                    { 6, 6, 6, 3, 11000m },
                    { 7, 7, 7, 4, 34000m },
                    { 8, 8, 8, 1, 26000m },
                    { 9, 9, 9, 2, 39000m },
                    { 10, 10, 10, 3, 5000m },
                    { 11, 11, 11, 4, 9000m },
                    { 12, 12, 12, 1, 7000m },
                    { 13, 13, 13, 2, 32000m },
                    { 14, 14, 14, 3, 36000m },
                    { 15, 15, 15, 4, 52000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);
        }
    }
}

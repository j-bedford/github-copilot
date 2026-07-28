using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OrderManager.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    ShippingAddress = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vendors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vendors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    OrderDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ShippingDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    OrderTotal = table.Column<decimal>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductVendor",
                columns: table => new
                {
                    ProductsId = table.Column<int>(type: "INTEGER", nullable: false),
                    VendorsId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductVendor", x => new { x.ProductsId, x.VendorsId });
                    table.ForeignKey(
                        name: "FK_ProductVendor_Products_ProductsId",
                        column: x => x.ProductsId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductVendor_Vendors_VendorsId",
                        column: x => x.VendorsId,
                        principalTable: "Vendors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Details = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    Amount = table.Column<int>(type: "INTEGER", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderLines_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderLines_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Email", "Name", "ShippingAddress" },
                values: new object[,]
                {
                    { 1, "orders@acmecorp.com", "Acme Corporation", "100 Industrial Parkway, Springfield" },
                    { 2, "purchasing@contoso.com", "Contoso Ltd.", "42 Enterprise Avenue, Redmond" },
                    { 3, "procurement@northwind.com", "Northwind Traders", "7 Harbor Drive, Seattle" },
                    { 4, "buying@adventureworks.com", "Adventure Works", "200 Cycle Lane, Bothell" },
                    { 5, "orders@fabrikam.com", "Fabrikam Inc.", "88 Innovation Blvd, San Francisco" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Description", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "High performance laptop", "Laptop", 1200.00m },
                    { 2, "Latest model smartphone", "Smartphone", 800.00m },
                    { 3, "Portable touchscreen tablet", "Tablet", 300.00m },
                    { 4, "Wearable smart device", "Smartwatch", 200.00m },
                    { 5, "Electronic book reader", "E-Reader", 150.00m },
                    { 6, "Bluetooth earphones", "Wireless Earbuds", 90.00m },
                    { 7, "Virtual reality headset", "VR Headset", 350.00m },
                    { 8, "Compact, durable camera", "Action Camera", 400.00m },
                    { 9, "Wearable activity tracker", "Fitness Tracker", 100.00m },
                    { 10, "Wireless, durable speaker", "Portable Speaker", 120.00m },
                    { 11, "Home video game console", "Gaming Console", 500.00m },
                    { 12, "Remote-controlled drone", "Drone", 600.00m }
                });

            migrationBuilder.InsertData(
                table: "Vendors",
                columns: new[] { "Id", "Address", "Email", "Name" },
                values: new object[,]
                {
                    { 1, "123 Tech Lane", "contact@techsupplies.com", "Tech Supplies Inc." },
                    { 2, "456 Gadget St.", "info@gadgetsworld.com", "Gadgets World" },
                    { 3, "789 Tech Park", "sales@globaltech.com", "Global Tech" },
                    { 4, "1011 Innovation Drive", "contact@innovatechsolutions.com", "Innovatech Solutions" },
                    { 5, "1213 Gadget Ave", "support@gadgetplanet.com", "Gadget Planet" },
                    { 6, "1415 Trendy St", "info@techtrends.com", "Tech Trends" },
                    { 7, "1617 Electronics Blvd", "help@electronix.com", "Electronix" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CustomerId", "Description", "OrderDate", "OrderTotal", "ShippingDate", "Status", "Title" },
                values: new object[,]
                {
                    { 1, 1, "Laptops for the new office wing", new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3600.00m, null, "Delivered", "Office Laptops" },
                    { 2, 1, "Smartphones for field team", new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 2400.00m, null, "Shipped", "Mobile Devices" },
                    { 3, 2, "Tablets and speakers for meeting rooms", new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 1440.00m, null, "Processing", "Conference Room Tech" },
                    { 4, 2, "Fitness trackers for wellness program", new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1000.00m, null, "Delivered", "Employee Wellness" },
                    { 5, 3, "Smartwatches for executive team", new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1000.00m, null, "Delivered", "Executive Gifts" },
                    { 6, 3, "VR headsets and cameras for demo booth", new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 2250.00m, null, "Shipped", "Trade Show Gear" },
                    { 7, 4, "Earbuds and e-readers for remote staff", new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 720.00m, null, "Created", "Remote Worker Kit" },
                    { 8, 4, "Gaming consoles for break room", new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1500.00m, null, "Processing", "Team Building" },
                    { 9, 5, "Drones for aerial photography project", new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 3600.00m, null, "Shipped", "Drone Fleet" },
                    { 10, 5, "Assorted gadgets for product reviews", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1860.00m, null, "Delivered", "Marketing Samples" },
                    { 11, 1, "Tablets for inventory management", new DateTime(2024, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 900.00m, null, "Created", "Warehouse Tablets" },
                    { 12, 2, "Action cameras for facility monitoring", new DateTime(2024, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 2000.00m, null, "Processing", "Security Cameras" },
                    { 13, 3, "Portable speakers for employee gifts", new DateTime(2024, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 1200.00m, null, "Cancelled", "Holiday Gifts" },
                    { 14, 4, "VR headsets for research lab", new DateTime(2024, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 1750.00m, null, "Delivered", "R&D Equipment" },
                    { 15, 5, "Laptops and earbuds for new hires", new DateTime(2024, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 3870.00m, null, "Shipped", "Onboarding Kits" }
                });

            migrationBuilder.InsertData(
                table: "OrderLines",
                columns: new[] { "Id", "Amount", "Details", "OrderId", "Price", "ProductId" },
                values: new object[,]
                {
                    { 1, 3, "Laptops for the new wing", 1, 1200.00m, 1 },
                    { 2, 3, "Smartphones for field reps", 2, 800.00m, 2 },
                    { 3, 3, "Tablets for meeting rooms", 3, 300.00m, 3 },
                    { 4, 3, "Speakers for conference rooms", 3, 120.00m, 10 },
                    { 5, 2, "Earbuds for video calls", 3, 90.00m, 6 },
                    { 6, 10, "Fitness trackers for employees", 4, 100.00m, 9 },
                    { 7, 5, "Smartwatches for executives", 5, 200.00m, 4 },
                    { 8, 5, "VR headsets for demo booth", 6, 350.00m, 7 },
                    { 9, 1, "Action cameras for live demos", 6, 400.00m, 8 },
                    { 10, 1, "Portable speaker for booth", 6, 120.00m, 10 },
                    { 11, 5, "Earbuds for remote workers", 7, 90.00m, 6 },
                    { 12, 1, "E-readers for commuters", 7, 150.00m, 5 },
                    { 13, 1, "Fitness tracker bonus", 7, 100.00m, 9 },
                    { 14, 3, "Gaming consoles for break room", 8, 500.00m, 11 },
                    { 15, 6, "Drones for aerial photography", 9, 600.00m, 12 },
                    { 16, 1, "Tablet for review", 10, 300.00m, 3 },
                    { 17, 1, "Smartwatch for review", 10, 200.00m, 4 },
                    { 18, 1, "VR headset for review", 10, 350.00m, 7 },
                    { 19, 1, "Fitness tracker for review", 10, 100.00m, 9 },
                    { 20, 1, "Drone for review", 10, 600.00m, 12 },
                    { 21, 1, "Earbuds for review", 10, 90.00m, 6 },
                    { 22, 1, "Portable speaker for review", 10, 120.00m, 10 },
                    { 23, 1, "E-reader for review", 10, 150.00m, 5 },
                    { 24, 3, "Tablets for warehouse", 11, 300.00m, 3 },
                    { 25, 5, "Action cameras for monitoring", 12, 400.00m, 8 },
                    { 26, 10, "Portable speakers for gifts", 13, 120.00m, 10 },
                    { 27, 5, "VR headsets for research", 14, 350.00m, 7 },
                    { 28, 3, "Laptops for new hires", 15, 1200.00m, 1 },
                    { 29, 3, "Earbuds for new hires", 15, 90.00m, 6 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderLines_OrderId",
                table: "OrderLines",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderLines_ProductId",
                table: "OrderLines",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductVendor_VendorsId",
                table: "ProductVendor",
                column: "VendorsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderLines");

            migrationBuilder.DropTable(
                name: "ProductVendor");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Vendors");

            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}

using Microsoft.EntityFrameworkCore;
using OrderManager.API.Entities;

namespace OrderManager.API.DbContexts;

public static class OrderManagerDbContextSeed
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        var baseDate = new DateTime(2025, 1, 15);

        // Customers
        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Acme Corporation", Email = "orders@acmecorp.com", ShippingAddress = "100 Industrial Parkway, Springfield" },
            new Customer { Id = 2, Name = "Contoso Ltd.", Email = "purchasing@contoso.com", ShippingAddress = "42 Enterprise Avenue, Redmond" },
            new Customer { Id = 3, Name = "Northwind Traders", Email = "procurement@northwind.com", ShippingAddress = "7 Harbor Drive, Seattle" },
            new Customer { Id = 4, Name = "Adventure Works", Email = "buying@adventureworks.com", ShippingAddress = "200 Cycle Lane, Bothell" },
            new Customer { Id = 5, Name = "Fabrikam Inc.", Email = "orders@fabrikam.com", ShippingAddress = "88 Innovation Blvd, San Francisco" }
        );

        // Products
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop", Description = "High performance laptop", Price = 1200.00m },
            new Product { Id = 2, Name = "Smartphone", Description = "Latest model smartphone", Price = 800.00m },
            new Product { Id = 3, Name = "Tablet", Description = "Portable touchscreen tablet", Price = 300.00m },
            new Product { Id = 4, Name = "Smartwatch", Description = "Wearable smart device", Price = 200.00m },
            new Product { Id = 5, Name = "E-Reader", Description = "Electronic book reader", Price = 150.00m },
            new Product { Id = 6, Name = "Wireless Earbuds", Description = "Bluetooth earphones", Price = 90.00m },
            new Product { Id = 7, Name = "VR Headset", Description = "Virtual reality headset", Price = 350.00m },
            new Product { Id = 8, Name = "Action Camera", Description = "Compact, durable camera", Price = 400.00m },
            new Product { Id = 9, Name = "Fitness Tracker", Description = "Wearable activity tracker", Price = 100.00m },
            new Product { Id = 10, Name = "Portable Speaker", Description = "Wireless, durable speaker", Price = 120.00m },
            new Product { Id = 11, Name = "Gaming Console", Description = "Home video game console", Price = 500.00m },
            new Product { Id = 12, Name = "Drone", Description = "Remote-controlled drone", Price = 600.00m }
        );

        // Vendors
        modelBuilder.Entity<Vendor>().HasData(
            new Vendor { Id = 1, Name = "Tech Supplies Inc.", Address = "123 Tech Lane", Email = "contact@techsupplies.com" },
            new Vendor { Id = 2, Name = "Gadgets World", Address = "456 Gadget St.", Email = "info@gadgetsworld.com" },
            new Vendor { Id = 3, Name = "Global Tech", Address = "789 Tech Park", Email = "sales@globaltech.com" },
            new Vendor { Id = 4, Name = "Innovatech Solutions", Address = "1011 Innovation Drive", Email = "contact@innovatechsolutions.com" },
            new Vendor { Id = 5, Name = "Gadget Planet", Address = "1213 Gadget Ave", Email = "support@gadgetplanet.com" },
            new Vendor { Id = 6, Name = "Tech Trends", Address = "1415 Trendy St", Email = "info@techtrends.com" },
            new Vendor { Id = 7, Name = "Electronix", Address = "1617 Electronics Blvd", Email = "help@electronix.com" }
        );

        // Orders (15 orders across 5 customers, various statuses)
        modelBuilder.Entity<Order>().HasData(
            new Order { Id = 1, Title = "Office Laptops", Description = "Laptops for the new office wing", OrderDate = baseDate, OrderTotal = 3600.00m, Status = OrderStatus.Delivered, CustomerId = 1 },
            new Order { Id = 2, Title = "Mobile Devices", Description = "Smartphones for field team", OrderDate = baseDate.AddDays(-1), OrderTotal = 2400.00m, Status = OrderStatus.Shipped, CustomerId = 1 },
            new Order { Id = 3, Title = "Conference Room Tech", Description = "Tablets and speakers for meeting rooms", OrderDate = baseDate.AddDays(-2), OrderTotal = 1440.00m, Status = OrderStatus.Processing, CustomerId = 2 },
            new Order { Id = 4, Title = "Employee Wellness", Description = "Fitness trackers for wellness program", OrderDate = baseDate.AddDays(-3), OrderTotal = 1000.00m, Status = OrderStatus.Delivered, CustomerId = 2 },
            new Order { Id = 5, Title = "Executive Gifts", Description = "Smartwatches for executive team", OrderDate = baseDate.AddDays(-5), OrderTotal = 1000.00m, Status = OrderStatus.Delivered, CustomerId = 3 },
            new Order { Id = 6, Title = "Trade Show Gear", Description = "VR headsets and cameras for demo booth", OrderDate = baseDate.AddDays(-7), OrderTotal = 2250.00m, Status = OrderStatus.Shipped, CustomerId = 3 },
            new Order { Id = 7, Title = "Remote Worker Kit", Description = "Earbuds and e-readers for remote staff", OrderDate = baseDate.AddDays(-8), OrderTotal = 720.00m, Status = OrderStatus.Created, CustomerId = 4 },
            new Order { Id = 8, Title = "Team Building", Description = "Gaming consoles for break room", OrderDate = baseDate.AddDays(-10), OrderTotal = 1500.00m, Status = OrderStatus.Processing, CustomerId = 4 },
            new Order { Id = 9, Title = "Drone Fleet", Description = "Drones for aerial photography project", OrderDate = baseDate.AddDays(-12), OrderTotal = 3600.00m, Status = OrderStatus.Shipped, CustomerId = 5 },
            new Order { Id = 10, Title = "Marketing Samples", Description = "Assorted gadgets for product reviews", OrderDate = baseDate.AddDays(-14), OrderTotal = 1860.00m, Status = OrderStatus.Delivered, CustomerId = 5 },
            new Order { Id = 11, Title = "Warehouse Tablets", Description = "Tablets for inventory management", OrderDate = baseDate.AddDays(-15), OrderTotal = 900.00m, Status = OrderStatus.Created, CustomerId = 1 },
            new Order { Id = 12, Title = "Security Cameras", Description = "Action cameras for facility monitoring", OrderDate = baseDate.AddDays(-18), OrderTotal = 2000.00m, Status = OrderStatus.Processing, CustomerId = 2 },
            new Order { Id = 13, Title = "Holiday Gifts", Description = "Portable speakers for employee gifts", OrderDate = baseDate.AddDays(-20), OrderTotal = 1200.00m, Status = OrderStatus.Cancelled, CustomerId = 3 },
            new Order { Id = 14, Title = "R&D Equipment", Description = "VR headsets for research lab", OrderDate = baseDate.AddDays(-22), OrderTotal = 1750.00m, Status = OrderStatus.Delivered, CustomerId = 4 },
            new Order { Id = 15, Title = "Onboarding Kits", Description = "Laptops and earbuds for new hires", OrderDate = baseDate.AddDays(-25), OrderTotal = 3870.00m, Status = OrderStatus.Shipped, CustomerId = 5 }
        );

        // OrderLines (multiple per order, reusing existing products)
        modelBuilder.Entity<OrderLine>().HasData(
            // Order 1: Office Laptops
            new OrderLine { Id = 1, Details = "Laptops for the new wing", Amount = 3, Price = 1200.00m, ProductId = 1, OrderId = 1 },
            // Order 2: Mobile Devices
            new OrderLine { Id = 2, Details = "Smartphones for field reps", Amount = 3, Price = 800.00m, ProductId = 2, OrderId = 2 },
            // Order 3: Conference Room Tech
            new OrderLine { Id = 3, Details = "Tablets for meeting rooms", Amount = 3, Price = 300.00m, ProductId = 3, OrderId = 3 },
            new OrderLine { Id = 4, Details = "Speakers for conference rooms", Amount = 3, Price = 120.00m, ProductId = 10, OrderId = 3 },
            new OrderLine { Id = 5, Details = "Earbuds for video calls", Amount = 2, Price = 90.00m, ProductId = 6, OrderId = 3 },
            // Order 4: Employee Wellness
            new OrderLine { Id = 6, Details = "Fitness trackers for employees", Amount = 10, Price = 100.00m, ProductId = 9, OrderId = 4 },
            // Order 5: Executive Gifts
            new OrderLine { Id = 7, Details = "Smartwatches for executives", Amount = 5, Price = 200.00m, ProductId = 4, OrderId = 5 },
            // Order 6: Trade Show Gear
            new OrderLine { Id = 8, Details = "VR headsets for demo booth", Amount = 5, Price = 350.00m, ProductId = 7, OrderId = 6 },
            new OrderLine { Id = 9, Details = "Action cameras for live demos", Amount = 1, Price = 400.00m, ProductId = 8, OrderId = 6 },
            new OrderLine { Id = 10, Details = "Portable speaker for booth", Amount = 1, Price = 120.00m, ProductId = 10, OrderId = 6 },
            // Order 7: Remote Worker Kit
            new OrderLine { Id = 11, Details = "Earbuds for remote workers", Amount = 5, Price = 90.00m, ProductId = 6, OrderId = 7 },
            new OrderLine { Id = 12, Details = "E-readers for commuters", Amount = 1, Price = 150.00m, ProductId = 5, OrderId = 7 },
            new OrderLine { Id = 13, Details = "Fitness tracker bonus", Amount = 1, Price = 100.00m, ProductId = 9, OrderId = 7 },
            // Order 8: Team Building
            new OrderLine { Id = 14, Details = "Gaming consoles for break room", Amount = 3, Price = 500.00m, ProductId = 11, OrderId = 8 },
            // Order 9: Drone Fleet
            new OrderLine { Id = 15, Details = "Drones for aerial photography", Amount = 6, Price = 600.00m, ProductId = 12, OrderId = 9 },
            // Order 10: Marketing Samples
            new OrderLine { Id = 16, Details = "Tablet for review", Amount = 1, Price = 300.00m, ProductId = 3, OrderId = 10 },
            new OrderLine { Id = 17, Details = "Smartwatch for review", Amount = 1, Price = 200.00m, ProductId = 4, OrderId = 10 },
            new OrderLine { Id = 18, Details = "VR headset for review", Amount = 1, Price = 350.00m, ProductId = 7, OrderId = 10 },
            new OrderLine { Id = 19, Details = "Fitness tracker for review", Amount = 1, Price = 100.00m, ProductId = 9, OrderId = 10 },
            new OrderLine { Id = 20, Details = "Drone for review", Amount = 1, Price = 600.00m, ProductId = 12, OrderId = 10 },
            new OrderLine { Id = 21, Details = "Earbuds for review", Amount = 1, Price = 90.00m, ProductId = 6, OrderId = 10 },
            new OrderLine { Id = 22, Details = "Portable speaker for review", Amount = 1, Price = 120.00m, ProductId = 10, OrderId = 10 },
            new OrderLine { Id = 23, Details = "E-reader for review", Amount = 1, Price = 150.00m, ProductId = 5, OrderId = 10 },
            // Order 11: Warehouse Tablets
            new OrderLine { Id = 24, Details = "Tablets for warehouse", Amount = 3, Price = 300.00m, ProductId = 3, OrderId = 11 },
            // Order 12: Security Cameras
            new OrderLine { Id = 25, Details = "Action cameras for monitoring", Amount = 5, Price = 400.00m, ProductId = 8, OrderId = 12 },
            // Order 13: Holiday Gifts (cancelled)
            new OrderLine { Id = 26, Details = "Portable speakers for gifts", Amount = 10, Price = 120.00m, ProductId = 10, OrderId = 13 },
            // Order 14: R&D Equipment
            new OrderLine { Id = 27, Details = "VR headsets for research", Amount = 5, Price = 350.00m, ProductId = 7, OrderId = 14 },
            // Order 15: Onboarding Kits
            new OrderLine { Id = 28, Details = "Laptops for new hires", Amount = 3, Price = 1200.00m, ProductId = 1, OrderId = 15 },
            new OrderLine { Id = 29, Details = "Earbuds for new hires", Amount = 3, Price = 90.00m, ProductId = 6, OrderId = 15 }
        );
    }
}

using System.Linq;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Entities;
using OrderManager.API.Repositories;
using Microsoft.VSDiagnostics;

namespace OrderManager.Benchmarks;
[CPUUsageDiagnoser]
[InProcess]
[MemoryDiagnoser]
public class OrderReadBenchmarks
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private DbContextOptions<OrderManagerDbContext> _options = null!;
    private int _id;
    [GlobalSetup]
    public void Setup()
    {
        _connection.Open();
        _options = new DbContextOptionsBuilder<OrderManagerDbContext>().UseSqlite(_connection).Options;
        using var db = new OrderManagerDbContext(_options);
        db.Database.EnsureCreated();
        var customer = new Customer
        {
            Name = "Test",
            Email = "test@example.org"
        };
        var product = new Product
        {
            Name = "Item",
            Price = 10
        };
        for (int i = 0; i < 1000; i++)
        {
            var order = new Order
            {
                Title = $"Order {i}",
                Customer = customer,
                OrderTotal = 50
            };
            for (int j = 0; j < 5; j++)
                order.OrderLines.Add(new OrderLine { Product = product, Amount = 1, Price = 10 });
            db.Orders.Add(order);
        }

        db.SaveChanges();
        _id = customer.Orders.First().Id;
    }

    [Benchmark]
    public async Task ListOrders()
    {
        using var db = new OrderManagerDbContext(_options);
        await new OrderRepository(db).GetOrdersAsync(false);
    }

    [Benchmark]
    public async Task ListWithLines()
    {
        using var db = new OrderManagerDbContext(_options);
        await new OrderRepository(db).GetOrdersAsync(true);
    }

    [Benchmark]
    public async Task SingleOrder()
    {
        using var db = new OrderManagerDbContext(_options);
        await new OrderRepository(db).GetOrderAsync(_id);
    }

    [GlobalCleanup]
    public void Cleanup() => _connection.Dispose();
}
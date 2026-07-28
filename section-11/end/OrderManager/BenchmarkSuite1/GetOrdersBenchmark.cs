using System;
using System.Linq;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Entities;
using OrderManager.API.Repositories;
using Microsoft.VSDiagnostics;

namespace OrderManager.API.Benchmarks;
[CPUUsageDiagnoser]
public class GetOrdersBenchmark
{
    private const int OrderCount = 2000;
    private const int OrderLinesPerOrder = 5;
    private SqliteConnection _connection = null!;
    private DbContextOptions<OrderManagerDbContext> _options = null!;
    [GlobalSetup]
    public void Setup()
    {
        // Shared in-memory SQLite connection kept open so seeded data
        // persists across the fresh DbContext created per invocation.
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        _options = new DbContextOptionsBuilder<OrderManagerDbContext>().UseSqlite(_connection).Options;
        using var context = new OrderManagerDbContext(_options);
        context.Database.EnsureCreated();
        for (var i = 0; i < OrderCount; i++)
        {
            var order = new Order
            {
                Title = $"Order {i}",
                Description = "Benchmark order",
                OrderDate = new DateTime(2025, 1, 1).AddMinutes(i),
                OrderTotal = 100m + i,
                Status = OrderStatus.Created,
                CustomerId = (i % 5) + 1,
                OrderLines = Enumerable.Range(0, OrderLinesPerOrder).Select(j => new OrderLine { Details = $"Line {j}", Amount = j + 1, Price = 10m * (j + 1), ProductId = (j % 12) + 1 }).ToList()
            };
            context.Orders.Add(order);
        }

        context.SaveChanges();
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _connection.Dispose();
    }

    [Benchmark]
    public async Task<int> GetOrders_NoInclude()
    {
        using var context = new OrderManagerDbContext(_options);
        var repository = new OrderRepository(context);
        var orders = await repository.GetOrdersAsync(includeOrderLines: false);
        return orders.Count();
    }

    [Benchmark]
    public async Task<int> GetOrders_WithInclude()
    {
        using var context = new OrderManagerDbContext(_options);
        var repository = new OrderRepository(context);
        var orders = await repository.GetOrdersAsync(includeOrderLines: true);
        return orders.Count();
    }
}
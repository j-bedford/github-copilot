using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using OrderManager.API.DbContexts;
using OrderManager.API.Entities;
using OrderManager.API.Models;

namespace OrderManager.API.Repositories;

public class OrderRepository(OrderManagerDbContext dbContext, AutoMapper.IConfigurationProvider configuration) : IOrderRepository
{
    private static readonly Lazy<MapperConfiguration> DefaultConfiguration = new(() =>
        new MapperConfiguration(cfg => cfg.AddMaps(typeof(OrderRepository).Assembly), NullLoggerFactory.Instance));

    public OrderRepository(OrderManagerDbContext dbContext) : this(dbContext, DefaultConfiguration.Value) { }

    private readonly OrderManagerDbContext _dbContext = dbContext;

    public async Task<IEnumerable<OrderDto>> GetOrdersAsync(bool includeOrderLines, int offset = 0, int? limit = null)
    {
        IQueryable<Order> query =
            _dbContext.Orders.AsNoTracking().OrderBy(o => o.Id);

        if (limit.HasValue)
        {
            query = query.Skip(offset).Take(limit.Value);
        }

        return includeOrderLines
            ? await query.AsSplitQuery().ProjectTo<OrderDto>(configuration, null, dto => dto.OrderLines).ToListAsync()
            : await query.ProjectTo<OrderDto>(configuration).ToListAsync();
    }

    private static readonly Func<OrderManagerDbContext, int, Task<Order?>> FindOrder =
        EF.CompileAsyncQuery((OrderManagerDbContext db, int id) =>
            db.Orders.AsNoTracking().FirstOrDefault(order => order.Id == id));

    public Task<Order?> GetOrderAsync(int orderId) => FindOrder(_dbContext, orderId);

    public void AddOrder(Order order)
    {
        _dbContext.Orders.Add(order);
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _dbContext.SaveChangesAsync() >= 0;
    }
}

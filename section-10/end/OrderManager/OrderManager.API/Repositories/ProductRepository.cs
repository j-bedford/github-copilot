using OrderManager.API.DbContexts;
using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public class ProductRepository(OrderManagerDbContext dbContext) : GenericRepository<Product>(dbContext), IProductRepository
{
}

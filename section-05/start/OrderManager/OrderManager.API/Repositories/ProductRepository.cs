using OrderManager.API.DbContexts;
using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public class ProductRepository(OrderManagerDbContext dbContext)
	: GenericRepository<Product>(dbContext), IProductRepository
{
	public async Task<IEnumerable<Product>> GetProductsAsync()
	{
		return await GetAllAsync();
	}

	public async Task<Product?> GetProductAsync(int productId)
	{
		return await GetByIdAsync(productId);
	}
}

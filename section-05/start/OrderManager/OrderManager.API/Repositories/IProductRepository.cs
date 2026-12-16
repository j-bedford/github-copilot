using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public interface IProductRepository : IGenericRepository<Product>
{
	Task<IEnumerable<Product>> GetProductsAsync();
	Task<Product?> GetProductAsync(int productId);
}

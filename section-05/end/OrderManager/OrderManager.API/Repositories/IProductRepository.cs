using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetProductsAsync();
    Task<Product?> GetProductAsync(int productId);
    void AddProduct(Product product);
    Task<bool> SaveChangesAsync();
}

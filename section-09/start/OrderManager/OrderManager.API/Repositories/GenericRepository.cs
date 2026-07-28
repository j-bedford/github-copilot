using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;

namespace OrderManager.API.Repositories;

public class GenericRepository<T>(OrderManagerDbContext dbContext) : IGenericRepository<T> where T : class
{
    protected readonly OrderManagerDbContext DbContext = dbContext;

    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        return await DbContext.Set<T>().ToListAsync();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await DbContext.Set<T>().FindAsync(id);
    }

    public virtual async Task AddAsync(T entity)
    {
        await DbContext.Set<T>().AddAsync(entity);
    }

    public virtual async Task<bool> SaveChangesAsync()
    {
        return await DbContext.SaveChangesAsync() >= 0;
    }
}
